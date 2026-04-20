using BibliotecaApi.Data;
using BibliotecaApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApi.Controllers;

/// <summary>
/// Controller responsável pelo gerenciamento dos autores da biblioteca.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AutoresController : ControllerBase
{
    private readonly BibliotecaRepository _repo;

    public AutoresController(BibliotecaRepository repo) => _repo = repo;

    /// <summary>
    /// Retorna a lista de todos os autores cadastrados.
    /// </summary>
    /// <returns>Uma lista com todos os autores.</returns>
    /// <response code="200">Autores retornados com sucesso.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Autor>), StatusCodes.Status200OK)]
    public IActionResult ObterTodos()
    {
        return Ok(_repo.ObterAutores());
    }

    /// <summary>
    /// Retorna um autor específico com base no ID informado.
    /// </summary>
    /// <param name="id">ID do autor.</param>
    /// <returns>Os dados do autor encontrado.</returns>
    /// <response code="200">Autor encontrado com sucesso.</response>
    /// <response code="404">Autor não encontrado.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Autor), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult ObterPorId(int id)
    {
        var autor = _repo.ObterAutorPorId(id);
        if (autor == null)
            return NotFound(new { mensagem = $"Autor com ID {id} não encontrado." });

        return Ok(autor);
    }

    /// <summary>
    /// Cadastra um novo autor no sistema.
    /// </summary>
    /// <param name="autor">Objeto contendo os dados do autor.</param>
    /// <returns>O autor criado.</returns>
    /// <response code="201">Autor criado com sucesso.</response>
    /// <response code="400">Dados inválidos enviados na requisição.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Autor), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Criar([FromBody] Autor autor)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var criado = _repo.CriarAutor(autor);
        return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
    }

    /// <summary>
    /// Atualiza os dados de um autor existente.
    /// </summary>
    /// <param name="id">ID do autor que será atualizado.</param>
    /// <param name="autor">Novos dados do autor.</param>
    /// <returns>Resultado da atualização.</returns>
    /// <response code="204">Autor atualizado com sucesso.</response>
    /// <response code="404">Autor não encontrado.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Atualizar(int id, [FromBody] Autor autor)
    {
        if (!_repo.AtualizarAutor(id, autor))
            return NotFound(new { mensagem = $"Autor com ID {id} não encontrado." });

        return NoContent();
    }

    /// <summary>
    /// Remove um autor do sistema.
    /// </summary>
    /// <param name="id">ID do autor que será removido.</param>
    /// <returns>Resultado da remoção.</returns>
    /// <response code="204">Autor removido com sucesso.</response>
    /// <response code="404">Autor não encontrado.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Remover(int id)
    {
        if (!_repo.RemoverAutor(id))
            return NotFound(new { mensagem = $"Autor com ID {id} não encontrado." });

        return NoContent();
    }
}