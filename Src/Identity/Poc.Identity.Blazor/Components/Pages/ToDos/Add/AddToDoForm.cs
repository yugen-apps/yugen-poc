using System.ComponentModel.DataAnnotations;

namespace Poc.Identity.Blazor.Components.Pages.ToDos.Add;

public class AddToDoForm
{
    [Required]
    [Display(Name = "Title", Description = "Enter Title")]
    public string Title { get; set; } = string.Empty;
}
