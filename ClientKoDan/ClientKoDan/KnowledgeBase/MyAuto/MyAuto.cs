using System.Net.NetworkInformation;
using System.Text.Json;

namespace ClientKoDan.KnowledgeBase.MyAuto
{
    public class MyAuto
    {
        private static Random rand = new Random();
        public static List<string> stamp = new List<string> {
            "Toyota", "BMW", "Mercedes", "Audi", "Lada", "Honda", "Kia", "Hyundai",
            "Ford", "Volkswagen", "Nissan", "Chevrolet", "Mazda", "Subaru", "Jeep"
        };

        public static List<string> model = new List<string> {
            "Corolla", "X5", "C-Class", "A6", "Vesta", "Civic", "Rio", "Elantra",
            "Focus", "Passat", "Altima", "Malibu", "CX-5", "Impreza", "Wrangler"
        };

        public static List<int> yearofman = new List<int> {
            2005,2006,2007,2008,2009,2010,2011,2012,2013,2014,
            2015,2016,2017,2018,2019,2020,2021,2022
        };

        public static List<string> cityofman = new List<string> {
            "Kyiv", "Lviv", "Odessa", "Dnipro", "Kharkiv",
            "Zaporizhzhia", "Vinnytsia", "Chernihiv", "Kherson", "Poltava",
            "Chernivtsi", "Ivano-Frankivsk", "Uzhhorod", "Sumy", "Mykolaiv"
        };

        public static List<string> engine = new List<string> {
            "1.0 L", "1.2 L", "1.4 L", "1.6 L", "1.8 L", "2.0 L", "2.2 L", "2.5 L",
            "3.0 L", "3.5 L", "4.0 L"
        };

       public string getRandomEssence()
        {
            var car = new
            {
                Stamp = stamp[rand.Next(stamp.Count)],
                Model = model[rand.Next(model.Count)],
                Yearofman = yearofman[rand.Next(yearofman.Count)],
                Cityofman = cityofman[rand.Next(cityofman.Count)],
                Engine = engine[rand.Next(engine.Count)]
            };


            
            return JsonSerializer.Serialize(car);
        }

    }
}
