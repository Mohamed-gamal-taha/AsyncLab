using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AsyncLab.Domain_layer;
using AsyncLab.Service;


namespace AsyncLab.Repo_layer
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id);
        Task<IEnumerable<Product>> GetAllAsync();
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }

    public class ProductRepository : IProductRepository
    {
        private readonly List<Product> _products = new();

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await Task.Run(() =>
                _products.FirstOrDefault(p => p.Id == id));
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await Task.Run(() => _products.ToList());
        }

        public async Task AddAsync(Product product)
        {
            await Task.Run(() => _products.Add(product));
        }

        public async Task UpdateAsync(Product product)
        {
            await Task.Run(() =>
            {
                var existing = _products.FirstOrDefault(p => p.Id == product.Id);
                if (existing != null)
                {
                    existing.Name = product.Name;
                    existing.Quantity = product.Quantity;
                    existing.Price = product.Price;
                }
            });
        }

        public async Task DeleteAsync(int id)
        {
            await Task.Run(() =>
            {
                var product = _products.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    _products.Remove(product);
                }
            });
        }
    }
}
