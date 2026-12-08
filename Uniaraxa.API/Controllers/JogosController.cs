using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Service.Services;

namespace Uniaraxa.API.Controllers;

[ApiController]
[Route("api/jogos")]
public class JogosController : ControllerBase
{
    private readonly IJogoService _service;

    public JogosController(IJogoService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult ListarTodos() => Ok(_service.ListarTodos());

    [HttpGet("{id:int}")]
    public IActionResult BuscarPorId(int id) =>
        Executar(() => Ok(_service.BuscarPorId(id)));

    [HttpPost]
    public IActionResult Cadastrar([FromBody] Jogo jogo) =>
        Executar(() =>
        {
            var cadastrado = _service.Cadastrar(jogo);
            return CreatedAtAction(nameof(BuscarPorId), new { id = cadastrado.Id }, cadastrado);
        });

    [HttpPut("{id:int}")]
    public IActionResult Atualizar(int id, [FromBody] Jogo jogo) =>
        Executar(() => Ok(_service.Atualizar(id, jogo)));

    [HttpDelete("{id:int}")]
    public IActionResult Excluir(int id) =>
        Executar(() =>
        {
            _service.Excluir(id);
            return NoContent();
        });

    [HttpGet("genero/{genero}")]
    public IActionResult BuscarPorGenero(string genero) =>
        Executar(() => Ok(_service.BuscarPorGenero(genero)));

    [HttpGet("ativos")]
    public IActionResult ListarAtivos() => Ok(_service.ListarAtivos());

    [HttpGet("preco")]
    public IActionResult BuscarPorFaixaDePreco([FromQuery] decimal minimo, [FromQuery] decimal maximo) =>
        Executar(() => Ok(_service.BuscarPorFaixaDePreco(minimo, maximo)));

    private IActionResult Executar(Func<IActionResult> acao)
    {
        try { return acao(); }
        catch (KeyNotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { mensagem = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { mensagem = ex.Message }); }
    }
}
