using System.ComponentModel.DataAnnotations;

namespace IaHelp.Web.ViewModels
{
    public class TicketCreateViewModel
    {
        [Required] public string Title { get; set; }
        [Required, MaxLength(300)] public string Description { get; set; }
        [Required] public int Priority { get; set; }
    }
}
