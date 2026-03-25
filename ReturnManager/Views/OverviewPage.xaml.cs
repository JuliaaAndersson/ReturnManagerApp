using MongoDB.Driver;
using ReturnManager.Repositories;
using ReturnManager.Domain.Models;
using ReturnManager.Application.Interfaces;
using ReturnManager.Application.Services;

namespace ReturnManager.Views;

public partial class OverviewPage : ContentPage
{
    //Singleton
    private readonly CartServiceSingleton _cartService;

	public OverviewPage()
	{
		InitializeComponent();
        _cartService = CartServiceSingleton.CartService();
    }
    protected override void OnAppearing() //Körs varje gång sidan visas, här uppdateras collectionview + totalen så UI visar rätt.
    {
        base.OnAppearing();
        ProductList.ItemsSource = null;
        ProductList.ItemsSource = _cartService.Products;


        totalAmountOfProductsLabel.Text = $"Totalt antal artiklar är: {_cartService.TotalQuantity()} \n Totalpriset: {_cartService.TotalPrice()}";

    }
    private async void OnClickedGoToConfirmationPageAsync(object sender, EventArgs e)
    {
        if (!_cartService.Products.Any())
        {
            await DisplayAlert("Fel", "Din varukorg är tom", "Gå tillbaka");
            return;
        }

        var repo = new ProductRepositoryMongoDb();
        string orderId = Guid.NewGuid().ToString(); //Unikt slumpmässigt orderId som används för att koppla produkterna till en specifik order i databasen.

        try
        { //Här sparas allting till MongoDb
            foreach (var product in _cartService.Products)
            {
                product.OrderId = orderId;
                await repo.CreateProduct(product);
            }

            _cartService.Products.Clear();

            //Guid.NewGuid skapar ett unikt ID, görs om till en sträng, kortas ner till 8 tecken med små bokstäver.
            string confirmationNumber = Guid.NewGuid().ToString().Substring(0, 8).ToLower();
            await Navigation.PushAsync(new ConfirmationPage(confirmationNumber));
        }
        catch (MongoWriteException mwe)
        {
            await DisplayAlert("Databasfel", mwe.WriteError?.Message, "Okänt fel", "Ok");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Fel", "Fel vid sparandet till databas.", "Ok");
        }
    
    }

    private async void OnClickedAddMoreProductsAsync(object sender, EventArgs e)
    {
      
        await Navigation.PushAsync(new Views.TypeInPage());
    }

    private void OnClickedDeletedProductAsync(object sender, EventArgs e)
    {

        var product = ((Button)sender).BindingContext as Product;

        if (product != null)
        {
            _cartService.Products.Remove(product);

            //Uppdaterar själva view direkt 
            ProductList.ItemsSource = null;
            ProductList.ItemsSource = _cartService.Products;

            totalAmountOfProductsLabel.Text = $"Totalt antal artiklar är: {_cartService.TotalQuantity()}";
        }
    }

    private async void OnClickedGoToUpdatePageAsync(object sender, EventArgs e)
    {
        var product = ((Button)sender).BindingContext as Product;

        if (product != null)
        {
            await Navigation.PushAsync(new UpdatePage(product));
        }
    }

    private void OnClickedSortedByName(object sender, EventArgs e)
    {
        var sorted = _cartService.Products.OrderBy(p => p.ProductName).ToList();
        ProductList.ItemsSource = null;
        ProductList.ItemsSource = sorted;
    }

    private  void OnClickedSortedByPrice(object sender, EventArgs e)
    {
        var sorted = _cartService.Products.OrderBy(p => p.Price).ToList();
        ProductList.ItemsSource = null;
        ProductList.ItemsSource = sorted;
    }

    //Filtrerar produkterna baserat på den valda kategorin i picker, om "Alla" är valt så visas alla produkter.
    private void OnCategoryFilter(object sender, EventArgs e)
    {
        string selectedCategory = CategoryFilterPicker.SelectedItem?.ToString();

        if(selectedCategory == "Alla" || string.IsNullOrEmpty(selectedCategory))
        {
            ProductList.ItemsSource = _cartService.Products;
        }
        else
        {
            var filtered = _cartService.Products
                .Where(p => p.Category == selectedCategory)
                .ToList();

            ProductList.ItemsSource = filtered;
        }
    }
}