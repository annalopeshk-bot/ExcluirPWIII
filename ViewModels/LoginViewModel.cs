
using System.ComponentModel.DataAnnotations;

namespace ProjetoCadastroMVC.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Informe seu e-mail.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Informe sua senha.")]
        public string Senha { get; set; } = "";
    }
}