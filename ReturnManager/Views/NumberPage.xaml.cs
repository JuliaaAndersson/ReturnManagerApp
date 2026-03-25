
using ReturnManager.Domain.Models;
using ReturnManager.Application.Interfaces;
using ReturnManager.ViewModels;
using ReturnManager.Application.Services;
namespace ReturnManager.Views;

public partial class NumberPage : ContentPage
{
    private Product _product;
    private NumberViewModel numberViewModel; //Hanterar aktuellt antal och logiken för att öka/minska det

    //Singleton
    private readonly CartServiceSingleton _cartService;

    public NumberPage (Product product)
    {
        InitializeComponent();
        _product = product;
        numberViewModel = new NumberViewModel(_product.Quantity);
        _cartService = CartServiceSingleton.CartService();

        //Här sätts all information om produkten in i UI.
        ProductNameLabel.Text = _product.ProductName;
        artNumberLabel.Text = _product.ArticleNumber;
        CategoryLabel.Text = _product.Category;
        PriceLabel.Text = $"Pris: {_product.Price} kr";
    }

 

    private async void OnClickedGoToOverviewPageAsync(object sender, EventArgs e)
    {
        if (numberViewModel.Number == 0)
        {
            await DisplayAlert("Fel", "Du måste välja ett antal", "ok");
            return;
        }

        if(numberViewModel.Number > _product.Stock)
        {
            await DisplayAlert("Fel", $"Du kan inte lägga till fler än {_product.Stock} av denna produkt", "ok");
            return;
        }

        _product.Quantity = numberViewModel.Number;
        _cartService.AddProduct(_product);

        await Navigation.PushAsync(new Views.OverviewPage());
    }

    private void OnClickedPlusNumberAsync(object sender, EventArgs e)
    {
        if(numberViewModel.Number < _product.Stock)
        {
            numberViewModel.IncreaseNumber();
            NumberText.Text = numberViewModel.Number.ToString();
        }
        else
        {
            DisplayAlert("Fel", $"Du kan inte lägga till fler än {_product.Stock} av denna produkt", "ok");
        }
    }

    private void OnClickedMinusNumberAsync(object sender, EventArgs e)
    {
        numberViewModel.DecreaseNumber();
        NumberText.Text = numberViewModel.Number.ToString();
    }
}