using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabTask17
{
    public class DashboardService
    {
        public async Task<string> GetWeatherAsync()
        {
            await Task.Delay(1000);
            return "Weather: 20°C";
        }
        public async Task<string> GetCurrencyAsync()
        {
            await Task.Delay(1500);
            return "USD/AZN: 1.70";
        }
        public async Task<string> GetNewsAsync()
        {
            await Task.Delay(2000);
            return "Breaking News!";
        }
        internal async Task<DashboardInfo> LoadDashboardAsync()
        {
            var service = new DashboardService();

            var weatherTask = GetWeatherAsync();
            var currencyTask = GetCurrencyAsync();
            var newsTask = GetNewsAsync();

            await Task.WhenAll(weatherTask, currencyTask, newsTask);

            DashboardInfo dashboard = new DashboardInfo
            {
                Weather =weatherTask.Result,
                Currency =currencyTask.Result,
                News =newsTask.Result,
            };

            if (dashboard.News.Length>15)
            {
                Console.WriteLine("Long news");
            }
            return dashboard;




        }
    }
}