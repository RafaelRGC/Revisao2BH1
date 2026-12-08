using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IJogoRepository
{
    List<Jogo> ListarTodos();
    Jogo? BuscarPorId(int id);
    List<Jogo> BuscarPorGenero(string genero);
    List<Jogo> ListarAtivos();
    List<Jogo> BuscarPorFaixaDePreco(decimal minimo, decimal maximo);
    bool ExisteTitulo(string titulo, int? ignorarId = null);
    int Inserir(Jogo jogo);
    bool Atualizar(Jogo jogo);
    bool Excluir(int id);
}
