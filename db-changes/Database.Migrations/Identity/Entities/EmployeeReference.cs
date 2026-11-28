using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Identity.Entities;

public partial class EmployeeReference
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public string Kind { get; set; } = null!;

    public string Name { get; set; } = null!;

    public virtual ICollection<Employee> EmployeeEmployeeReference1s { get; set; } = new List<Employee>();

    public virtual ICollection<Employee> EmployeeEmployeeReference2s { get; set; } = new List<Employee>();

    public virtual ICollection<Employee> EmployeeEmployeeReference3s { get; set; } = new List<Employee>();

    public virtual ICollection<Employee> EmployeeEmployeeReference4s { get; set; } = new List<Employee>();

    public virtual ICollection<Employee> EmployeeEmployeeReferenceNavigations { get; set; } = new List<Employee>();

    public virtual ICollection<Employee> EmployeeEmployeeReferences { get; set; } = new List<Employee>();

    public virtual Tenant Tenant { get; set; } = null!;
}
