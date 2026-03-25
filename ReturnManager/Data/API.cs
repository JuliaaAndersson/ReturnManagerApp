using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;

namespace ReturnManager.Data
{
    internal class API
    {
        public async Task<ImageSource> GenerateQRCode(string text)
        {
            try
            {
                string apiUrl = $"https://api.qrserver.com/v1/create-qr-code/?data={Uri.EscapeDataString(text)}&size=300x300";

                using HttpClient client = new HttpClient();
                var imageBytes = await client.GetByteArrayAsync(apiUrl);

                //Skapar ett ImageSource från byte-arrayen så att bilden kan visas
                return ImageSource.FromStream(() => new MemoryStream(imageBytes));
            }
            catch(HttpRequestException http)
            {
                Console.WriteLine(http);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return null;
        }
    }
}

