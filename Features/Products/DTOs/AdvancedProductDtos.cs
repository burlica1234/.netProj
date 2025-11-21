using System.ComponentModel.DataAnnotations;
using Lab4.Features.Products;

namespace Lab4.Features.Products.DTOs;

public class CreateProductProfileRequest
{
    [Required, MaxLength(200)] public string Name { get; set; } = default!;
    [Required, MaxLength(100)] public string Brand { get; set; } = default!;
    [Required, MaxLength(20)]  public string SKU { get; set; } = default!;
    [Required]                 public ProductCategory Category { get; set; }
    [Range(0.01, 100000)]     public decimal Price { get; set; }
    public DateTime           ReleaseDate { get; set; }
    public string?            ImageUrl { get; set; }
    [Range(0, 100000)]        public int StockQuantity { get; set; }
}
public record ProductProfileDto(
    Guid Id,
    string Name,
    string Brand,
    string SKU,
    string CategoryDisplayName,
    decimal Price,
    string FormattedPrice,
    DateTime ReleaseDate,
    DateTime CreatedAt,
    string? ImageUrl,
    bool IsAvailable,
    int StockQuantity,
    string ProductAge,
    string BrandInitials,
    string AvailabilityStatus
);