using asp3.Data;
using asp3.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();


builder.Services.AddSingleton<IProductRepository, InMemoryRepository>();
builder.Services.AddSingleton<ProductService>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.Run();