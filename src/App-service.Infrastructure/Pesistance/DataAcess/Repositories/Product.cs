using App_service.Infrastructure.Pesistance.DataAcess.Interfaces;
using App_service.Infrastructure.Pesistance.Database;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_service.Infrastructure.Pesistance.DataAcess.Repositories
{
    internal class Product(AppDbContext context) : IProductInterface
    {
        private readonly AppDbContext _context = context;
        public async Task AddProduct(Core.Domain_Models.Product product)
        {
            var entity =_context.Products.Add(product);
            await _context.SaveChangesAsync( );
        }

        public Task DeleteProduct(Guid id)
        {
           var entity = _context.Products.FirstOrDefault(p => p.Id == id);
            if (entity != null)
            {
                _context.Products.Remove(entity);
                return _context.SaveChangesAsync( );
            }
            throw new KeyNotFoundException($"Product with Id {id} not found.");
        }

        public async Task<List<Core.Domain_Models.Product>> GetAllProducts()
        {
           return await _context
                                .Products
                                .AsNoTracking()
                                .ToListAsync( );
        }

        public async Task<Core.Domain_Models.Product> GetProductById(Guid id)
        {
            return await _context.Products
                    .AsNoTracking( )
                    .FirstOrDefaultAsync(p => p.Id == id)
                    ?? throw new KeyNotFoundException($"Product with Id {id} not found.");
        }

        public async Task<Core.Domain_Models.Product> GetProductByName(string name)
        {
            return await _context.Products.AsNoTracking( ).FirstOrDefaultAsync(n => n.Name.Contains(name))?? throw new Exception("Product not found");
        }

        public Task UpdateProduct(Guid id)
        {
           var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                product.Name = product.Name;
                product.Description = product.Description;
                product.Price = product.Price;
                product.Stock = product.Stock;
                product.Image = product.Image;
                _context.Products.Update(product);
                return _context.SaveChangesAsync( );
            }
            throw new KeyNotFoundException($"Product with Id {product.Id} not found.");

        }
    }
}
