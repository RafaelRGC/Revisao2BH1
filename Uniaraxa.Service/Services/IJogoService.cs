using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Service.Services;

public interface IJogoService
{
    List<Jogo> ListarTodos();
    Jogo BuscarPorId(int id);
    List<Jogo> BuscarPorGenero(string genero);
    List<Jogo> ListarAtivos();
    List<Jogo> BuscarPorFaixaDePreco(decimal minimo, decimal maximo);
    Jogo Cadastrar(Jogo jogo);
    Jogo Atualizar(int id, Jogo jogo);
    void Excluir(int id);
}
