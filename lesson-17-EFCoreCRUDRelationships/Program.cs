using lesson_17_EFCoreCRUDRelationships;
using Microsoft.EntityFrameworkCore;

using var context = new AppDbContext();

if (!context.Categories.Any())
{
    var category = new Category { Name = "Electronics" };
    category.Products.Add(new Product { Name = "Keyboard", Price = 49.99m });
    category.Products.Add(new Product { Name = "Mouse", Price = 24.99m });

    context.Add(category);
    context.SaveChanges();
}

using var queryContext = new AppDbContext();

var category2 = queryContext.Categories.Include(c => c.Products).First();

Console.WriteLine(category2.Name);

foreach (var product in category2.Products)
Console.WriteLine($"- {product.Name}: {product.Price:C}");

using var updateContext = new AppDbContext();
var keyboard = updateContext.Products
.First(p => p.Name == "Keyboard");
keyboard.Price = 39.99m;
updateContext.SaveChanges();

using var deleteContext = new AppDbContext();
var electronics = deleteContext.Categories
.First(c => c.Name == "Electronics");
deleteContext.Remove(electronics);
deleteContext.SaveChanges();
