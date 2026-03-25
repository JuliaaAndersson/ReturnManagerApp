using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReturnManager.Domain.Models;

namespace ReturnManager.Data
{
    internal class MongoDb
    {
        private static MongoClient GetClient()
        {
            try
            {

                const string connectionUri = "MongodbAnrop/";
                var settings = MongoClientSettings.FromConnectionString(connectionUri);

                settings.ServerApi = new ServerApi(ServerApiVersion.V1);

                var client = new MongoClient(settings);
                return client;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Fel vid uppkopplingen mot MongoDb servern" + ex.Message);
                throw; //Här skickar jag vidare felet till repot.
            }
        }

        public static IMongoCollection<Product> GetProductCollection()
        {
            try
            {
                var client = GetClient();
                var database = client.GetDatabase("myProductDb");
                var productCollection = database.GetCollection<Product>("MyProducts");

                return productCollection;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Fel vid hämtningen av kollektionen" + ex.Message);
                throw;
            }
        }
    }
}
