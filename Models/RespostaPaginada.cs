namespace BibliotecaApi.Models;

/// <summary>
/// Representa uma resposta paginada retornada pela API.
/// </summary>
/// <typeparam name="T">Tipo dos itens retornados.</typeparam>
public class RespostaPaginada<T>
{
    /// <summary>
    /// Lista de itens da página atual.
    /// </summary>
    public List<T> Itens { get; set; } = new();

    /// <summary>
    /// Número da página atual.
    /// </summary>
    /// <example>1</example>
    public int Pagina { get; set; }

    /// <summary>
    /// Quantidade de itens por página.
    /// </summary>
    /// <example>10</example>
    public int TamanhoPagina { get; set; }

    /// <summary>
    /// Total de itens encontrados na consulta.
    /// </summary>
    /// <example>25</example>
    public int TotalItens { get; set; }

    /// <summary>
    /// Total de páginas disponíveis com base na quantidade de itens e no tamanho da página.
    /// </summary>
    /// <example>3</example>
    public int TotalPaginas => (int)Math.Ceiling((double)TotalItens / TamanhoPagina);
}