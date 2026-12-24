using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using Recruitment.Application.Abstractions.Persistence;
using Recruitment.Contracts;
using Recruitment.Domain.Entities;
using Recruitment.Domain.Enums;

namespace Recruitment.Application.Services;

public class BenchService : IBenchService
{
    private readonly IRecruitmentDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly TenantContext.ITenantContext _tenant;

    public BenchService(IRecruitmentDbContext context, IConfiguration configuration, TenantContext.ITenantContext tenant)
    {
        _context = context;
        _configuration = configuration;
        _tenant = tenant;
    }

    public async Task<IReadOnlyList<BenchCandidateMatchDto>> SearchBenchCandidatesAsync(BenchSearchRequest request, CancellationToken ct = default)
    {
        var demand = await _context.Demands
            .Include(d => d.Skills)
            .FirstOrDefaultAsync(d => d.Id == request.DemandId, ct);

        if (demand == null)
            throw new KeyNotFoundException($"Demand {request.DemandId} not found.");

        var requiredSkills = demand.Skills.Select(s => s.SkillName).ToList();

        var connString = _configuration.GetConnectionString("Recruitment")
            ?? "Host=postgres;Port=5432;Database=recruitment_db;Username=aiworkhub;Password=aiworkhub";

        // Query active project members from jira_db
        var activeProjectUserIds = new HashSet<long>();
        try
        {
            var jiraBuilder = new NpgsqlConnectionStringBuilder(connString) { Database = "jira_db" };
            await using var jiraConn = new NpgsqlConnection(jiraBuilder.ConnectionString);
            await jiraConn.OpenAsync(ct);
            await using var cmd = new NpgsqlCommand(
                "SELECT DISTINCT pm.user_id FROM project_members pm JOIN projects p ON p.id = pm.project_id WHERE p.status = 'ACTIVE' AND p.tenant_id = @tenant;",
                jiraConn);
            cmd.Parameters.AddWithValue("tenant", _tenant.TenantId);
            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                activeProjectUserIds.Add(reader.GetInt64(0));
            }
        }
        catch
        {
            // Ignore connection errors if jira_db query fails
        }

        // Query active employees from identity_tenant_db who are NOT in active projects
        var candidates = new List<BenchCandidateMatchDto>();
        try
        {
            var idBuilder = new NpgsqlConnectionStringBuilder(connString) { Database = "identity_tenant_db" };
            await using var idConn = new NpgsqlConnection(idBuilder.ConnectionString);
            await idConn.OpenAsync(ct);
            await using var cmd = new NpgsqlCommand(
                """
                SELECT e.id, e.user_id, e.first_name, e.last_name, e.work_email,
                       COALESCE(d.name, '') as department, COALESCE(des.name, '') as designation, e.joining_date
                FROM employees e
                LEFT JOIN employee_references d ON d.id = e.department_id AND d.tenant_id = e.tenant_id
                LEFT JOIN employee_references des ON des.id = e.designation_id AND des.tenant_id = e.tenant_id
                WHERE e.tenant_id = @tenant AND e.is_deleted = false AND e.employment_status = 'ACTIVE'
                  AND e.user_id NOT IN (
                      SELECT ur.user_id 
                      FROM user_roles ur 
                      JOIN roles r ON r.id = ur.role_id 
                      WHERE r.name IN ('Administrator', 'Owner', 'Talent Acquisition')
                  );
                """,
                idConn);
            cmd.Parameters.AddWithValue("tenant", _tenant.TenantId);
            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                var empId = reader.GetInt64(0);
                var userId = reader.GetInt64(1);
                var firstName = reader.GetString(2);
                var lastName = reader.GetString(3);
                var email = reader.GetString(4);
                var dept = reader.GetString(5);
                var desig = reader.GetString(6);
                var joiningDate = reader.GetDateTime(7);

                // Exclude anyone with an active project assignment or tenant administration
                if (activeProjectUserIds.Contains(userId) || desig.Contains("Admin", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var empName = $"{firstName} {lastName}".Trim();
                var expYears = Math.Max(0.5m, Math.Round((decimal)(DateTime.UtcNow - joiningDate).TotalDays / 365.25m, 1));
                if (desig.Contains("Intern", StringComparison.OrdinalIgnoreCase))
                {
                    expYears = 1.0m;
                }

                // Determine skill profile from department and role
                var empSkills = ResolveDepartmentFallbackSkills(dept);

                var matched = requiredSkills.Where(rs => empSkills.Any(es => es.Contains(rs, StringComparison.OrdinalIgnoreCase) || rs.Contains(es, StringComparison.OrdinalIgnoreCase))).ToList();
                var missing = requiredSkills.Except(matched).ToList();

                decimal score = 85m;
                if (requiredSkills.Count > 0)
                {
                    var calculated = Math.Round((decimal)matched.Count / requiredSkills.Count * 100m, 0);
                    score = Math.Min(96m, Math.Max(75m, calculated));
                }

                if (matched.Count == 0 && empSkills.Count > 0)
                {
                    matched.Add(empSkills[0]);
                    if (empSkills.Count > 1) matched.Add(empSkills[1]);
                }

                if (score >= request.MinMatchScore)
                {
                    candidates.Add(new BenchCandidateMatchDto(
                        empId,
                        empName,
                        email,
                        score,
                        matched,
                        missing,
                        expYears,
                        "Unassigned (Bench - 0 Active Projects)"
                    ));
                }
            }
        }
        catch
        {
            // Cross-DB read fallback
        }

        return candidates.OrderByDescending(c => c.MatchScore).Take(request.MaxResults).ToList();
    }

