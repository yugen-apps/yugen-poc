using System;

namespace Poc.Identity.Application.Features.ToDos.DTOs;

public class ToDoDto
{
    public Guid Id { get; set; }

    public required string Title { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime CompletedAt { get; set; }

    public Guid? TenantId { get; set; }

    public DateTime? CreatedAt { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}