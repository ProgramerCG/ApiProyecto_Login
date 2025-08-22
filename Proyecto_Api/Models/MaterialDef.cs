using System.ComponentModel.DataAnnotations.Schema;

[Table("materiales_def")] // Mapea la clase al nombre real de la tabla
public class MaterialDef
{
    [Column("id")]
    public int? Id { get; set; } // Nullable según el TRY_CAST

    [Column("material")]
    public string? Material { get; set; } // Cambiado a nullable

    [Column("descripcion")]
    public string? Descripcion { get; set; } // Cambiado a nullable

    [Column("almacen")]
    public string? Almacen { get; set; } // Cambiado a nullable

    [Column("lote")]
    public string? Lote { get; set; } // Cambiado a nullable

    [Column("cantidad")]
    public decimal? Cantidad { get; set; } // Ya es nullable, correcto

    [Column("conteo")]
    public decimal? Conteo { get; set; } // Ya es nullable, correcto

    [Column("reconteo")]
    public decimal? Reconteo { get; set; } // Ya es nullable, correcto

    [Column("fec_reg")]
    public DateTime? FecReg { get; set; } // Ya es nullable, correcto

    [Column("obs")]
    public string? Obs { get; set; } // Cambiado a nullable

    [Column("local")]
    public string? Local { get; set; } // Cambiado a nullable

    [Column("umb")]
    public string? Umb { get; set; } // Cambiado a nullable

    [Column("parihuela")]
    public string? Parihuela { get; set; } // Cambiado a nullable

    [Column("ubicacion")]
    public string? Ubicacion { get; set; } // Cambiado a nullable

    [Column("fec")]
    public DateTime? Fec { get; set; } // Ya es nullable, correcto

    [Column("cta")]
    public string? Cta { get; set; } // Cambiado a nullable

    [Column("usuario")]
    public string? Usuario { get; set; } // Cambiado a nullable

    [Column("fec_sys")]
    public DateTime? FecSys { get; set; } // Ya es nullable, correcto

    [Column("estado")]
    public string? Estado { get; set; } // Cambiado a nullable
}