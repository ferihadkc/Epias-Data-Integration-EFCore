using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Seffaflik
{
    public class SeffaflikClient
    {
        public string GetTGTCode(string userName, string passWord)
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Post, "https://giris.epias.com.tr/cas/v1/tickets/");
            var collection = new List<KeyValuePair<string, string>>();
            collection.Add(new("username", userName));
            collection.Add(new("password", passWord));
            var content = new FormUrlEncodedContent(collection);
            request.Content = content;
            var response = client.SendAsync(request).GetAwaiter().GetResult();
            if (response.Headers.Location == null)
            {
                throw new Exception($"TGT kodu alınamadı! Kullanıcı bilgileri yanlış olabilir veya sunucu yanıt vermiyor. HTTP Status: {response.StatusCode}");
            }

            string Location = response.Headers.Location.ToString();
            string tgtCode;
            Match match = Regex.Match(Location, @"TGT-[a-zA-Z0-9-]+");
            if (match.Success)
            {
                Console.WriteLine(match.Value);
                tgtCode = match.Value;
                return tgtCode;
            }
            else
            {
                throw new Exception("tgt üretim hatası!");
            }
        }
    }
}
