using MongoDB.Driver;
using ReturnManager.Repositories;
using ReturnManager.Domain.Models;

namespace ReturnManager.Views;

public partial class OrderHistoryPage : ContentPage
{
    //Dependency Injection
    private readonly IProductRepository _productRepository;

    private List<Product> _allProducts = new List<Product>();

    //Func håller det aktuella filter som ska appliceras på listan av produkter.
    private Func<Product, bool> _currentFilter;
    public OrderHistoryPage(IProductRepository productRepository)
	{
		InitializeComponent();
        _productRepository = productRepository;
        LoadOrderHistoryAsync();
       
		
	}
    public OrderHistoryPage() : this(new ProductRepositoryMongoDb())
    {
        //För att inte behöva implementera IServiceProivder så skapar jag en tom konstruktor så att applikationen kan
        //navigera och köras.
    }
  
    private async void LoadOrderHistoryAsync()
    {
        try
        {
            _allProducts = await _productRepository.ReadProducts();
            ApplyFilter();
        }
        catch (MongoConnectionException mce)
        {
            await DisplayAlert("Fel", "Kunde inte ansluta till databasen: " + mce, "Ok");
        }
        catch (MongoWriteException mwe)
        {
            await DisplayAlert("Fel", "Fel vid läsningen av data: " + mwe, "Ok");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Fel", "Något gick fel: " + ex, "Ok");
        }
    }

    private void ApplyFilter()
    {
        if(_allProducts == null)
        {
            ProductList.ItemsSource = null;
            return;
        }

        IEnumerable<Product> filtered = _allProducts;
        
        if(_currentFilter != null)
        {
            filtered = filtered.Where(_currentFilter);
        }
               var orders = filtered
                                  .GroupBy(p => p.OrderId)
                                  .Take(3)
                                  .Select(g => new
                                  {
                                      OrderId = g.Key,
                                      Products = g.ToList(),
                                      ProductsCount = g.Count(),
                                      ProductSum = g.Sum(p => p.Quantity),
                                      TotalPrice = g.Sum(p => p.Price * p.Quantity)

                                  })
                                  .ToList();
        ProductList.ItemsSource = orders;
    }

  

    private async void OnClickedBackToMainPageAsync(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void OnClickedShowAll(object sender, EventArgs e)
    {
        _currentFilter = null;
        ApplyFilter();
    }

    private void OnClickedFilterCategoryTools(object sender, EventArgs e)
    {
        _currentFilter = p => p.Category == "Verktyg";
        ApplyFilter();
    }

    private void OnClickedFilterPriceAbove100(object sender, EventArgs e)
    {
        _currentFilter = p => p.Price > 100;
        ApplyFilter();
    }

    private void OnClickedFilterCategoryEl(object sender, EventArgs e)
    {
        _currentFilter = p => p.Category == "El";
        ApplyFilter();

    }

    private void OnClickedFilterCategoryClothes(object sender, EventArgs e)
    {
        _currentFilter = p => p.Category == "Kläder";
        ApplyFilter();
    }
}