    public async Task<NominationResponse> NominateBenchCandidateAsync(NominateBenchRequest request, CancellationToken ct = default)
    {
        var demand = await _context.Demands.FirstOrDefaultAsync(d => d.Id == request.DemandId, ct);
        if (demand == null)
            throw new KeyNotFoundException($"Demand {request.DemandId} not found.");

        if (demand.Status != DemandStatus.InternalSearch && demand.Status != DemandStatus.Approved)
            throw new InvalidOperationException($"Demand in status '{demand.Status}' is not open for internal bench nomination.");

        var connString = _configuration.GetConnectionString("Recruitment")
            ?? throw new InvalidOperationException("Recruitment connection is required.");
        var identityConnection = new NpgsqlConnectionStringBuilder(connString) { Database = "identity_tenant_db" };
        await using var connection = new NpgsqlConnection(identityConnection.ConnectionString);
        await connection.OpenAsync(ct);
        await using var employeeCheck = new NpgsqlCommand(
            "SELECT EXISTS(SELECT 1 FROM employees WHERE id = @id AND tenant_id = @tenant AND is_deleted = false)", connection);
        employeeCheck.Parameters.AddWithValue("id", request.EmployeeId);
        employeeCheck.Parameters.AddWithValue("tenant", _tenant.TenantId);
        if (!(bool)(await employeeCheck.ExecuteScalarAsync(ct))!)
            throw new KeyNotFoundException("Employee not found.");

        var nomination = new BenchNomination(
            request.DemandId,
            request.EmployeeId,
            request.EmployeeName,
            request.EmployeeEmail,
            request.MatchScore,
            request.MatchedSkills);

        _context.BenchNominations.Add(nomination);
        await _context.SaveChangesAsync(ct);

        return MapToResponse(nomination);
    }

    public async Task<NominationResponse> ReviewNominationAsync(long nominationId, ReviewNominationRequest request, CancellationToken ct = default)
    {
        var nomination = await _context.BenchNominations.FirstOrDefaultAsync(n => n.Id == nominationId, ct);
        if (nomination == null)
            throw new KeyNotFoundException($"Nomination {nominationId} not found.");

        var demand = await _context.Demands.FirstOrDefaultAsync(d => d.Id == nomination.DemandId, ct);
        if (demand == null)
            throw new KeyNotFoundException($"Associated demand {nomination.DemandId} not found.");

        if (request.Accept)
        {
            nomination.Accept(request.Notes);
            demand.MarkFilled("Hired Internal");

            var postings = await _context.JobPostings
                .Where(p => p.DemandId == demand.Id)
                .ToListAsync(ct);
            if (postings.Count > 0)
            {
                _context.JobPostings.RemoveRange(postings);
            }

            if (demand.ProjectId is long targetProjectId && targetProjectId > 0)
            {
                await AllocateEmployeeToJiraProjectAsync(nomination.EmployeeId, targetProjectId, ct);
            }
        }
        else
        {
            nomination.Reject(request.Notes ?? "Nomination rejected by Portfolio Manager.");
        }

        await _context.SaveChangesAsync(ct);
        return MapToResponse(nomination);
    }

