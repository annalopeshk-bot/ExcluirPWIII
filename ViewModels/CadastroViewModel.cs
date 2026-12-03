using System.ComponentModel.DataAnnotations;

namespace ProjetoCadastroMVC.ViewModels
{
    public class CadastroViewModel
    {
        [Required(ErrorMessage = "Informe seu nome.")]
        public string Nome { get; set; } = "";

        [Required(ErrorMessage = "Informe seu e-mail.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Informe sua senha.")]
        [MinLength(6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
        public string Senha { get; set; } = "";

        [Required(ErrorMessage = "Confirme sua senha.")]
        [Compare("Senha", ErrorMessage = "As senhas não coincidem.")]
        public string ConfirmarSenha { get; set; } = "";
    }
}
