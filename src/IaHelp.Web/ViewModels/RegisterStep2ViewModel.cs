using System.ComponentModel.DataAnnotations;

namespace IaHelp.Web.ViewModels
{
    public class RegisterStep2ViewModel
    {
        [Required(ErrorMessage = "Informe o cargo")]
        public string Role { get; set; }

        [Required(ErrorMessage = "Informe o departamento")]
        public string Department { get; set; }
    }
}
