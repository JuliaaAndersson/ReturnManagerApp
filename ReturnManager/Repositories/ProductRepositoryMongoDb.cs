using MongoDB.Driver;
using MongoDB.Driver.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReturnManager.Domain.Models;


namespace ReturnManager.Repositories
{
    public class ProductRepositoryMongoDb : IProductRepository
    {
        public async Task CreateProduct(Product product)
        {
            try
            {
                await Data.MongoDb.GetProductCollection().InsertOneAsync(product);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Fel vid skapade av produkten i DB" + ex.Message);
                throw;
            }

        }
        public async Task<List<Product>> ReadProducts()
        {
            try
            {
                List<Product> productsFromDb = await Data.MongoDb.GetProductCollection().AsQueryable().ToListAsync();
                return productsFromDb;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Fel vid hämtningen av produkterna i DB" + ex.Message);
                throw;
            }
        }
    }
}
