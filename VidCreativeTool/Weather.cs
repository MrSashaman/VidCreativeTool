using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

public class Weather
{
    public static async Task<string> WeatherInfo()
    {
        string apiKey = "bd36b644cd97e47fba6657f295cf8a6f";
        string city = "Москва"; 
        string url = $"https://api.openweathermap.org/data/2.5/weather?q=Москва&appid={apiKey}&units=metric&lang=ru";

        using (HttpClient client = new HttpClient())
        {
            try
            {
                string response = await client.GetStringAsync(url);
                JObject weatherData = JObject.Parse(response);
                string description = weatherData["weather"][0]["description"].ToString();
                double temp = (double)weatherData["main"]["temp"];

                return $"Погода в городе {city}:\nТемпература: {temp}°C\nОписание: {description}";
            }
            catch (Exception ex)
            {
                return $"Ошибка: {ex.Message}";
            }
        }
    }
}
