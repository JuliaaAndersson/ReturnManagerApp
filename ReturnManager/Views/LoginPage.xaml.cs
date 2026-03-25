using ReturnManager.Application.Interfaces;
using ReturnManager.Application.Services;

namespace ReturnManager.Views;

public partial class LoginPage : ContentPage
{
    //Dependency Injection
    private readonly IAuthService _authService;

    //Singleton
    private readonly CartServiceSingleton _cartService;

    private bool _isPasswordVisible = false;
    public LoginPage(IAuthService authService)
    {
        InitializeComponent();
        _authService = authService;
        _cartService = CartServiceSingleton.CartService(); 
    }


    private async void OnClickedGoBackToMainPageAsync(object sender, EventArgs e)
    {

        string username = Username.Text;
        string password = Password.Text;

        bool success = _authService.Login(username, password);

        if (success)
        {
            await Navigation.PushAsync(new Views.UserPage(_authService));
        }
        else
        {
            await DisplayAlert("Fel","Du angav fel användarnamn eller lösenord", "Ok");
        }

       
    }

    private void OnClickedPasswordVisibility(object sender, EventArgs e)
    {
        //Växlar mellan true eller false beroende på om användaren trycker på ögon ikonen eller inte.
        _isPasswordVisible = !_isPasswordVisible;

        //Sparar texten
        string currentText = Password.Text;

        //Byter lösenordsläget
        Password.IsPassword = !_isPasswordVisible;

        //Sätter tillbaka texten
        Password.Text = currentText;
    }
}