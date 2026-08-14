namespace EnterpriseApi.DTOs;

public class ProductResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // Agrega esto
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty; // Agrega esto
    public int CategoryId { get; set; }
    public int StockQuantity { get; set; }
}