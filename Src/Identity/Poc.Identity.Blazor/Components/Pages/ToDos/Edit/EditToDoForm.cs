using System;
using System.ComponentModel.DataAnnotations;

namespace Poc.Identity.Blazor.Components.Pages.ToDos.Edit;

public class EditToDoForm
{

    [Display(Name = "Id")]
    public Guid Id { get; set; }

    [Display(Name = "TenantId")]
    public Guid? TenantId { get; set; }

    [Required]
    [Display(Name = "Title", Description = "Enter Title")]
    public string Title { get; set; } = string.Empty;
}
