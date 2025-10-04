using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ClientKoDan.KnowledgeBase.MyProducts
{
    public class MyProducts
    {
        private static Random rand = new Random();
        public static List<string> name = new List<string> {
            "Laptop", "Smartphone", "Headphones", "Keyboard", "Mouse", "Monitor",
            "Printer", "Webcam", "Speaker", "External HDD", "USB Flash Drive", "Router",
            "Tablet", "Smartwatch", "Camera"
        };

        public static List<string> description = new List<string> {
            "High performance laptop", "Latest model smartphone", "Noise-cancelling headphones",
            "Mechanical keyboard", "Wireless mouse", "4K monitor", "Color printer",
            "HD webcam", "Bluetooth speaker", "1TB external HDD", "64GB USB flash drive",
            "Wi-Fi router", "Android tablet", "Fitness smartwatch", "Digital camera"
        };

        public static List<decimal> price = new List<decimal> {
            999m, 699m, 199m, 129m, 59m, 299m, 149m, 89m, 79m, 119m, 29m, 99m, 249m, 199m, 499m
        };

        public static List<int> quantity = new List<int> {
            50, 100, 75, 120, 200, 80, 60, 150, 90, 70, 300, 65, 40, 55, 30
        };

        public static List<DateTime> createdAt = new List<DateTime> {
            new DateTime(2022, 1, 15), new DateTime(2022, 2, 20), new DateTime(2022, 3, 10),
            new DateTime(2022, 4, 5), new DateTime(2022, 5, 12), new DateTime(2022, 6, 18),
            new DateTime(2022, 7, 22), new DateTime(2022, 8, 30), new DateTime(2022, 9, 14),
            new DateTime(2022, 10, 1), new DateTime(2022, 11, 11), new DateTime(2022, 12, 25),
            new DateTime(2023, 1, 8), new DateTime(2023, 2, 19), new DateTime(2023, 3, 27)
        };

        public string getRandomEssence()
        {
            var product = new
            {
                Name = name[rand.Next(name.Count)],
                Description = description[rand.Next(description.Count)],
                Price = price[rand.Next(price.Count)],
                Quantity = quantity[rand.Next(quantity.Count)],
                CreatedAt = createdAt[rand.Next(createdAt.Count)]
            };

            return JsonSerializer.Serialize(product);
        }
    }
}
