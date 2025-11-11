using System;

namespace HistoricalWeatherSoap.Services
{
    public class WeatherHistoryService : IWeatherHistoryService
    {
        public HistoricalWeather GetByCityAndDate(string city, DateTime date)
        {
            // demo data 
            return new HistoricalWeather
            {
                City = city,
                Date = date.Date,
                TemperatureC = 22.3m,
                Humidity = 60,
                WindKph = 12.5m,
                Conditions = "Partly Cloudy"
            };
        }
    }
}
