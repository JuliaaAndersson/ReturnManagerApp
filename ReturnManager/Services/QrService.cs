using ReturnManager.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReturnManager.Services
{
    public class QrService
    {
        private readonly API _api = new API();

        //Genererar en QR kod från text och returnerar den som en ImageSource
        public async Task<ImageSource> GenerateAsync(string text)
        {
            return await _api.GenerateQRCode(text);
        }
    }
}
