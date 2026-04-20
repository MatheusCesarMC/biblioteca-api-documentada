using BibliotecaApi.Data;
using BibliotecaApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApi.Controllers;

/// <summary>
/// Controller responsável pelo gerenciamento dos empréstimos de livros.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class EmprestimosController : ControllerBase
{
    private readonly BibliotecaRepository _repo;

    public EmprestimosController(BibliotecaRepository repo) => _repo = repo;

    /// <summary>
    /// Retorna a lista de todos os empréstimos cadastrados.
    /// </summary>
    /// <returns>Uma lista com todos os empréstimos.</returns>
    /// <response code="200">Empréstimos retornados com sucesso.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Emprestimo>), StatusCodes.Status200OK)]
    public IActionResult ObterTodos()
    {
        return Ok(_repo.ObterEmprestimos());
    }

    /// <summary>
    /// Retorna um empréstimo específico com base no ID informado.
    /// </summary>
    /// <param name="id">ID do empréstimo.</param>
    /// <returns>Os dados do empréstimo encontrado.</returns>
    /// <response code="200">Empréstimo encontrado com sucesso.</response>
    /// <response code="404">Empréstimo não encontrado.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Emprestimo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult ObterPorId(int id)
    {
        var emprestimo = _repo.ObterEmprestimoPorId(id);
        if (emprestimo == null)
            return NotFound(new { mensagem = $"Empréstimo com ID {id} não encontrado." });

        return Ok(emprestimo);
    }

    /// <summary>
    /// Registra um novo empréstimo de livro.
    /// </summary>
    /// <param name="emprestimo">Objeto contendo os dados do empréstimo.</param>
    /// <returns>O empréstimo criado.</returns>
    /// <response code="201">Empréstimo criado com sucesso.</response>
    /// <response code="400">Dados inválidos enviados na requisição.</response>
    /// <response code="409">Livro não encontrado ou indisponível para empréstimo.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Emprestimo), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Criar([FromBody] Emprestimo emprestimo)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var criado = _repo.CriarEmprestimo(emprestimo);
        if (criado == null)
            return Conflict(new { mensagem = "Livro não encontrado ou não está disponível para empréstimo." });

        return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
    }

    /// <summary>
    /// Registra a devolução de um livro emprestado.
    /// </summary>
    /// <param name="id">ID do empréstimo que será finalizado.</param>
    /// <returns>Mensagem de sucesso e os dados atualizados do empréstimo.</returns>
    /// <response code="200">Livro devolvido com sucesso.</response>
    /// <response code="404">Empréstimo não encontrado ou já devolvido.</response>
    [HttpPatch("{id:int}/devolver")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Devolver(int id)
    {
        if (!_repo.DevolverLivro(id))
            return NotFound(new { mensagem = "Empréstimo não encontrado ou já devolvido." });

        var emprestimo = _repo.ObterEmprestimoPorId(id);
        return Ok(new { mensagem = "Livro devolvido com sucesso.", emprestimo });
    }
}