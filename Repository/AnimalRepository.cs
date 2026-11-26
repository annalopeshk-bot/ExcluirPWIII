using Microsoft.EntityFrameworkCore;
using ProjetoCadastroMVC.Data;
using ProjetoCadastroMVC.Models;

namespace ProjetoCadastroMVC.Repository
{
    public class AnimalRepository : IAnimalRepository
    {
        private readonly DatabaseContext dbContext;

        public AnimalRepository(DatabaseContext contexto)
        {
            dbContext = contexto;
        }

        public List<Animal> BuscarTodos()
        {
            return dbContext.Animais.ToList();
        }

        public Animal Adicionar(Animal animal)
        {
            dbContext.Animais.Add(animal);
            dbContext.SaveChanges();
            return animal;
        }

        public Animal? BuscarPorId(int id)
        {
            return dbContext.Animais.FirstOrDefault(l => l.Id == id);
        }

        public Animal Atualizar(Animal animal)
        {
            Animal? animalExistente = BuscarPorId(animal.Id);

            if (animalExistente == null)
            {
                throw new Exception("Houve um problema ao atualizar!");
            }

            animalExistente.Nome = animal.Nome;
            animalExistente.Raca = animal.Raca;
            animalExistente.Sexo = animal.Sexo;
            animalExistente.Porte = animal.Porte;
            /* Nao esquecer que a idade é uma adição totalmente nova*/
            animalExistente.Idade = animal.Idade;
            /* Nao esquecer que o grupo (se é cão ou gato) é uma adição totalmente nova*/
            animalExistente.Grupo = animal.Grupo;

            animalExistente.FotoUrl = animal.FotoUrl;


            dbContext.Animais.Update(animalExistente);
            dbContext.SaveChanges();

            return animalExistente;
        }

        public bool Excluir(int id)
        {
            Animal? animal = BuscarPorId(id);

            if (animal == null)
            {
                throw new Exception("Houve um problema na exclusão do animal!");
            }

            dbContext.Animais.Remove(animal);
            dbContext.SaveChanges();

            return true;
        }
    }
}