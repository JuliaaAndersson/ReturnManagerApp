using ReturnManager.Domain.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReturnManager.Application.Services
{
    public class CartServiceSingleton 
    {
        //Används för att hantera varukorgen i hela applikationen utan att behöva skapa nya instanser varje gång.
        private static readonly CartServiceSingleton _instance = new CartServiceSingleton();

        //Metoden returernar samma instans varje gång den anropas, så att alla delar av applikationen arbetar med samma varukorg.
        public static CartServiceSingleton CartService()
        {
            return _instance;
        }

        
        public ObservableCollection<Product> Products { get; private set; }


        //Privat Konstruktor så ingen annann kan skapa en instans.
        private CartServiceSingleton()
        {
            Products = new ObservableCollection<Product>();
        }


        public void AddProduct(Product product)
        {
            Products.Add(product);
        }
        public void RemoveProduct(Product product)
        {
            Products.Remove(product);
        }
        public void ClearProducts()
        {
            Products.Clear();
        }
        public int TotalQuantity()
        {
            return Products.Sum(p => p.Quantity);
        }
        public int TotalPrice()
        {
            return Products.Sum(p => p.Price * p.Quantity);

        }
    }
}
