
using Scalar.AspNetCore;
using FinGuard.Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using FinGuard.Application.Services;
using FluentValidation;
using FinGuard.API.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<TransactionRiskScoringService>();

builder.Services.AddControllers();

builder.Services.AddDbContext<FinGuardDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("FinGuardConnection")));

builder.Services.AddOpenApi();

builder.Services.AddScoped<TransactionRiskScoringService>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateTransactionRequestValidator>();

var app = builder.Build();

app.UseExceptionHandler("/error");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference(options =>
    {
        options.Servers = new List<ScalarServer>
        {
            new ScalarServer("http://localhost:5211")
        };
    });
}

app.MapControllers();

app.Run();
