using ReturnManager.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReturnManager.Data
{
    internal class MockApi 
    {

        private static List<Product> products = new List<Product>()
        {
           new Product { ProductName = "Borrmaskin", ArticleNumber = "BM123" ,Category = "Verktyg", Price = 1999 },
           new Product {ProductName = "Glödlampa",  ArticleNumber = "GL456" ,Category = "El", Price = 49},
           new Product {ProductName = "Jacka", ArticleNumber = "JK789" , Category = "Kläder", Price = 399},
           new Product { ProductName = "Cirkelsåg", ArticleNumber = "BM127" ,Category = "Verktyg", Price = 2499 },
           new Product {ProductName = "Skarvsladd",  ArticleNumber = "GL453" ,Category = "El", Price = 99},
           new Product {ProductName = "Hantverksbyxa", ArticleNumber = "JK762" , Category = "Kläder", Price = 699},
           new Product { ProductName = "Skruvdragare", ArticleNumber = "BM194" ,Category = "Verktyg", Price = 999 },
           new Product {ProductName = "Takdosa",  ArticleNumber = "GL412" ,Category = "El", Price = 19},
           new Product {ProductName = "T-shirt", ArticleNumber = "JK799" , Category = "Kläder", Price = 99}
        };

        //Här hämtas en specifik produkt baserat på artikelnummer användaren skriver in, sökningen är inte skiftlägeskänslig och ignorerar mellanslag.
        public static Product? GetArticle(string articleNumber)
        {
            try
            {  
                return products.FirstOrDefault(p => p.ArticleNumber?.Replace(" ", "").ToLower() == articleNumber.ToLower());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid sökning av artikel: {ex.Message}");
                return null;
            }

        }
     
        public static List<Product> GetProducts() => products;
    }
}
