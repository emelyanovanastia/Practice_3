
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProductClientApp.Models;
using ProductClientApp.Services;
using System.Diagnostics;
using System.Text.Json;

namespace ProductClientApp.Controllers;

[Authorize]
public class CategoriesController : Controller
{

    private readonly ProductClientService _service;

    public CategoriesController(ProductClientService productClientService)
    {
        _service = productClientService;
    }
        

    [HttpGet]
    public async Task<IActionResult> Index()
    {

        var responseData = await _service.GetCategoriesAll();

        return View(responseData);
    }

    // фильтрация
    [HttpPost]
    public async Task<IActionResult> Index(string? search)
    {

        var responseData = await _service.SearchCategories(search);

        return View(responseData);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Category());
    }

    [HttpPost]
    public async Task<RedirectToActionResult> Create(Category category)
    {

        await _service.CreateCategory(category);

        return RedirectToAction(nameof(Index));
    }


    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {

        var responseData = await _service.GetCategoryById(id);

        return View(responseData);
    }

    //редактирование
    [HttpPost]
    public async Task<IActionResult> Edit(Category category)
    {
        await _service.EditCategory(category);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int? id)
    {

        await _service.DeleteCategory(id);

        return RedirectToAction(nameof(Index));
    }

}