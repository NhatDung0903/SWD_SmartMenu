using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Domain.DomainModel.Menus;

namespace SmartMenu.Application.Contracts.Menus;

public interface IMenuService
{
    Task<Category> CreateCategoryAsync(string name, CancellationToken cancellationToken = default);
    Task<Category> UpdateCategoryAsync(Guid categoryId, string name, CancellationToken cancellationToken = default);
    Task<Product> CreateProductAsync(string sku, string name, Guid categoryId, decimal price, CancellationToken cancellationToken = default);
    Task<Product> UpdateProductAsync(Guid productId, string name, string description, decimal price, string imageUrl, string nutritionJson, CancellationToken cancellationToken = default);
    Task BulkImportAsync(Stream csvStream, CancellationToken cancellationToken = default);
}
