using System.Text.Json.Serialization;
using back_end.src.Helper;
using back_end.src.PolicyHub.Api.Middleware;
using back_end.src.PolicyHub.Application.Validators;
using back_end.src.PolicyHub.Infrastructure.Persistence;
using back_end.src.PolicyHub.Infrastructure.Persistence.Seed;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? Environment.GetEnvironmentVariable("ConnectionString");

builder.Services.AddDbContext<PolicyHubDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddValidatorsFromAssemblyContaining<CustomerReqDtoValidator>();
builder.Services.AddScoped<FluentValidationActionFilter>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(kvp => kvp.Value?.Errors.Count > 0)
            .ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

        var pd = ProblemDetailsFactoryHelper.Create(
            context.HttpContext,
            StatusCodes.Status400BadRequest,
            "Validation failed",
            "https://example.com/errors/validation",
            "One or more validation errors occurred.",
            errors);

        return new BadRequestObjectResult(pd)
        {
            ContentTypes = { "application/problem+json" }
        };
    };
});
builder.Services.AddControllers(options =>
    options.Filters.Add<FluentValidationActionFilter>()
).AddJsonOptions(options =>
options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter())

);
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddServices();
builder.Services.AddRepositories();
builder.Services.AddHealthChecks();
builder.Services.AddProblemDetails();
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:3000"];
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PolicyHubDbContext>();
    await db.Database.MigrateAsync();
    await PolicyHubSeed.SeedAsync(db);
}

app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseAuthorization();
app.UseMiddleware<GlobalExceptionMiddleware>();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
