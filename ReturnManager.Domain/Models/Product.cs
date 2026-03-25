using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReturnManager.Domain.Models
{
    public class Product
    {
        public string Id { get; set; } = Guid.NewGuid().ToString(); //Sätter ett unikt ID för varje produkt när den skapas.
        public string? ProductName { get; set; }
        public string ArticleNumber { get; set; }
        public int Quantity { get; set; }
        public DateTime Created { get; set; } = DateTime.UtcNow; //Skapar tidsstämpeln i UTC-tid istället för svensktid.
        public string OrderId { get; set; } = string.Empty;
        public int Price { get; set; }
        public string Category { get; set; } = string.Empty;
        public int Stock { get; set; } = 10;
    }
}
