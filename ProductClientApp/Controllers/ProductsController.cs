using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProductClientApp.Models;
using ProductClientApp.Services;

namespace ProductClientApp.Controllers;

[Authorize]
public class ProductsController : Controller
{

    private readonly ProductClientService _productClientService;

    public ProductsController(ProductClientService productClientService)
    {
        _productClientService = productClientService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {

        var productData = await _productClientService.GetProductAll();
        
        var categories = await _productClientService.GetCategoriesAll();
        ViewBag.ProductCategories = categories;
        ViewBag.Categories = new SelectList(categories, "Id", "Name");

        return View(productData);
    }

    // фильтрация
    [HttpPost]
    public async Task<IActionResult> Index(string? search, int? categoryId)
    {

        var responseData = await _productClientService.SearchProducts(search, categoryId);

        var categories = await _productClientService.GetCategoriesAll();
        ViewBag.ProductCategories = categories;
        ViewBag.Categories = new SelectList(categories, "Id", "Name", categoryId);

        return View(responseData);
    }

    [HttpPost]
    public async Task<RedirectToActionResult> Create(Product product)
    {

        await _productClientService.CreateProduct(product);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var categories = await _productClientService.GetCategoriesAll();
        ViewBag.Categories = new SelectList(categories, "Id", "Name");
        return View(new Product());
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {

        var responseData = await _productClientService.GetProductById(id);
        
        if (responseData == null)
        {
            return NotFound();
        }

        var categories = await _productClientService.GetCategoriesAll();
        ViewBag.Categories = new SelectList(categories, "Id", "Name");

        return View(responseData);
    }

    //редактирование
    [HttpPost]
    public async Task<IActionResult> Edit(Product product)
    {
        await _productClientService.Edit(product);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _productClientService.GetProductById(id);

        var categories = await _productClientService.GetCategoriesAll();
        ViewBag.CategoryName = categories.FirstOrDefault(c => c.Id == product.CategoryId)?.Name;

        return View(product);
    }

    [HttpPost]
    [ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _productClientService.Delete(id);
        
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Error()
    {
        return View("Error", new ErrorViewModel
        {
            RequestId = System.Diagnostics.Activity.Current?.Id
                ?? HttpContext.TraceIdentifier
        });
    }
}