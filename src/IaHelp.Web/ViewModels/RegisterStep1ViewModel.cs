using System.ComponentModel.DataAnnotations;

namespace IaHelp.Web.ViewModels
{
    public class RegisterStep1ViewModel
    {
        [Required(ErrorMessage = "Informe o nome completo")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Informe o CPF")]
        [StringLength(14, ErrorMessage = "CPF inválido")]
        public string Cpf { get; set; }

        [Required(ErrorMessage = "Informe o e-mail")]
        [EmailAddress(ErrorMessage = "E-mail inválido")]
        public string Email { get; set; }
    }
}
