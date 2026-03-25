using ReturnManager.Data;
using ReturnManager.Services;

namespace ReturnManager.Views;

public partial class ShowQrPage : ContentPage
{
	private readonly QrService _qrService = new QrService();
	public ShowQrPage()
	{
		InitializeComponent();
		LoadQrCodeAsync("TestText");
	}

	private async void LoadQrCodeAsync(string text)
	{
		var qrImageSource = await _qrService.GenerateAsync(text);

		if(qrImageSource != null)
		{
			qrImage.Source = qrImageSource;
		}
		else
		{
			await DisplayAlert("Fel", "Kunde inte hämta QR-koden", "Ok");
		}

    }

    private async void OnClickedGoToMainPageAsync(object sender, EventArgs e)
    {
		await Navigation.PopAsync();
    }
}