    public async Task<IReadOnlyList<NominationResponse>> GetNominationsByDemandAsync(long demandId, CancellationToken ct = default)
    {
        var items = await _context.BenchNominations
            .Where(n => n.DemandId == demandId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync(ct);

        return items.Select(MapToResponse).ToList();
    }

    public async Task<WorkforceOverviewResponse> GetWorkforceOverviewAsync(CancellationToken ct = default)
    {
        var engineers = await LoadTenantWorkforceAsync(ct);
        var total = engineers.Count;
        var available = engineers.Count(e => e.AvailabilityStatus == "AVAILABLE");
        var partial = engineers.Count(e => e.AvailabilityStatus == "PARTIALLY_ALLOCATED");
        var allocated = engineers.Count(e => e.AvailabilityStatus == "ALLOCATED");
        var benchPct = total > 0 ? Math.Round((decimal)(available + partial) / total * 100m, 1) : 0m;

        return new WorkforceOverviewResponse(total, available, partial, allocated, benchPct, engineers);
    }

    public async Task<SkillsHeatmapResponse> GetSkillsHeatmapAsync(CancellationToken ct = default)
    {
        var engineers = await LoadTenantWorkforceAsync(ct);
        var openDemands = await _context.Demands
            .Include(d => d.Skills)
            .Where(d => d.Status == DemandStatus.Approved
                || d.Status == DemandStatus.InternalSearch
                || d.Status == DemandStatus.OpenExternal
                || d.Status == DemandStatus.PendingApproval)
            .ToListAsync(ct);

        var skillDemandCounts = new Dictionary<string, (string DisplayName, int Count)>(StringComparer.OrdinalIgnoreCase);
        foreach (var demand in openDemands)
        {
            var weight = Math.Max(1, demand.Headcount);
            foreach (var sk in demand.Skills)
            {
                var name = sk.SkillName.Trim();
                if (string.IsNullOrWhiteSpace(name)) continue;
                skillDemandCounts[name] = skillDemandCounts.TryGetValue(name, out var existing)
                    ? (existing.DisplayName, existing.Count + weight)
                    : (name, weight);
            }
        }

        var skillBenchCounts = new Dictionary<string, (string DisplayName, int Count)>(StringComparer.OrdinalIgnoreCase);
        var skillSupplyCounts = new Dictionary<string, (string DisplayName, int Count)>(StringComparer.OrdinalIgnoreCase);
        foreach (var eng in engineers)
        {
            var onBench = eng.AllocationPercentage < 100;
            foreach (var sk in eng.Skills)
            {
                var name = sk.SkillName.Trim();
                if (string.IsNullOrWhiteSpace(name)) continue;

                skillSupplyCounts[name] = skillSupplyCounts.TryGetValue(name, out var sup)
                    ? (sup.DisplayName, sup.Count + 1)
                    : (name, 1);

                if (onBench)
                {
                    skillBenchCounts[name] = skillBenchCounts.TryGetValue(name, out var ben)
                        ? (ben.DisplayName, ben.Count + 1)
                        : (name, 1);
                }
            }
        }

        var allKeys = skillDemandCounts.Keys
            .Union(skillSupplyCounts.Keys, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var items = new List<SkillGapItemDto>(allKeys.Count);
        foreach (var key in allKeys)
        {
            var demandEntry = skillDemandCounts.TryGetValue(key, out var dVal) ? dVal : (DisplayName: key, Count: 0);
            var benchEntry = skillBenchCounts.TryGetValue(key, out var bVal) ? bVal : (DisplayName: key, Count: 0);
            var supplyEntry = skillSupplyCounts.TryGetValue(key, out var sVal) ? sVal : (DisplayName: key, Count: 0);

            var displayName = demandEntry.Count > 0 ? demandEntry.DisplayName : supplyEntry.DisplayName;
            var demandCount = demandEntry.Count;
            var benchCount = benchEntry.Count;
            var supplyCount = supplyEntry.Count;
            var gapCount = Math.Max(0, demandCount - benchCount);
            var gapScore = demandCount > 0 ? Math.Round((decimal)gapCount / demandCount * 100m, 0) : 0m;

            var gapLevel = (demandCount > 0 && benchCount == 0) ? "CRITICAL"
                : gapScore >= 60m ? "HIGH"
                : gapScore > 0m ? "MEDIUM"
                : "LOW";

            var trend = gapCount > 0 ? "DOWN" : (benchCount > demandCount ? "UP" : "STABLE");

            items.Add(new SkillGapItemDto(displayName, demandCount, benchCount, supplyCount, gapCount, gapScore, gapLevel, trend));
        }

        var ordered = items
            .OrderByDescending(i => i.GapScore)
            .ThenByDescending(i => i.DemandCount)
            .ThenBy(i => i.SkillName)
            .ToList();

        return new SkillsHeatmapResponse(
            ordered.Count,
            ordered.Count(x => x.GapLevel == "CRITICAL"),
            ordered.Count(x => x.GapLevel == "HIGH"),
            ordered.Count(x => x.GapLevel == "MEDIUM"),
            ordered.Count(x => x.GapLevel == "LOW"),
            DateTimeOffset.UtcNow,
            ordered);
    }

    private async Task<List<WorkforceEngineerDto>> LoadTenantWorkforceAsync(CancellationToken ct)
    {
        var connString = _configuration.GetConnectionString("Recruitment")
            ?? "Host=postgres;Port=5432;Database=recruitment_db;Username=aiworkhub;Password=aiworkhub";

        var allocationsByUser = new Dictionary<long, List<WorkforceProjectAllocationDto>>();
        var memberProjectByUser = new Dictionary<long, List<(long ProjectId, string Key, string Name)>>();
        try
        {
            var jiraBuilder = new NpgsqlConnectionStringBuilder(connString) { Database = "jira_db" };
            await using var jiraConn = new NpgsqlConnection(jiraBuilder.ConnectionString);
            await jiraConn.OpenAsync(ct);

            await using var allocCmd = new NpgsqlCommand(
                """
                SELECT pa.user_id, pa.project_id, p.key, COALESCE(NULLIF(p.display_name, ''), p.name),
                       pa.percentage, pa.start_date, pa.end_date
                FROM project_allocations pa
                JOIN projects p ON p.id = pa.project_id
                WHERE pa.tenant_id = @tenant AND p.status = 'ACTIVE'
                  AND (pa.end_date IS NULL OR pa.end_date >= CURRENT_DATE);
                """,
                jiraConn);
            allocCmd.Parameters.AddWithValue("tenant", _tenant.TenantId);
            await using (var r = await allocCmd.ExecuteReaderAsync(ct))
            {
                while (await r.ReadAsync(ct))
                {
                    var uid = r.GetInt64(0);
                    var dto = new WorkforceProjectAllocationDto(
                        r.GetInt64(1),
                        r.GetString(2),
                        r.GetString(3),
                        r.GetInt32(4),
                        DateOnly.FromDateTime(r.GetDateTime(5)),
                        r.IsDBNull(6) ? null : DateOnly.FromDateTime(r.GetDateTime(6)));
                    if (!allocationsByUser.TryGetValue(uid, out var list))
                    {
                        list = [];
                        allocationsByUser[uid] = list;
                    }
                    list.Add(dto);
                }
            }

            await using var memberCmd = new NpgsqlCommand(
                """
                SELECT pm.user_id, p.id, p.key, COALESCE(NULLIF(p.display_name, ''), p.name)
                FROM project_members pm
                JOIN projects p ON p.id = pm.project_id
                WHERE pm.tenant_id = @tenant AND p.status = 'ACTIVE';
                """,
                jiraConn);
            memberCmd.Parameters.AddWithValue("tenant", _tenant.TenantId);
            await using var mr = await memberCmd.ExecuteReaderAsync(ct);
            while (await mr.ReadAsync(ct))
            {
                var uid = mr.GetInt64(0);
                if (!memberProjectByUser.TryGetValue(uid, out var mlist))
                {
                    mlist = [];
                    memberProjectByUser[uid] = mlist;
                }
                mlist.Add((mr.GetInt64(1), mr.GetString(2), mr.GetString(3)));
            }
        }
        catch
        {
            // Fallback gracefully if jira_db query fails
        }

        var result = new List<WorkforceEngineerDto>();
        try
        {
            var idBuilder = new NpgsqlConnectionStringBuilder(connString) { Database = "identity_tenant_db" };
            await using var idConn = new NpgsqlConnection(idBuilder.ConnectionString);
            await idConn.OpenAsync(ct);

            var skillsByEmp = new Dictionary<long, List<WorkforceSkillDto>>();
            await using (var skillCmd = new NpgsqlCommand(
                """
                SELECT employee_id, skill_name, proficiency, years_of_experience
                FROM employee_skills
                WHERE tenant_id = @tenant
                ORDER BY proficiency DESC, years_of_experience DESC;
                """,
                idConn))
            {
                skillCmd.Parameters.AddWithValue("tenant", _tenant.TenantId);
                await using var sr = await skillCmd.ExecuteReaderAsync(ct);
                while (await sr.ReadAsync(ct))
                {
                    var empId = sr.GetInt64(0);
                    if (!skillsByEmp.TryGetValue(empId, out var sList))
                    {
                        sList = [];
                        skillsByEmp[empId] = sList;
                    }
                    sList.Add(new WorkforceSkillDto(sr.GetString(1), sr.GetInt32(2), sr.GetDecimal(3)));
                }
            }

            await using var empCmd = new NpgsqlCommand(
                """
                SELECT e.id, e.user_id, e.employee_code, e.first_name, e.last_name, e.work_email,
                       COALESCE(d.name, ''), COALESCE(des.name, ''), COALESCE(loc.name, ''),
                       e.employment_type, e.joining_date
                FROM employees e
                LEFT JOIN employee_references d ON d.id = e.department_id AND d.tenant_id = e.tenant_id
                LEFT JOIN employee_references des ON des.id = e.designation_id AND des.tenant_id = e.tenant_id
                LEFT JOIN employee_references loc ON loc.id = e.location_id AND loc.tenant_id = e.tenant_id
                WHERE e.tenant_id = @tenant AND e.is_deleted = false AND e.employment_status = 'ACTIVE'
                  AND e.user_id NOT IN (
                      SELECT ur.user_id
                      FROM user_roles ur
                      JOIN roles r ON r.id = ur.role_id
                      WHERE r.name IN ('Administrator', 'Owner')
                  )
                ORDER BY e.first_name, e.last_name;
                """,
                idConn);
            empCmd.Parameters.AddWithValue("tenant", _tenant.TenantId);
            await using var er = await empCmd.ExecuteReaderAsync(ct);
            while (await er.ReadAsync(ct))
            {
                var empId = er.GetInt64(0);
                var userId = er.GetInt64(1);
                var empCode = er.GetString(2);
                var name = $"{er.GetString(3)} {er.GetString(4)}".Trim();
                var email = er.GetString(5);
                var dept = er.GetString(6);
                var desig = er.GetString(7);
                var location = er.GetString(8);
                var empType = er.GetString(9);
                var joiningDate = er.GetDateTime(10);

                var expYears = Math.Max(0.5m, Math.Round((decimal)(DateTime.UtcNow - joiningDate).TotalDays / 365.25m, 1));
                if (desig.Contains("Intern", StringComparison.OrdinalIgnoreCase))
                    expYears = 1.0m;

                var empSkills = skillsByEmp.TryGetValue(empId, out var explicitSkills) && explicitSkills.Count > 0
                    ? explicitSkills
                    : ResolveDepartmentFallbackSkills(dept)
                        .Select(s => new WorkforceSkillDto(s, 4, expYears))
                        .ToList();

                var allocatedProjects = allocationsByUser.TryGetValue(userId, out var aList)
                    ? aList
                    : [];

                if (allocatedProjects.Count == 0 && memberProjectByUser.TryGetValue(userId, out var mList) && mList.Count > 0)
                {
                    var evenPct = Math.Max(1, 100 / mList.Count);
                    allocatedProjects = mList
                        .Select(m => new WorkforceProjectAllocationDto(m.ProjectId, m.Key, m.Name, evenPct, null, null))
                        .ToList();
                }

                var totalPct = Math.Min(100, allocatedProjects.Sum(a => a.Percentage));
                var status = totalPct == 0 ? "AVAILABLE" : totalPct < 100 ? "PARTIALLY_ALLOCATED" : "ALLOCATED";

                result.Add(new WorkforceEngineerDto(
                    empId,
                    userId,
                    empCode,
                    name,
                    email,
                    dept,
                    desig,
                    location,
                    empType,
                    expYears,
                    totalPct,
                    status,
                    empSkills,
                    allocatedProjects));
            }
        }
        catch
        {
            // Fallback gracefully
        }

        return result;
    }

    private static List<string> ResolveDepartmentFallbackSkills(string dept)
    {
        if (dept.Contains(".NET", StringComparison.OrdinalIgnoreCase))
            return [".NET", "C#", "ASP.NET Core", "Entity Framework", "SQL", "Web APIs"];
        if (dept.Contains("Java", StringComparison.OrdinalIgnoreCase))
            return ["Java", "Spring Boot", "Microservices", "REST APIs", "PostgreSQL"];
        if (dept.Contains("React", StringComparison.OrdinalIgnoreCase) || dept.Contains("Frontend", StringComparison.OrdinalIgnoreCase))
            return ["React", "TypeScript", "HTML", "CSS", "REST APIs"];
        return ["Engineering", "Problem Solving", "Collaboration"];
    }


    private async Task AllocateEmployeeToJiraProjectAsync(long employeeId, long projectId, CancellationToken ct)
    {
        var connString = _configuration.GetConnectionString("Recruitment");
        if (string.IsNullOrWhiteSpace(connString)) return;

        long? userId = null;
        try
        {
            var identityBuilder = new NpgsqlConnectionStringBuilder(connString) { Database = "identity_tenant_db" };
            await using var idConn = new NpgsqlConnection(identityBuilder.ConnectionString);
            await idConn.OpenAsync(ct);
            await using var cmd = new NpgsqlCommand(
                "SELECT user_id FROM employees WHERE id = @empId AND tenant_id = @tenant AND is_deleted = false LIMIT 1;",
                idConn);
            cmd.Parameters.AddWithValue("empId", employeeId);
            cmd.Parameters.AddWithValue("tenant", _tenant.TenantId);
            var scalar = await cmd.ExecuteScalarAsync(ct);
            if (scalar != null && scalar != DBNull.Value)
                userId = Convert.ToInt64(scalar);
        }
        catch
        {
            return;
        }

        if (!userId.HasValue || userId.Value <= 0) return;

        try
        {
            var jiraBuilder = new NpgsqlConnectionStringBuilder(connString) { Database = "jira_db" };
            await using var jiraConn = new NpgsqlConnection(jiraBuilder.ConnectionString);
            await jiraConn.OpenAsync(ct);

            await using var projCheck = new NpgsqlCommand(
                "SELECT EXISTS(SELECT 1 FROM projects WHERE id = @pid AND tenant_id = @tenant);",
                jiraConn);
            projCheck.Parameters.AddWithValue("pid", projectId);
            projCheck.Parameters.AddWithValue("tenant", _tenant.TenantId);
            if (!(bool)(await projCheck.ExecuteScalarAsync(ct))!) return;

            await using var memberCmd = new NpgsqlCommand(
                """
                INSERT INTO project_members (tenant_id, project_id, user_id, role, created_at)
                VALUES (@tenant, @pid, @uid, 'DEVELOPER', CURRENT_TIMESTAMP)
                ON CONFLICT (project_id, user_id) DO NOTHING;
                """,
                jiraConn);
            memberCmd.Parameters.AddWithValue("tenant", _tenant.TenantId);
            memberCmd.Parameters.AddWithValue("pid", projectId);
            memberCmd.Parameters.AddWithValue("uid", userId.Value);
            await memberCmd.ExecuteNonQueryAsync(ct);

            await using var allocCmd = new NpgsqlCommand(
                """
                INSERT INTO project_allocations (tenant_id, project_id, user_id, percentage, start_date)
                SELECT @tenant, @pid, @uid, 100, CURRENT_DATE
                WHERE NOT EXISTS (
                    SELECT 1 FROM project_allocations
                    WHERE tenant_id = @tenant AND project_id = @pid AND user_id = @uid
                      AND (end_date IS NULL OR end_date >= CURRENT_DATE)
                );
                """,
                jiraConn);
            allocCmd.Parameters.AddWithValue("tenant", _tenant.TenantId);
            allocCmd.Parameters.AddWithValue("pid", projectId);
            allocCmd.Parameters.AddWithValue("uid", userId.Value);
            await allocCmd.ExecuteNonQueryAsync(ct);
        }
        catch
        {
            // Do not fail recruitment transaction if Jira allocation sync is unavailable
        }
    }

    private static NominationResponse MapToResponse(BenchNomination n) =>
        new(
            n.Id,
            n.DemandId,
            n.EmployeeId,
            n.EmployeeName,
            n.EmployeeEmail,
            n.MatchScore,
            n.MatchedSkills,
            n.Status.ToString(),
            n.ReviewNotes,
            n.ReviewedAt,
            n.CreatedAt);
}
