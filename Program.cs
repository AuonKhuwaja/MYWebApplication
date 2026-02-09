using Microsoft.EntityFrameworkCore;
using MYWebApplication.DBConnection;
using MYWebApplication.Repository.Implementation;
using MYWebApplication.Repository.Interface;
using MYWebApplication.Service.Implementation;
using MYWebApplication.Service.Interface;
using System;

var builder = WebApplication.CreateBuilder(args);
#region Repository DI
//Repository DI
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
#endregion

#region Service DI
//Service DI
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProductService, ProductService>();


#endregion
builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "My API v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
