using ClientKoDan.KnowledgeBase.MyAuto;
using ClientKoDan.KnowledgeBase.MyProducts;
using ClientKoDan.KnowledgeBase.MyUser;
using System.Text;

//  MARK: Lang - UA
//  Якщо ресурси машини дозволяють,
//  можна спробувати запустити, наприклад,
//  20 контейнерів і подивитися, як змінюються
//  дані в базі даних. Результат вас приємно здивує :)
//

//  MARK: Lang: EN
//  If the machine's resources allow it,
//  you can try running, for example,
//  20 containers and see how the
//  data in the database changes.
//  You will be pleasantly surprised by the result :)
//
class Program
{
    static async Task Main()
    {
        using var handler = new HttpClientHandler();
        handler.ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

        using var client = new HttpClient(handler);

        string url = "https://192.168.31.100:7062/upload/model";

        var auto = new MyAuto();
        var products = new MyProducts();
        var user = new MyUser();

        Random rand = new Random();

        Func<string>[] generators = new Func<string>[]
        {
            auto.getRandomEssence,
            products.getRandomEssence,
            user.getRandomEssence
        };

        while (true)
        {
            string json = generators[rand.Next(generators.Length)]();

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            try
            {
                var response = await client.PostAsync(url, content);
                Console.WriteLine($"Відповідь: {response.StatusCode}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}\n");
            }

            int delaySeconds = rand.Next(1, 15);
            Console.WriteLine($"Наступний запит через: {delaySeconds} секунд\n");
            await Task.Delay(delaySeconds * 1000);
        }
    }
}
