using ReturnManager.Application.Services;
using ReturnManager.Domain.Models;
using ReturnManager.ViewModels;
namespace ReturnManager.Views;

public partial class UpdatePage : ContentPage
{
    private readonly Product _product; //Sparar produkten som ska uppdateras
    private NumberViewModel numberViewModel; //ViewModel för att hantera antalet artiklar.

    public UpdatePage(Product product)
    {
        InitializeComponent();

        _product = product;
        numberViewModel = new NumberViewModel(_product.Quantity); //intitierar viewmodel med produktens nuvarande antal

        //Här sätts all information om produkten in i UI.
        productNameLabel.Text = _product.ProductName;
        CategoryLabel.Text = $"Kategori: {_product.Category}";
        PriceLabel.Text = $"Pris: {_product.Price} kr";
        quantityLabel.Text = $"Nuvarande antal: {_product.Quantity.ToString()}";
        NewNumberText.Text = numberViewModel.Number.ToString();
    }

    private async void OnClickedUpdatedProductAsync(object sender, EventArgs e)
    {
        if(numberViewModel.Number == 0)
        {
           CartServiceSingleton.CartService().RemoveProduct(_product); //Om antal sätts till 0 så tas produkten bort från varukorgen.
        }
        else
        {
            _product.Quantity = numberViewModel.Number;
        }

        await Navigation.PopAsync();
    }

    private void OnClickedPlusUpdatedProductAsync(object sender, EventArgs e)
    {
        if (numberViewModel.Number < _product.Stock)
        {
            numberViewModel.IncreaseNumber();
            NewNumberText.Text = numberViewModel.Number.ToString();
        }
        else
        {
            DisplayAlert("Fel", $"Du kan inte lägga till fler än {_product.Stock} av denna produkt", "ok");
        }
    }

    private void OnClickedMinusUpdatedProductAsync(object sender, EventArgs e)
    {
        numberViewModel.DecreaseNumber();
        NewNumberText.Text = numberViewModel.Number.ToString();

    }
}