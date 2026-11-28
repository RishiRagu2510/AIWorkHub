using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Jira.Entities;

public partial class IssueWatcher
{
    public long TenantId { get; set; }

    public long IssueId { get; set; }

    public long UserId { get; set; }
}
