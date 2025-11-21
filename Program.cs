using AutoMapper;
using Lab4;
using Lab4.Common.Filters;
using Lab4.Features.Products;
using Lab4.Features.Products.DTOs;
using Lab4.Mapping;
using Lab4.Common.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache();


builder.Services.AddDbContext<ApplicationContext>(opt =>
    opt.UseInMemoryDatabase("ProductsDb"));


builder.Services.AddAutoMapper(typeof(AdvancedProductMappingProfile));


builder.Services.AddScoped<CreateProductHandler>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseMiddleware<CorrelationMiddleware>();
app.UseDeveloperExceptionPage();

app.MapPost("/products", async (
        CreateProductProfileRequest request,
        CreateProductHandler handler,
        HttpContext http
    ) =>
    {
        try
        {
            var dto = await handler.Handle(request, http.RequestAborted);
            return Results.Created($"/products/{dto.Id}", dto);
        }
        catch (InvalidOperationException ex)
        {
            return Results.Conflict(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] {ex}");
            return Results.Problem("Unexpected server error");
        }
    })
    .AddEndpointFilter(new ValidationFilter<CreateProductProfileRequest>())
    .WithName("CreateProduct")
    .ProducesValidationProblem(StatusCodes.Status400BadRequest)
    .Produces<ProductProfileDto>(StatusCodes.Status201Created)
    .Produces(StatusCodes.Status409Conflict)
    .Produces(StatusCodes.Status500InternalServerError);

app.MapGet("/", () => Results.Ok(new { ok = true }));

app.Run();

public partial class Program { }