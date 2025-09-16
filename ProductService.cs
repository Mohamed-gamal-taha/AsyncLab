using AsyncLab.Repo_layer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AsyncLab.Domain_layer;

namespace AsyncLab.Service
{
    public interface IProductService
        {
            Task<Product?> GetByIdAsync(int id);
            Task<IEnumerable<Product>> GetAllAsync();
            Task<bool> AddAsync(Product product);
            Task UpdateAsync(Product product);
            Task DeleteAsync(int id);
        }

        public class ProductService : IProductService
        {
            private readonly IProductRepository _repository;
            private static int _idCounter = 1;

            public ProductService(IProductRepository repository)
            {
                _repository = repository;
            }

            public async Task<Product?> GetByIdAsync(int id)
            {
                var product = await _repository.GetByIdAsync(id);
                return (product != null && product.Quantity > 0) ? product : null;
            }

            public async Task<IEnumerable<Product>> GetAllAsync()
            {
                var products = await _repository.GetAllAsync();
                return products.Where(p => p.Quantity > 0);
            }

            public async Task<bool> AddAsync(Product product)
            {
                if (product.Price <= 0)
                    return false;

                product.Id = _idCounter++;
                product.CreatedAt = DateTime.UtcNow;

                await _repository.AddAsync(product);
                return true;
            }

            public async Task UpdateAsync(Product product)
            {
                await _repository.UpdateAsync(product);
            }

            public async Task DeleteAsync(int id)
            {
                await _repository.DeleteAsync(id);
            }
        }
    
}
