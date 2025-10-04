using System.Text.Json;

namespace ClientKoDan.KnowledgeBase.MyUser
{
    public class MyUser
    {
        private static Random rand = new Random();
        public static List<string> name = new List<string> {
        "Ivan", "Oleg", "Sasha", "Andriy", "Dmytro", "Maxim", "Nikita", "Viktor", "Taras", "Mykhailo",
        "Roman", "Artem", "Bogdan", "Yaroslav", "Stepan"
    };

        public static List<string> surname = new List<string> {
        "Shevchenko", "Kovalenko", "Melnyk", "Bondarenko", "Tkachenko", "Boyko", "Krut", "Khmara",
        "Hryhorenko", "Polishchuk", "Marchenko", "Ostapenko", "Fedorenko", "Klymenko", "Soroka"
    };

        public static List<int> yearold = new List<int> {
        18, 20, 22, 25, 28, 30, 32, 35, 38, 40,
        42, 45, 48, 50, 55
    };

        public static List<string> city = new List<string> {
        "Kyiv", "Lviv", "Odessa", "Dnipro", "Kharkiv", "Zaporizhzhia", "Vinnytsia",
        "Chernihiv", "Kherson", "Poltava", "Chernivtsi", "Ivano-Frankivsk", "Uzhhorod",
        "Sumy", "Mykolaiv"
    };
        public string getRandomEssence()
        {
            var user = new
            {
                Name = name[rand.Next(name.Count)],
                Surname = surname[rand.Next(surname.Count)],
                Yearold = yearold[rand.Next(yearold.Count)],
                City = city[rand.Next(city.Count)]
            };

            return JsonSerializer.Serialize(user);
        }

    }
}
