using AutoMapper;
using Lab4.Features.Products;
using Lab4.Features.Products.DTOs;
using Lab4.Common.Logging;                
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Lab4.Features.Products;

public class CreateProductHandler
{
    private readonly ApplicationContext _db;
    private readonly IMemoryCache _cache;
    private readonly ILogger<CreateProductHandler> _logger;
    private readonly IMapper _mapper;

    private const string AllProductsCacheKey = "all_products";

    public CreateProductHandler(
        ApplicationContext db,
        IMemoryCache cache,
        ILogger<CreateProductHandler> logger,
        IMapper mapper)
    {
        _db = db;
        _cache = cache;
        _logger = logger;
        _mapper = mapper;
    }

    public async Task<ProductProfileDto> Handle(CreateProductProfileRequest req, CancellationToken ct)
    {
        
        var swTotal    = System.Diagnostics.Stopwatch.StartNew();
        var swValidate = System.Diagnostics.Stopwatch.StartNew();


        var operationId = Guid.NewGuid().ToString();
        
        _logger.LogInformation(new EventId(LogEvents.ProductCreationStarted, nameof(LogEvents.ProductCreationStarted)),
            "Product creation started | SKU={SKU} Name={Name} Brand={Brand} Category={Category}",
            req.SKU, req.Name, req.Brand, req.Category);
        
        var nameBrandExists = await _db.Products
            .AnyAsync(p => p.Name == req.Name && p.Brand == req.Brand, ct);

        swValidate.Stop();

        if (nameBrandExists)
        {
            _logger.LogWarning(new EventId(LogEvents.ProductValidationFailed, nameof(LogEvents.ProductValidationFailed)),
                "Duplicate Name+Brand detected | Name={Name} Brand={Brand}", req.Name, req.Brand);
            
            swTotal.Stop();
            _logger.LogProductCreationMetrics(new ProductCreationMetrics(
                OperationId: operationId,
                ProductName: req.Name,
                SKU: req.SKU,
                Category: req.Category,
                ValidationDuration: swValidate.Elapsed,
                DatabaseSaveDuration: TimeSpan.Zero,
                TotalDuration: swTotal.Elapsed,
                Success: false,
                ErrorReason: "Duplicate Name+Brand"
            ));

            throw new InvalidOperationException("A product with the same Name and Brand already exists.");
        }

        var product = new Product
        {
            Name          = req.Name.Trim(),
            Brand         = req.Brand.Trim(),
            SKU           = req.SKU.Replace(" ", ""),
            Category      = req.Category,
            Price         = req.Price,
            ReleaseDate   = req.ReleaseDate.Date,
            StockQuantity = req.StockQuantity,
            IsAvailable   = req.StockQuantity > 0,
            ImageUrl      = string.IsNullOrWhiteSpace(req.ImageUrl) ? null : req.ImageUrl.Trim(),
            CreatedAt     = DateTime.UtcNow
        };

     
        var swDb = System.Diagnostics.Stopwatch.StartNew();
        _logger.LogInformation(new EventId(LogEvents.DatabaseOperationStarted, nameof(LogEvents.DatabaseOperationStarted)),
            "DB save started");

        _db.Products.Add(product);
        await _db.SaveChangesAsync(ct);

        swDb.Stop();
        _logger.LogInformation(new EventId(LogEvents.DatabaseOperationCompleted, nameof(LogEvents.DatabaseOperationCompleted)),
            "DB save completed in {DbMs} ms", swDb.ElapsedMilliseconds);

      
        if (_cache.TryGetValue(AllProductsCacheKey, out _))
        {
            _cache.Remove(AllProductsCacheKey);
            _logger.LogInformation(new EventId(LogEvents.CacheOperationPerformed, nameof(LogEvents.CacheOperationPerformed)),
                "Cache invalidated for key {Key}", AllProductsCacheKey);
        }

        
        var dto = _mapper.Map<ProductProfileDto>(product);

        
        swTotal.Stop();
        _logger.LogProductCreationMetrics(new ProductCreationMetrics(
            OperationId: operationId,
            ProductName: req.Name,
            SKU: req.SKU,
            Category: req.Category,                     
            ValidationDuration: swValidate.Elapsed,
            DatabaseSaveDuration: swDb.Elapsed,
            TotalDuration: swTotal.Elapsed,
            Success: true,
            ErrorReason: null
        ));

        _logger.LogInformation(new EventId(LogEvents.ProductCreationCompleted, nameof(LogEvents.ProductCreationCompleted)),
            "Product created with Id {Id} (SKU {SKU}) in {Total} ms",
            product.Id, product.SKU, swTotal.ElapsedMilliseconds);

        return dto;
    }
}
