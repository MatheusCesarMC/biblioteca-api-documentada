using System.ComponentModel.DataAnnotations;

namespace BibliotecaApi.Models;

/// <summary>
/// Representa o empréstimo de um livro para um usuário.
/// </summary>
public class Emprestimo
{
    /// <summary>
    /// Identificador único do empréstimo.
    /// </summary>
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>
    /// Identificador do livro emprestado.
    /// </summary>
    /// <example>2</example>
    [Required]
    public int LivroId { get; set; }

    /// <summary>
    /// Nome do usuário que realizou o empréstimo.
    /// </summary>
    /// <example>João da Silva</example>
    [Required(ErrorMessage = "O nome do usuário é obrigatório.")]
    [StringLength(200)]
    public string NomeUsuario { get; set; } = string.Empty;

    /// <summary>
    /// Data em que o empréstimo foi realizado.
    /// </summary>
    /// <example>2026-04-20T10:00:00Z</example>
    public DateTime DataEmprestimo { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data prevista para devolução do livro.
    /// </summary>
    /// <example>2026-05-04T10:00:00Z</example>
    public DateTime DataDevolucaoPrevista { get; set; } = DateTime.UtcNow.AddDays(14);

    /// <summary>
    /// Data em que o livro foi devolvido efetivamente.
    /// </summary>
    /// <example>2026-05-02T14:30:00Z</example>
    public DateTime? DataDevolucaoEfetiva { get; set; }

    /// <summary>
    /// Situação atual do empréstimo.
    /// </summary>
    /// <example>Ativo</example>
    public StatusEmprestimo Status { get; set; } = StatusEmprestimo.Ativo;
}

/// <summary>
/// Define os possíveis estados de um empréstimo.
/// </summary>
public enum StatusEmprestimo
{
    /// <summary>
    /// O empréstimo está em andamento.
    /// </summary>
    Ativo,

    /// <summary>
    /// O livro já foi devolvido.
    /// </summary>
    Devolvido,

    /// <summary>
    /// O prazo de devolução foi ultrapassado.
    /// </summary>
    Atrasado
}