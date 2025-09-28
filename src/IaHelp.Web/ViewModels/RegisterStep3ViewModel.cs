using System.ComponentModel.DataAnnotations;

namespace IaHelp.Web.ViewModels
{
    public class RegisterStep3ViewModel
    {
        [Required(ErrorMessage = "Informe uma senha")]
        [MinLength(6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "É necessário aceitar a política de privacidade")]
        public bool AcceptPrivacy { get; set; }
    }
}
