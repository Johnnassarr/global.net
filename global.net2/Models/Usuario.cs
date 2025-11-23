using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("USUARIOS")] // Nome da tabela em Oracle deve ser em maiúsculas
public class Usuario
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("NOME")]
    [MaxLength(100)]
    public string Nome { get; set; }

    [Column("TOTAL_ESTRELAS")]
    public int TotalEstrelas { get; set; }
}
