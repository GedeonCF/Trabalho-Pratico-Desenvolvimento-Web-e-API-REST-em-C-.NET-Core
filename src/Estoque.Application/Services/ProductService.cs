using Estoque.Domain.Entities;
using Estoque.Domain.Repositories;

namespace Estoque.Application.Services;

public class ProductService(IProductRepository repository)
{
    public Task<List<Product>> GetAllAsync() => repository.GetAllAsync();
    public Task<Product?> GetByIdAsync(int id) => repository.GetByIdAsync(id);

    public async Task CreateAsync(Product product)
    {
        Validate(product);
        if (!await repository.CategoryExistsAsync(product.CategoryId))
            throw new ArgumentException("Selecione uma categoria existente.");
        await repository.AddAsync(product);
    }

    public async Task UpdateAsync(Product product)
    {
        Validate(product);
        var existing = await repository.GetByIdAsync(product.Id)
            ?? throw new KeyNotFoundException("Produto não encontrado.");
        if (!await repository.CategoryExistsAsync(product.CategoryId))
            throw new ArgumentException("Selecione uma categoria existente.");
        existing.Name = product.Name.Trim();
        existing.Price = product.Price;
        existing.Quantity = product.Quantity;
        existing.CategoryId = product.CategoryId;
        await repository.UpdateAsync(existing);
    }

    public async Task DeleteAsync(int id)
    {
        var product = await repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Produto não encontrado.");
        await repository.DeleteAsync(product);
    }

    private static void Validate(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
            throw new ArgumentException("O nome do produto é obrigatório.");
        if (product.Price < 0)
            throw new ArgumentException("O preço não pode ser negativo.");
        if (product.Quantity < 0)
            throw new ArgumentException("A quantidade não pode ser negativa.");
        product.Name = product.Name.Trim();
    }
}
