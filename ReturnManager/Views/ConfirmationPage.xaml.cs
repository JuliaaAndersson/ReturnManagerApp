using ReturnManager.Application.Interfaces;
using ReturnManager.Application.Services;
using ReturnManager.Domain.Models;
namespace ReturnManager.Views;

public partial class ConfirmationPage : ContentPage
{


    public ConfirmationPage(string confirmationNumber)
    {
        InitializeComponent();
        ConfirmationNumber.Text = $"Ordernummer är: {confirmationNumber}";

    }
    private async void OnClickedBackToMainPageAsync(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }

    private async void OnClickedNewReturnAsync(object sender, EventArgs e)
    {
        CartServiceSingleton.CartService().Products.Clear(); //Rensar varukorgen för att användaren ska kunna göra en ny retur direkt efter att ha gjort en retur.
        await Navigation.PushAsync(new TypeInPage());
    }
}