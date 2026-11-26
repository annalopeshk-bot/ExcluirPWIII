using ProjetoCadastroMVC.Models;

namespace ProjetoCadastroMVC.Repository
{
    public interface IAnimalRepository
    {
        List<Animal> BuscarTodos();
        Animal Adicionar(Animal animal);
        Animal? BuscarPorId(int id);

        Animal Atualizar(Animal animal);

        bool Excluir(int id);
    }
}
