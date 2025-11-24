using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Sistema_Login.Models;

[Table("TabelaFuncionario")]
public partial class TabelaFuncionario
{
    [Key]
    public int Id { get; set; }

    public string Nome { get; set; } = null!;

    public double SalarioBase { get; set; }

    [StringLength(13)]
    public string Cargo { get; set; } = null!;
}
