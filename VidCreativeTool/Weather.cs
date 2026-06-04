using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

public class Weather
{
    public static async Task<string> WeatherInfo(string city)
    {
        string apiKey = "bd36b644cd97e47fba6657f295cf8a6f";
        string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric&lang=ru";

        using (HttpClient client = new HttpClient())
        {
            try
            {
                string response = await client.GetStringAsync(url);
                JObject weatherData = JObject.Parse(response);
                string description = weatherData["weather"][0]["description"].ToString();
                double temp = (double)weatherData["main"]["temp"];

                return $"Weather in {city}:\nTemperature: {temp}°C\nDescription: {description}";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
                
            }
        }
    }
}
