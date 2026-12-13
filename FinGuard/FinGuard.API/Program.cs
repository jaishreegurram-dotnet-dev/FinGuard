
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference(options =>
    {
        options.Servers = new List<ScalarServer>
        {
            new ScalarServer("https://super-duper-lamp-vwq7wxww56rhxjpx-5211.app.github.dev")
        };
    });
}

app.MapControllers();

app.Run();
