using System.ComponentModel.DataAnnotations;

namespace organizadorfinanceiro.Models;

public enum TipoMovimentacao { Saida, Entrada }
public enum CategoriaGasto { Salario, Moradia, Alimentacao, Transporte, Lazer, Saude, Internet, Luz, Agua, Outros }

public class Gasto
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Informe a descrição")]
    public string Descricao { get; set; } = string.Empty;

    [Required]
    public decimal Valor { get; set; }

    public TipoMovimentacao Tipo { get; set; }
    public CategoriaGasto Categoria { get; set; }
    public DateTime Data { get; set; } = DateTime.Now;
}
