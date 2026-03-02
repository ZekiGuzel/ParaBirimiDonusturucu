using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

class Program
{
    static string apiKey = "3ca631fee6dd4c8b7732017f6e778b35";
    static HttpClient client = new HttpClient();

    static async Task Main(string[] args)
    {
        Console.WriteLine("=== PARA BIRIMI DONUSTURUCU ===");

        bool devam = true;
        while (devam)
        {
            Console.WriteLine("\n1. Para Birimi Donustur");
            Console.WriteLine("2. Guncel Kurlari Goster");
            Console.WriteLine("0. Cikis");
            Console.Write("Seciminiz: ");

            string secim = Console.ReadLine();

            switch (secim)
            {
                case "1":
                    await DonusturAsync();
                    break;
                case "2":
                    await KurlariGosterAsync();
                    break;
                case "0":
                    devam = false;
                    Console.WriteLine("Gule gule!");
                    break;
                default:
                    Console.WriteLine("Gecersiz secim!");
                    break;
            }
        }
    }

    static async Task DonusturAsync()
    {
        Console.Write("Kaynak (USD, EUR, TRY): ");
        string kaynak = Console.ReadLine().ToUpper();

        Console.Write("Hedef (USD, EUR, TRY): ");
        string hedef = Console.ReadLine().ToUpper();

        Console.Write("Miktar: ");
        double miktar = Convert.ToDouble(Console.ReadLine());

        try
        {
            string url = "http://api.exchangeratesapi.io/v1/latest?access_key=" + apiKey + "&base=EUR&symbols=" + kaynak + "," + hedef;
            string response = await client.GetStringAsync(url);
            JObject json = JObject.Parse(response);

            double kaynakKur = json["rates"][kaynak].ToObject<double>();
            double hedefKur = json["rates"][hedef].ToObject<double>();
            double sonuc = (miktar / kaynakKur) * hedefKur;

            Console.WriteLine(miktar + " " + kaynak + " = " + sonuc.ToString("F2") + " " + hedef);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Hata: " + ex.Message);
        }
    }

    static async Task KurlariGosterAsync()
    {
        Console.WriteLine("=== GUNCEL KURLAR ===");

        try
        {
            string url = "http://api.exchangeratesapi.io/v1/latest?access_key=" + apiKey + "&symbols=USD,TRY,GBP,JPY,AUD,CAD";
            string response = await client.GetStringAsync(url);
            JObject json = JObject.Parse(response);

            foreach (var rate in json["rates"])
            {
                Console.WriteLine(rate.Path.Replace("rates.", "") + " : " + rate.First);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Hata: " + ex.Message);
        }
    }
}