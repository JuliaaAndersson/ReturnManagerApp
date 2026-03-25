using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReturnManager.Domain.Models;

namespace ReturnManager.Repositories
{
    public interface IProductRepository
    {
        Task<List<Product>> ReadProducts();
        Task CreateProduct(Product product);

    }
}
