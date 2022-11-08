using System.Reflection;
using lp.Interfaces;
using lp.Repositories;
using lp.Store;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Mvc.ApiExplorer;

var builder = WebApplication.CreateBuilder(args);

using (var db = new Context())
{
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();
    db.Database.Migrate();
}

// Add services to the container.
builder.Services.AddEntityFrameworkSqlite().AddDbContext<Context>();
builder.Services.AddScoped<IRepository<Order>, OrdersRepository>();
builder.Services.AddScoped<IRepository<Product>, ProductsRepository>();

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(o =>
{
    // Add swagger options here
    o.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Order/Product Take Home API",
        Description = "An ASP.NET Core Web API for creating and viewing orders and products",
    });
    
    o.IncludeXmlComments(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "newhiretakehome.xml"));
    o.UseAllOfForInheritance();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(o =>
    {
        o.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
        o.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseCors(policy => { policy.WithHeaders("*"); policy.WithOrigins("*"); policy.WithMethods("*"); });

app.UseExceptionHandler(c => c.Run(async context =>
{
    // Add custom exception handling here for response generation

    var exception = context.Features
        .Get<IExceptionHandlerPathFeature>()
        ?.Error;
    await context.Response.WriteAsJsonAsync(exception.Message);
}));

app.Run();
