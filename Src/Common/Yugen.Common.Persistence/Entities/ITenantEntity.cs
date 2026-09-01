using System;

namespace Yugen.Common.Persistence.Entities;

public interface ITenantEntity
{
    Guid? TenantId { get; set; }
}
