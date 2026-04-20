using BibliotecaApi.Data;
using BibliotecaApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApi.Controllers;

/// <summary>
/// Controller responsável pelo gerenciamento dos livros da biblioteca.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class LivrosController : ControllerBase
{
    private readonly BibliotecaRepository _repo;

    public LivrosController(BibliotecaRepository repo) => _repo = repo;

    /// <summary>
    /// Retorna a lista paginada de livros cadastrados.
    /// </summary>
    /// <param name="pagina">Número da página desejada.</param>
    /// <param name="tamanhoPagina">Quantidade de itens por página.</param>
    /// <returns>Uma resposta paginada com os livros cadastrados.</returns>
    /// <response code="200">Livros retornados com sucesso.</response>
    [HttpGet]
    [ProducesResponseType(typeof(RespostaPaginada<Livro>), StatusCodes.Status200OK)]
    public IActionResult ObterTodos(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 10)
    {
        tamanhoPagina = Math.Min(tamanhoPagina, 50);
        var todos = _repo.ObterLivros();

        var paginados = todos
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToList();

        var resposta = new RespostaPaginada<Livro>
        {
            Itens = paginados,
            Pagina = pagina,
            TamanhoPagina = tamanhoPagina,
            TotalItens = todos.Count
        };

        return Ok(resposta);
    }

    /// <summary>
    /// Retorna um livro específico com base no ID informado.
    /// </summary>
    /// <param name="id">ID do livro.</param>
    /// <returns>Os dados do livro encontrado.</returns>
    /// <response code="200">Livro encontrado com sucesso.</response>
    /// <response code="404">Livro não encontrado.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Livro), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult ObterPorId(int id)
    {
        var livro = _repo.ObterLivroPorId(id);
        if (livro == null)
            return NotFound(new { mensagem = $"Livro com ID {id} não encontrado." });

        return Ok(livro);
    }

    /// <summary>
    /// Busca livros por título, gênero e/ou autor.
    /// </summary>
    /// <param name="titulo">Título ou parte do título do livro.</param>
    /// <param name="genero">Gênero literário do livro.</param>
    /// <param name="autorId">ID do autor relacionado ao livro.</param>
    /// <returns>Lista de livros que atendem aos filtros informados.</returns>
    /// <response code="200">Busca realizada com sucesso.</response>
    [HttpGet("buscar")]
    [ProducesResponseType(typeof(IEnumerable<Livro>), StatusCodes.Status200OK)]
    public IActionResult Buscar(
        [FromQuery] string? titulo,
        [FromQuery] string? genero,
        [FromQuery] int? autorId)
    {
        var resultados = _repo.BuscarLivros(titulo, genero, autorId);
        return Ok(resultados);
    }

    /// <summary>
    /// Cadastra um novo livro no sistema.
    /// </summary>
    /// <param name="livro">Objeto contendo os dados do livro.</param>
    /// <returns>O livro criado.</returns>
    /// <response code="201">Livro criado com sucesso.</response>
    /// <response code="400">Dados inválidos enviados na requisição.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Livro), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Criar([FromBody] Livro livro)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var criado = _repo.CriarLivro(livro);
        return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
    }

    /// <summary>
    /// Atualiza os dados de um livro existente.
    /// </summary>
    /// <param name="id">ID do livro que será atualizado.</param>
    /// <param name="livro">Novos dados do livro.</param>
    /// <returns>Resultado da atualização.</returns>
    /// <response code="204">Livro atualizado com sucesso.</response>
    /// <response code="404">Livro não encontrado.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Atualizar(int id, [FromBody] Livro livro)
    {
        if (!_repo.AtualizarLivro(id, livro))
            return NotFound(new { mensagem = $"Livro com ID {id} não encontrado." });

        return NoContent();
    }

    /// <summary>
    /// Remove um livro do sistema.
    /// </summary>
    /// <param name="id">ID do livro que será removido.</param>
    /// <returns>Resultado da remoção.</returns>
    /// <response code="204">Livro removido com sucesso.</response>
    /// <response code="404">Livro não encontrado.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Remover(int id)
    {
        if (!_repo.RemoverLivro(id))
            return NotFound(new { mensagem = $"Livro com ID {id} não encontrado." });

        return NoContent();
    }
}