using EShopp.Aplication.Abstacts;
using EShopp.DAL.Context;
using EShopp.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace EShopp.Web.Controllers;

public class ProductController : Controller
{
    private readonly IProductService _productService;
    private readonly EShoppDbContext _context; 

    public ProductController(IProductService productService, EShoppDbContext context)
    {
        _productService = productService;
        _context = context;
    }

    [HttpGet]
    public IActionResult CreateProduct()
    {
        var categories = _context.Set<Category>().ToList();
        ViewBag.Categories = categories ?? new List<Category>();
        return View();
    }

    [HttpPost]
    public IActionResult CreateProduct(Product product)
    {
        _productService.AddProduct(product);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProducts()
    {
        var products = await _productService.GetAllProductsAsync();
        return View(products);
    }

    public async Task<IActionResult> DeleteProduct(int id)
    {
        await _productService.RemoveProduct(id);
        return RedirectToAction("GetAllProducts");
    }
}
