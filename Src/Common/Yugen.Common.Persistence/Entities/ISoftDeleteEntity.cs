using System;

namespace Yugen.Common.Persistence.Entities;

public interface ISoftDeleteEntity
{
    DateTime? DeletedAt { get; set; }
    Guid? DeletedById { get; set; }
}