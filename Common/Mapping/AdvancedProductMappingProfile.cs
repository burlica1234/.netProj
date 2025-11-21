using AutoMapper;
using Lab4.Features.Products;
using Lab4.Features.Products.DTOs;
using System.Globalization;

namespace Lab4.Mapping;

public class AdvancedProductMappingProfile : Profile
{
    public AdvancedProductMappingProfile()
    {
        CreateMap<Product, ProductProfileDto>()
            .ForCtorParam("Id",                  opt => opt.MapFrom(s => s.Id))
            .ForCtorParam("Name",                opt => opt.MapFrom(s => s.Name))
            .ForCtorParam("Brand",               opt => opt.MapFrom(s => s.Brand))
            .ForCtorParam("SKU",                 opt => opt.MapFrom(s => s.SKU))
            .ForCtorParam("CategoryDisplayName", opt => opt.MapFrom(s => s.Category.ToString()))
            .ForCtorParam("Price",               opt => opt.MapFrom(s => s.Price))
            .ForCtorParam("FormattedPrice",      opt => opt.MapFrom(s => FormatPrice(s)))
            .ForCtorParam("ReleaseDate",         opt => opt.MapFrom(s => s.ReleaseDate))
            .ForCtorParam("CreatedAt",           opt => opt.MapFrom(s => s.CreatedAt))
            .ForCtorParam("ImageUrl",            opt => opt.MapFrom(s => FilterImageUrl(s.ImageUrl)))
            .ForCtorParam("IsAvailable",         opt => opt.MapFrom(s => s.StockQuantity > 0))
            .ForCtorParam("StockQuantity",       opt => opt.MapFrom(s => s.StockQuantity))
            .ForCtorParam("ProductAge",          opt => opt.MapFrom(s => GetProductAge(s.ReleaseDate)))
            .ForCtorParam("BrandInitials",       opt => opt.MapFrom(s => GetBrandInitials(s.Brand)))
            .ForCtorParam("AvailabilityStatus",  opt => opt.MapFrom(s => s.StockQuantity > 0 ? "Available" : "Unavailable"));
    }

    private static string FormatPrice(Product s)
    {
        var price = s.Price;
        if (s.Category == ProductCategory.Home && s.Price >= 100)
            price = s.Price * 0.9m; // exemplu de discount
        return price.ToString("C2", CultureInfo.GetCultureInfo("ro-RO"));
    }

    private static string GetProductAge(DateTime release)
    {
        var days = (DateTime.UtcNow.Date - release.Date).TotalDays;
        if (days < 30) return $"{(int)days} days";
        if (days < 365) return $"{(int)(days / 30)} months";
        return $"{(int)(days / 365)} years";
    }

    private static string GetBrandInitials(string brand)
    {
        if (string.IsNullOrWhiteSpace(brand)) return "";
        var parts = brand.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return string.Concat(parts.Select(p => char.ToUpperInvariant(p[0])));
    }

    private static string? FilterImageUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;
        if (!Uri.TryCreate(url, UriKind.Absolute, out var u)) return null;
        if (u.Scheme is not ("http" or "https")) return null;
        var okExt = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }
            .Any(ext => u.AbsolutePath.EndsWith(ext, StringComparison.OrdinalIgnoreCase));
        return okExt ? url : null;
    }
}
