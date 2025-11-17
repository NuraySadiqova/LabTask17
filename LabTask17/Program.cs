namespace LabTask17
{
    public  class Program
    {
        public static async Task Main(string[] args)
        {
            var service = new DashboardService();

            var dashboard = await service.LoadDashboardAsync();

            Console.WriteLine(dashboard.Weather);
            Console.WriteLine(dashboard.Currency);
            Console.WriteLine(dashboard.News);
        }
    }
}
