using System.ComponentModel.DataAnnotations;

namespace EnterpriseApi.DTOs;

public class ProductCreateDto
{
    [Required(ErrorMessage = "El nombre es Obligatorio")]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 10000, ErrorMessage = "El precio debe de ser Mayor a 0")]
    public decimal Price { get; set; }

    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "La categoria es Obligatoria")]
    public int CategoryId { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "La cantidad no puede ser negativo")]
    public int StockQuantity { get; set; }
}