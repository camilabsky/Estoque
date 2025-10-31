using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Estoque.Data;
using Estoque.Models;

var builder = WebApplication.CreateBuilder(args);

// Porta fixa (opcional, facilita testes)
builder.WebHost.UseUrls("http://localhost:5099");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite("Data Source=estoque.db"));

var app = builder.Build();


    app.UseSwagger();
    app.UseSwaggerUI();


app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

var webTask = app.RunAsync();
Console.WriteLine("API online em http://localhost:5099 (Swagger em /swagger)");

Console.WriteLine("== EstoqueDbLab ==");
Console.WriteLine("Console + API executando juntos!");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("Escolha uma opção:");
    Console.WriteLine("1 - Cadastrar produto");
    Console.WriteLine("2 - Listar produtos");
    Console.WriteLine("3 - Atualizar produto (por Id)");
    Console.WriteLine("4 - Remover produto (por Id)");
    Console.WriteLine("0 - Sair");
    Console.Write("> ");

    var opt = Console.ReadLine();

    if (opt == "0") break;

    switch (opt)
    {
        case "1": await CreateProductsAsync(); break;
        case "2": await ListProductsAsync(); break;
        case "3": await UpdateProductsAsync(); break;
        case "4": await DeleteProductsAsync(); break;
        default: Console.WriteLine("Opção inválida."); break;
    }
}

await app.StopAsync();
await webTask;

async Task CreateProductsAsync()
{
    Console.Write("Nome: ");
    var name = (Console.ReadLine() ?? "").Trim();

    Console.Write("Categoria: ");
    var category = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

    Console.Write("Quantidade: ");
    var quantityStr = (Console.ReadLine() ?? "").Trim();

    if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(category))
    {
        Console.WriteLine("Nome e Categoria são obrigatórios.");
        return;
    }

    if (!int.TryParse(quantityStr, out var quantity) || quantity < 0)
    {
        Console.WriteLine("Quantidade deve ser um número válido e não negativo.");
        return;
    }

    using var db = new AppDbContext();
    var exists = await db.Produtos.AnyAsync(p => p.Nome == name);
    if (exists) { Console.WriteLine("Já existe um produto com esse nome."); return; }

    var product = new Produto { Nome = name, Categoria = category, Quantidade = quantity, CriadoEm = DateTime.UtcNow };
    db.Produtos.Add(product);
    await db.SaveChangesAsync();
    Console.WriteLine($"Cadastrado com sucesso! Id: {product.Id}");
}

async Task ListProductsAsync()
{
    using var db = new AppDbContext();
    var products = await db.Produtos.OrderBy(s => s.Id).ToListAsync();

    if (products.Count == 0) { Console.WriteLine("Nenhum produto encontrado."); return; }

    Console.WriteLine("Id | Nome                 | Categoria               | Quantidade | CriadoEm (UTC)");
    foreach (var p in products)
        Console.WriteLine($"{p.Id,2} | {p.Nome,-20} | {p.Categoria,-24} | {p.Quantidade,9} | {p.CriadoEm:yyyy-MM-dd HH:mm:ss}");
}

async Task UpdateProductsAsync()
{
    Console.Write("Informe o Id do produto a atualizar: ");
    if (!int.TryParse(Console.ReadLine(), out var id)) { Console.WriteLine("Id inválido."); return; }

    using var db = new AppDbContext();
    var product = await db.Produtos.FirstOrDefaultAsync(s => s.Id == id);
    if (product is null) { Console.WriteLine("Produto não encontrado."); return; }

    Console.WriteLine($"Atualizando Id {product.Id}. Deixe em branco para manter.");
    Console.WriteLine($"Nome atual : {product.Nome}");
    Console.Write("Novo nome  : ");
    var newName = (Console.ReadLine() ?? "").Trim();

    Console.WriteLine($"Categoria atual: {product.Categoria}");
    Console.Write("Nova categoria : ");
    var newCategory = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

    Console.WriteLine($"Quantidade atual: {product.Quantidade}");
    Console.Write("Nova quantidade : ");
    var newQuantity = Console.ReadLine();

    if (!string.IsNullOrWhiteSpace(newName)) product.Nome = newName;
    if (!string.IsNullOrWhiteSpace(newCategory))
    {
        var categoryTaken = await db.Produtos.AnyAsync(s => s.Categoria == newCategory && s.Id != id);
        if (categoryTaken) { Console.WriteLine("Já existe outro produto com essa categoria."); return; }
        product.Categoria = newCategory;
    }
    if (!string.IsNullOrWhiteSpace(newQuantity) && int.TryParse(newQuantity, out var qty) && qty >= 0)
    {
        product.Quantidade = qty;
    }
    else if (!string.IsNullOrWhiteSpace(newQuantity))
    {
        Console.WriteLine("Quantidade deve ser um número válido e não negativo.");
        return;
    }

    await db.SaveChangesAsync();
    Console.WriteLine("Produto atualizado com sucesso.");
}

async Task DeleteProductsAsync()
{
    Console.Write("Informe o Id do produto a remover: ");
    if (!int.TryParse(Console.ReadLine(), out var id)) { Console.WriteLine("Id inválido."); return; }

    using var db = new AppDbContext();
    var product = await db.Produtos.FirstOrDefaultAsync(s => s.Id == id);
    if (product is null) { Console.WriteLine("Produto não encontrado."); return; }

    db.Produtos.Remove(product);
    await db.SaveChangesAsync();
    Console.WriteLine("Produto removido com sucesso.");
}