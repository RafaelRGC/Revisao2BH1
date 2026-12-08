using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Service.Services;

public class JogoService : IJogoService
{
    private readonly IJogoRepository _repository;

    public JogoService(IJogoRepository repository)
    {
        _repository = repository;
    }

    public List<Jogo> ListarTodos() => _repository.ListarTodos();

    public Jogo BuscarPorId(int id)
    {
        if (id <= 0) throw new ArgumentException("O ID deve ser maior que zero.");
        return _repository.BuscarPorId(id) ?? throw new KeyNotFoundException("Jogo não encontrado.");
    }

    public List<Jogo> BuscarPorGenero(string genero)
    {
        if (string.IsNullOrWhiteSpace(genero))
            throw new ArgumentException("Informe um gênero.");
        return _repository.BuscarPorGenero(genero.Trim());
    }

    public List<Jogo> ListarAtivos() => _repository.ListarAtivos();

    public List<Jogo> BuscarPorFaixaDePreco(decimal minimo, decimal maximo)
    {
        if (minimo < 0 || maximo < 0)
            throw new ArgumentException("Os preços não podem ser negativos.");
        if (minimo > maximo)
            throw new ArgumentException("O preço mínimo não pode ser maior que o máximo.");
        return _repository.BuscarPorFaixaDePreco(minimo, maximo);
    }

    public Jogo Cadastrar(Jogo jogo)
    {
        ValidarJogo(jogo);
        if (_repository.ExisteTitulo(jogo.Titulo.Trim()))
            throw new InvalidOperationException("Já existe um jogo cadastrado com esse título.");

        jogo.Titulo = jogo.Titulo.Trim();
        jogo.Genero = jogo.Genero.Trim();
        jogo.Desenvolvedora = jogo.Desenvolvedora.Trim();
        jogo.Id = _repository.Inserir(jogo);
        return jogo;
    }

    public Jogo Atualizar(int id, Jogo jogo)
    {
        if (id <= 0) throw new ArgumentException("O ID deve ser maior que zero.");
        _ = BuscarPorId(id);
        ValidarJogo(jogo);

        if (_repository.ExisteTitulo(jogo.Titulo.Trim(), id))
            throw new InvalidOperationException("Já existe outro jogo cadastrado com esse título.");

        jogo.Id = id;
        jogo.Titulo = jogo.Titulo.Trim();
        jogo.Genero = jogo.Genero.Trim();
        jogo.Desenvolvedora = jogo.Desenvolvedora.Trim();

        if (!_repository.Atualizar(jogo))
            throw new KeyNotFoundException("Jogo não encontrado.");
        return jogo;
    }

    public void Excluir(int id)
    {
        if (id <= 0) throw new ArgumentException("O ID deve ser maior que zero.");
        if (!_repository.Excluir(id))
            throw new KeyNotFoundException("Jogo não encontrado.");
    }

    private static void ValidarJogo(Jogo jogo)
    {
        if (jogo is null) throw new ArgumentException("Os dados do jogo são obrigatórios.");
        if (string.IsNullOrWhiteSpace(jogo.Titulo))
            throw new ArgumentException("O título é obrigatório.");
        if (string.IsNullOrWhiteSpace(jogo.Genero))
            throw new ArgumentException("O gênero é obrigatório.");
        if (string.IsNullOrWhiteSpace(jogo.Desenvolvedora))
            throw new ArgumentException("A desenvolvedora é obrigatória.");
        if (jogo.AnoLancamento < 1950 || jogo.AnoLancamento > DateTime.Now.Year + 1)
            throw new ArgumentException("Informe um ano de lançamento válido.");
        if (jogo.Preco < 0)
            throw new ArgumentException("O preço não pode ser negativo.");
    }
}
