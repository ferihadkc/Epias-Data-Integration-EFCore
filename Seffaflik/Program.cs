using Seffaflik;
using Seffaflik.Model;
using System.Net.Http;
using System.Runtime.ConstrainedExecution;
using static System.Runtime.InteropServices.JavaScript.JSType;

SeffaflikClient client_ = new SeffaflikClient();
string tgtCode  = client_.GetTGTCode("YOUR_EMAIL_ADDRESS", "YOUR_PASSWORD");
HttpClient httpClient = new HttpClient();
swaggerClient client = new swaggerClient(httpClient);

var period = new DateTimeOffset(2025, 7, 1, 0, 0, 0, TimeSpan.Zero);

DistributionRequestDto serviceReq = new DistributionRequestDto
{ Period = period };

var percentageReq = new SubscriberProfileGroupRequestDto
{
    Period = period,
    DistributionId = 1005
};
var percentageResponse = client.MultipleFactorProfileGroupAsync(percentageReq, tgtCode)
                               .GetAwaiter()
                               .GetResult();

Dictionary<int, string> SubscriberProfileGroupS = new Dictionary<int, string>();

SubscriberProfileGroupS.Add(1, "üç zamanli");
SubscriberProfileGroupS.Add(3, "tek zamanli");


List<AdapterDTO> adapterDTOs = new List<AdapterDTO>();  

foreach (var item in percentageResponse)
{
    foreach (var SayacOkumaTipi in SubscriberProfileGroupS) {
        var exportRequest = new MultipleFactorRequestDto
        {
            Period = period,
            DistributionId = 1005,
            Page = new Page()
            {
                Number = 1,
                Size = 10000,
                Total = 10000,
            },
            MeterReadingType = SayacOkumaTipi.Key,
            SubscriberProfileGroup = (long)item.Id,
        };
        var exportResult = client.MultipleFactorAsync(exportRequest, tgtCode)
                                       .GetAwaiter()
                                       .GetResult();

        foreach (var tmp in exportResult.Items.ToList())
        {
            adapterDTOs.Add(new AdapterDTO
            {
                DagitimId = 1005,
                Multiplier = tmp.Multiplier,
                Period = tmp.Period,
                ProfilAboneGrubu = item.Name,
                SayacOkumaTipi= SayacOkumaTipi.Value,
                Time = tmp.Time,

            });
        }
    }
}
using (var context = new SeffaflikDbContext())
{
    context.Seffaflik.AddRange(adapterDTOs); // adapterDTOs daha önce servislerden doldurduğum liste adı 
    context.SaveChanges();
}

foreach (var item in adapterDTOs)
{
    Console.WriteLine($"{item.DagitimId} - {item.ProfilAboneGrubu} - {item.SayacOkumaTipi}");
}
 
Console.WriteLine($"Toplam {adapterDTOs.Count} kayıt var.");
