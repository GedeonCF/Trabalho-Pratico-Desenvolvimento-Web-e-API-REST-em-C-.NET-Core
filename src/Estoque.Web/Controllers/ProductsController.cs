using Estoque.Application.Services;
using Estoque.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Estoque.Web.Controllers;

public class ProductsController(ProductService products, CategoryService categories) : Controller
{
    public async Task<IActionResult> Index() => View(await products.GetAllAsync());

    public async Task<IActionResult> Create()
    {
        await LoadCategories();
        return View(new Product());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product)
    {
        if (!ModelState.IsValid) { await LoadCategories(product.CategoryId); return View(product); }
        try { await products.CreateAsync(product); return RedirectToAction(nameof(Index)); }
        catch (ArgumentException ex)
        { ModelState.AddModelError("", ex.Message); await LoadCategories(product.CategoryId); return View(product); }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await products.GetByIdAsync(id);
        if (product is null) return NotFound();
        await LoadCategories(product.CategoryId);
        return View(product);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Product product)
    {
        if (!ModelState.IsValid) { await LoadCategories(product.CategoryId); return View(product); }
        try { await products.UpdateAsync(product); return RedirectToAction(nameof(Index)); }
        catch (Exception ex) when (ex is ArgumentException or KeyNotFoundException)
        { ModelState.AddModelError("", ex.Message); await LoadCategories(product.CategoryId); return View(product); }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var product = await products.GetByIdAsync(id);
        return product is null ? NotFound() : View(product);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await products.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategories(int? selected = null)
    {
        ViewBag.Categories = new SelectList(await categories.GetAllAsync(), "Id", "Name", selected);
    }
}
