using Recruitment.Domain.Common;

namespace Recruitment.Domain.Entities;

public class DemandSkill : Entity
{
    public long DemandId { get; private set; }
    public string SkillName { get; private set; } = string.Empty;
    public bool IsRequired { get; private set; } = true;
    public int MinYearsExperience { get; private set; }
    public int Proficiency { get; private set; } = 3; // 1-5 scale

    // Parameterless constructor for EF Core
    protected DemandSkill() { }

    public DemandSkill(long demandId, string skillName, bool isRequired, int minYearsExperience, int proficiency)
    {
        DemandId = demandId;
        SkillName = skillName;
        IsRequired = isRequired;
        MinYearsExperience = minYearsExperience;
        Proficiency = proficiency;
    }
}
