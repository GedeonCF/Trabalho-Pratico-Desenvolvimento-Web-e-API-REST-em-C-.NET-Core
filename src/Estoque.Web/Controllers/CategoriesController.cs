using Estoque.Application.Services;
using Estoque.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Estoque.Web.Controllers;

public class CategoriesController(CategoryService service) : Controller
{
    public async Task<IActionResult> Index() => View(await service.GetAllAsync());

    public IActionResult Create() => View(new Category());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (!ModelState.IsValid) return View(category);
        try { await service.CreateAsync(category); return RedirectToAction(nameof(Index)); }
        catch (ArgumentException ex) { ModelState.AddModelError("", ex.Message); return View(category); }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var category = await service.GetByIdAsync(id);
        return category is null ? NotFound() : View(category);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Category category)
    {
        if (!ModelState.IsValid) return View(category);
        try { await service.UpdateAsync(category); return RedirectToAction(nameof(Index)); }
        catch (Exception ex) when (ex is ArgumentException or KeyNotFoundException)
        { ModelState.AddModelError("", ex.Message); return View(category); }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var category = await service.GetByIdAsync(id);
        return category is null ? NotFound() : View(category);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try { await service.DeleteAsync(id); return RedirectToAction(nameof(Index)); }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        { TempData["Error"] = ex.Message; return RedirectToAction(nameof(Index)); }
    }
}
