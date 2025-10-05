using App_service.Core.Domain_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_service.Infrastructure.Pesistance.DataAcess.Interfaces
{
    internal interface IProductInterface
    {
        Task<Product> GetProductByName(string name);

        Task<Product> GetProductById(Guid id);

        Task<List<Product>> GetAllProducts();

        Task AddProduct(Product product);

        Task UpdateProduct(Guid id);

        Task DeleteProduct(Guid id);

    }
}
