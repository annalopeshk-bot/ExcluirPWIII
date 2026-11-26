namespace ProjetoCadastroMVC.Models
{
    public class Animal
    {
        public int Id { get; set; }

        public string? Nome { get; set; }

        public string? Raca { get; set; }

        public string? Sexo { get; set; }

        public string? Porte { get; set; }

        public int Idade { get; set; }

        public string? Grupo { get; set; }

        public string? FotoUrl { get; set; }
    }
}