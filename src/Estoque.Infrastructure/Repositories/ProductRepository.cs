using Estoque.Domain.Entities;
using Estoque.Domain.Repositories;
using Estoque.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Estoque.Infrastructure.Repositories;

public class ProductRepository(StockDbContext db) : IProductRepository
{
    public Task<List<Product>> GetAllAsync() =>
        db.Products.AsNoTracking().Include(p => p.Category).OrderBy(p => p.Name).ToListAsync();

    public Task<Product?> GetByIdAsync(int id) =>
        db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);

    public async Task AddAsync(Product product)
    {
        db.Products.Add(product);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        db.Products.Update(product);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Product product)
    {
        db.Products.Remove(product);
        await db.SaveChangesAsync();
    }

    public Task<bool> CategoryExistsAsync(int categoryId) =>
        db.Categories.AnyAsync(c => c.Id == categoryId);
}
