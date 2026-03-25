using ReturnManager.Application.Interfaces;
using ReturnManager.Application.Services;
using ReturnManager.Data;

namespace ReturnManager.Views;

public partial class UserPage : ContentPage
{
    //DI
    private readonly IAuthService _authService;

    //Singleton
    private readonly CartServiceSingleton _cartService;
    public UserPage(IAuthService authService)
	{
		InitializeComponent();
        _cartService = CartServiceSingleton.CartService(); 
        _authService = authService;

    }

    private async void OnClickedNextPageAsync(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Views.TypeInPage());
    }

    private async void OnClickedGoToShowQrPageAsync(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Views.ShowQrPage());
    }

    private async void OnClickedGoToOrderHistoryPageAsync(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Views.OrderHistoryPage());
    }
}