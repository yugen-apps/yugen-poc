using System;

namespace Yugen.Common.Persistence.Entities;

public interface IAuditableEntity
{
    DateTime? CreatedAt { get; set; }
    Guid? CreatedById { get; set; }
    DateTime? ModifiedAt { get; set; }
    Guid? ModifiedById { get; set; }
}
