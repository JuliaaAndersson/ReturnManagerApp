
using ReturnManager.Application.Interfaces;
using ReturnManager.Application.Services;
using ReturnManager.Data;
using ReturnManager.Domain.Models;
namespace ReturnManager.Views;

public partial class TypeInPage : ContentPage
{
    private readonly CartServiceSingleton _cartService; //Singleton
    private List<Product> _allProducts; //Alla produkter från MockApi
    public TypeInPage()
	{
		InitializeComponent();
        _cartService = CartServiceSingleton.CartService();

        _allProducts = MockApi.GetProducts(); //Hämtar alla produkter från MockApi och sätter det som datakälla för collection
        AvailableArticles.ItemsSource = _allProducts; 
    }
    protected override void OnAppearing() //Körs varje gång sidan visas, här återställs UI så det är redo för ny inmatning samt döljer felmeddelandet.
    {
        base.OnAppearing();

        ArticleNumberEntry.Text = ""; 
        errorLabel.IsVisible = false;
    }

    private async void OnClickedGoToNumberPageAsync(object sender, EventArgs e)
    {
        string artNumber = ArticleNumberEntry.Text?.Trim(); //tar bort mellanslag början/slut

        //Här hanterar jag om användare skriver in felformat.
        if (string.IsNullOrWhiteSpace(artNumber)) 
        {
            
            errorLabel.Text = "Du måste ange ett korrekt artikelnummer";
            errorLabel.IsVisible = true;
            return;
        }

        //Använder Regex som extra säkerhetsnät, dvs matchar de inte a-zA-Zeller0-9 får man ett felmeddelande.
        if (!System.Text.RegularExpressions.Regex.IsMatch(artNumber, @"^[a-zA-Z0-9]+$"))
        {
            errorLabel.Text = "Artikelnummret får endast innehålla bokstäver eller siffror";
            errorLabel.IsVisible = true;
            return;
        }

        var product = MockApi.GetArticle(artNumber); //Kollar i MockApi om det finns en artikel som matchar det inmatade artikelnumret.
        if(product == null)
        {
            errorLabel.Text = "Ingen artikel hittades med det angivna numret";
            errorLabel.IsVisible = true;
            return;
        }

        errorLabel.IsVisible = false; //gömmer alla fel om inmatningen är korrekt.
        await Navigation.PushAsync(new Views.NumberPage(product));
    }
}