//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//using Seffaflik;
//using Seffaflik.Model;
//using System.Net.Http;
//using System.Runtime.ConstrainedExecution;
//using static System.Runtime.InteropServices.JavaScript.JSType;
//SeffaflikClient client_ = new SeffaflikClient();
//string tgtCode = client_.GetTGTCode("ferihadkc40@gmail.com", "20112011SERAp.");
//HttpClient httpClient = new HttpClient();
//swaggerClient client = new swaggerClient(httpClient);

//var period = new DateTimeOffset(2025, 7, 1, 0, 0, 0, TimeSpan.Zero);


////MultipleFactorProfileGroupAsync
////SubscriberProfileGroupRequestDto
//DistributionRequestDto serviceReq = new DistributionRequestDto
//{ Period = period };

////var serviceResponse = client.MultipleFactorDistributionAsync(serviceReq, tgtCode)
////    .GetAwaiter().GetResult();

////var selectedDistribution = serviceResponse.FirstOrDefault(d => d.Id == 1005);
////if (selectedDistribution == null)
////{
////    Console.WriteLine("ADM dağıtımı bulunamadı!");
////    return;
////}



////    foreach (var distribution in serviceResponse)
////    {
////        var percentageReq = new SubscriberProfileGroupRequestDto
////        {
////            Period = period,
////            DistributionId = 1005
////        };
////        var percentageResponse = client.MultipleFactorProfileGroupAsync(percentageReq, tgtCode)
////                                       .GetAwaiter()
////                                       .GetResult();
////        foreach (var group in percentageResponse)
////        {
////            Console.WriteLine($"- {group.Id} : {group.Name}");
////        }
////}



//var percentageReq = new SubscriberProfileGroupRequestDto
//{
//    Period = period,
//    DistributionId = 1005
//};
//var percentageResponse = client.MultipleFactorProfileGroupAsync(percentageReq, tgtCode)
//                               .GetAwaiter()
//                               .GetResult();

//Dictionary<int, string> SubscriberProfileGroupS = new Dictionary<int, string>();

//SubscriberProfileGroupS.Add(1, "üç zamanli");
//SubscriberProfileGroupS.Add(3, "tek zamanli");


//List<AdapterDTO> adapterDTOs = new List<AdapterDTO>();

//foreach (var item in percentageResponse)
//{
//    foreach (var SayacOkumaTipi in SubscriberProfileGroupS)
//    {
//        Console.WriteLine(SayacOkumaTipi.Key);
//        var exportRequest = new MultipleFactorRequestDto
//        {
//            Period = period,
//            DistributionId = 1005,
//            Page = new Page()
//            {
//                Number = 1,
//                Size = 10000,
//                Total = 10000,
//            },
//            MeterReadingType = SayacOkumaTipi.Key,
//            SubscriberProfileGroup = (long)item.Id,
//        };
//        var exportResult = client.MultipleFactorAsync(exportRequest, tgtCode)
//                                       .GetAwaiter()
//                                       .GetResult();

//        foreach (var tmp in exportResult.Items.ToList())
//        {
//            adapterDTOs.Add(new AdapterDTO
//            {
//                DagitimId = 1005,
//                Multiplier = tmp.Multiplier,
//                Period = tmp.Period,
//                ProfilAboneGrubu = item.Name,
//                SayacOkumaTipi = SayacOkumaTipi.Value,
//                Time = tmp.Time,

//            });
//        }
//    }
//}

//Console.WriteLine("test");
////MultipleFactorAsync  
////MultipleFactorRequestDto
////foreach (var distribution in serviceResponse)
////{
////    var exportRequest = new MultipleFactorRequestDto
////    {
////        Period = period,
////        DistributionId =distribution.Id,
////        Page = new Page()
////        {
////            Number = 1,
////            Size = 10000,
////            Total = 10000,
////        }

////    };
////    var exportResult = client.MultipleFactorAsync(exportRequest, tgtCode)
////                                   .GetAwaiter()
////                                   .GetResult();
////}
////Console.WriteLine(serviceResponse);



////foreach (var distribution in serviceResponse)
////{
////    var meterTypes = client.MultipleFactorMeterReadingTypeAsync(tgtCode, CancellationToken.None)
////                                   .GetAwaiter()
////                                   .GetResult();
////    foreach (var meter in meterTypes)
////    {
////        Console.WriteLine($"Sayaç Tipi: {meter.Id} - {meter.Name}");
////    }

////}














////ilk dağıtımı al
////var firstDistribution = serviceResponse.First();
////SubscriberProfileGroupRequestDto percentageReq = new SubscriberProfileGroupRequestDto
////{ Period = period, DistributionId = firstDistribution.Id };
//// MultipleFactorProfileGroupAsync
//// var percentageResponse = client.MultipleFactorProfileGroupAsync(percentageReq, tgtCode).GetAwaiter().GetResult();

////foreach (var distribution in serviceResponse)
////{
////    var percentageReq = new SubscriberProfileGroupRequestDto
////    {
////        Period = period,
////        DistributionId = distribution.Id
////    };
////    var percentageResponse = client.MultipleFactorProfileGroupAsync(percentageReq, tgtCode)
////                                   .GetAwaiter()
////                                   .GetResult();
////    foreach (var group in percentageResponse)
////    {
////        Console.WriteLine($"- {group.Id} : {group.Name}");
////    }
////}
//////MultipleFactorMeterReadingTypeAsync sayaç okuma 

////foreach (var distribution in serviceResponse)
////{
////    var meterTypes = client.MultipleFactorMeterReadingTypeAsync(tgtCode, CancellationToken.None)
////                                   .GetAwaiter()
////                                   .GetResult();
////    //GET request olduğu için body yok
////    foreach (var meter in meterTypes)
////    {
////        Console.WriteLine($"Sayaç Tipi: {meter.Id} - {meter.Name}");
////    }

////}

//////MultipleFactorExportAsync  
//////MultipleFactorExportRequestDto
////foreach (var distribution in serviceResponse)
////{ 
////    var exportRequest = new MultipleFactorRequestDto
////    {
////        Period = period,
////        Page = new Page()
////        {
////            Number = 1,
////            Size = 10000, 
////            Total = 10000,
////        }

////    };
////    var exportResult = client.MultipleFactorAsync(exportRequest,tgtCode)
////                                   .GetAwaiter()
////                                   .GetResult();
////}
////Console.WriteLine(tgtCode);
