using ReturnManager.Application.Interfaces;
using ReturnManager.Application.Services;
using ReturnManager.Data;
using ReturnManager.Domain.Models;
using ReturnManager.Services;
namespace ReturnManager
{
    public partial class MainPage : ContentPage
    {
        //Dependency Injection
        private readonly IAuthService _authService;

        //Singleton
        private readonly CartServiceSingleton _cartService;
        public MainPage(IAuthService authService)
        {
            InitializeComponent();
            _cartService = CartServiceSingleton.CartService(); 
            _authService = authService;
        }

        private async void OnClickedGoToLoginPageAsync(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Views.LoginPage(_authService));
        }
    }
}
