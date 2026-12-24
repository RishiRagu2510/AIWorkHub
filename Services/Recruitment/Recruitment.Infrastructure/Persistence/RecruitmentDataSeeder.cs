using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Recruitment.Domain.Entities;
using Recruitment.Domain.Enums;

namespace Recruitment.Infrastructure.Persistence;

public static class RecruitmentDataSeeder
{
    public static async Task SeedAsync(RecruitmentDbContext context, ILogger logger, CancellationToken ct = default)
    {
        return;
        try
        {
            if (await context.Demands.AnyAsync(ct))
            {
                return; // Already seeded
            }

            logger.LogInformation("Seeding initial Recruitment demo data...");

            // 1. Demand 1: Open for Internal Search (Bench First)
            var demand1 = new Demand(
                title: "Senior Backend .NET & Cloud Engineer",
                description: "Design and deliver distributed microservices using .NET 10, Kafka, and PostgreSQL.",
                departmentId: 1,
                projectId: 101, // Jira Project ID
                headcount: 2,
                experienceLevel: "Senior",
                location: "Hybrid / Bengaluru",
                employmentType: EmploymentType.FullTime,
                priority: DemandPriority.High,
                hiringManagerId: 1);

            demand1.SubmitForApproval();
            demand1.Approve(approverId: 1, notes: "Approved for Q1 2026 Sprint Roadmap");
            demand1.TransitionToInternalSearch();

            demand1.AddSkill(".NET Core", isRequired: true, minYearsExperience: 5, proficiency: 5);
            demand1.AddSkill("PostgreSQL", isRequired: true, minYearsExperience: 4, proficiency: 4);
            demand1.AddSkill("Kafka", isRequired: false, minYearsExperience: 2, proficiency: 3);

            // 2. Demand 2: Open External (Passed bench search, actively hiring externally)
            var demand2 = new Demand(
                title: "Frontend Angular UI Specialist",
                description: "Lead enterprise microfrontend architecture with Angular and Tailwind CSS.",
                departmentId: 1,
                projectId: 102,
                headcount: 1,
                experienceLevel: "Mid",
                location: "Remote",
                employmentType: EmploymentType.FullTime,
                priority: DemandPriority.Medium,
                hiringManagerId: 1);

            demand2.SubmitForApproval();
            demand2.Approve(approverId: 1, notes: "Approved for external sourcing");
            demand2.TransitionToOpenExternal();

            demand2.AddSkill("Angular", isRequired: true, minYearsExperience: 3, proficiency: 4);
            demand2.AddSkill("TypeScript", isRequired: true, minYearsExperience: 3, proficiency: 4);

            context.Demands.AddRange(demand1, demand2);
            await context.SaveChangesAsync(ct);

            // 3. Create active Job Posting for Demand 2
            var jobPosting = new JobPosting(
                demandId: demand2.Id,
                jobTitle: demand2.Title,
                description: demand2.Description,
                location: demand2.Location,
                employmentType: demand2.EmploymentType.ToString(),
                requiredSkills: "Angular, TypeScript, Tailwind CSS, Microfrontends");

            jobPosting.Publish($"/careers/jobs/{demand2.Id}");
            context.JobPostings.Add(jobPosting);

            // 4. Sample Candidate
            var candidate = new Candidate(
                firstName: "David",
                lastName: "Miller",
                email: "david.miller@candidate-talent.com",
                phone: "+1-555-0144",
                resumeUrl: "/resumes/sample_david_miller.pdf",
                currentCompany: "NextGen Software",
                currentDesignation: "Frontend Engineer",
                totalExperienceYears: 4.5m,
                extractedSkills: "Angular, TypeScript, State Management, HTML5");

            context.Candidates.Add(candidate);
            await context.SaveChangesAsync(ct);

            logger.LogInformation("Recruitment initial demo data seeded successfully.");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Recruitment demo seeding encountered an issue, skipping.");
        }
    }
}
