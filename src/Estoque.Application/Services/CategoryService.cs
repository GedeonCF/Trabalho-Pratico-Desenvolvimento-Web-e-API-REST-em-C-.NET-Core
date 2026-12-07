using Estoque.Domain.Entities;
using Estoque.Domain.Repositories;

namespace Estoque.Application.Services;

public class CategoryService(ICategoryRepository repository)
{
    public Task<List<Category>> GetAllAsync() => repository.GetAllAsync();
    public Task<Category?> GetByIdAsync(int id) => repository.GetByIdAsync(id);

    public async Task CreateAsync(Category category)
    {
        if (string.IsNullOrWhiteSpace(category.Name))
            throw new ArgumentException("O nome da categoria é obrigatório.");
        category.Name = category.Name.Trim();
        await repository.AddAsync(category);
    }

    public async Task UpdateAsync(Category category)
    {
        if (string.IsNullOrWhiteSpace(category.Name))
            throw new ArgumentException("O nome da categoria é obrigatório.");
        var existing = await repository.GetByIdAsync(category.Id)
            ?? throw new KeyNotFoundException("Categoria não encontrada.");
        existing.Name = category.Name.Trim();
        existing.Description = category.Description;
        await repository.UpdateAsync(existing);
    }

    public async Task DeleteAsync(int id)
    {
        var category = await repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Categoria não encontrada.");
        if (await repository.HasProductsAsync(id))
            throw new InvalidOperationException("Não é possível excluir uma categoria que possui produtos vinculados.");
        await repository.DeleteAsync(category);
    }
}
