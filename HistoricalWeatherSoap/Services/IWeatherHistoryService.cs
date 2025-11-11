using System;
using System.ServiceModel;

namespace HistoricalWeatherSoap.Services
{
    [ServiceContract]
    public interface IWeatherHistoryService
    {
        [OperationContract]
        HistoricalWeather GetByCityAndDate(string city, DateTime date);
    }

    public class HistoricalWeather
    {
        public string City { get; set; } = "";
        public DateTime Date { get; set; }
        public decimal TemperatureC { get; set; }
        public int Humidity { get; set; }
        public decimal WindKph { get; set; }
        public string Conditions { get; set; } = "";
    }
}
