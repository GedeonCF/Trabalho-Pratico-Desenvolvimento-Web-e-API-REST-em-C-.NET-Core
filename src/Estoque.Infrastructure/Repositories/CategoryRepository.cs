using Estoque.Domain.Entities;
using Estoque.Domain.Repositories;
using Estoque.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Estoque.Infrastructure.Repositories;

public class CategoryRepository(StockDbContext db) : ICategoryRepository
{
    public Task<List<Category>> GetAllAsync() =>
        db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();

    public Task<Category?> GetByIdAsync(int id) => db.Categories.FindAsync(id).AsTask();

    public Task<bool> HasProductsAsync(int categoryId) =>
        db.Products.AnyAsync(p => p.CategoryId == categoryId);

    public async Task AddAsync(Category category)
    {
        db.Categories.Add(category);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        db.Categories.Update(category);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Category category)
    {
        db.Categories.Remove(category);
        await db.SaveChangesAsync();
    }
}
