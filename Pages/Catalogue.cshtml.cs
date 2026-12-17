using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorDemo.Models;

namespace RazorDemo.Pages;

public class CatalogueModel : PageModel
{
    public List<Product> Products { get; private set; }
        = new();
    public string SelectedCategory { get; private set; }
        = "All";

    public void OnGet(string? category)
    {
        var all = new List<Product>
        {
            new() { Name = "Notebook",
                Category = "Stationery",
                Price = 8.50m, Stock = 20 },
            new() { Name = "Pen Set",
                Category = "Stationery",
                Price = 12.00m, Stock = 0 },
            new() { Name = "Wireless Mouse",
                Category = "Electronics",
                Price = 45.00m, Stock = 3 },
            new() { Name = "USB Hub",
                Category = "Electronics",
                Price = 59.90m, Stock = 10 }
        };

        SelectedCategory = category switch
        {
            "Stationery" => "Stationery",
            "Electronics" => "Electronics",
            _ => "All"
        };

        Products = SelectedCategory == "All"
            ? all
            : all.Where(p =>
                p.Category == SelectedCategory).ToList();
    }
}

