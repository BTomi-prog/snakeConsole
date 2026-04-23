using System.Threading.Tasks;

namespace snakeConsole
{
    internal class Program
    {
        static ServerConnection connection = new ServerConnection("http://127.1.1.1:3000");
        static List<Snake> allSnake = new();
        static async Task Main(string[] args)
        {
            allSnake = await connection.GetSnakes();
            await CreateSnake();
            Console.WriteLine("1. feladat");
            Console.WriteLine($"Ennyi kígyód van: {allSnake.ToList().Count}");
            Console.WriteLine("3. feladat");
            allSnake.Where(x => x.id % 2 == 0).ToList().ForEach(x => Console.WriteLine(x));
            Console.WriteLine("4. feladat");
            allSnake.Where(x => x.funFact is not null).ToList().ForEach(x => Console.WriteLine("Ahol van fun fact: " + x));
            Console.WriteLine("5. feladat");
            Console.WriteLine($"Összes kigyó átlag hossza: {allSnake.Average(x => x.avgLength)}");
            Console.WriteLine("6. feladat");
            Console.WriteLine($"Legkisebb kígyó: {allSnake.MinBy(x => x.avgLength)}");
            Console.WriteLine("7. feladat");
            Console.WriteLine($"Legkisebb kígyó: {allSnake.MaxBy(x => x.avgLength)}");
            Console.WriteLine("8. feladat");
            double atlag = allSnake.Average(x => x.avgLength);
            allSnake.Where(x => x.id % 2 != 0 && x.avgLength > atlag).ToList().ForEach(x => Console.WriteLine("amelyek páratlan id-val rendelkeznek és átlagos testhossz felett van a hosszuk" + x));
            Console.WriteLine("9. feladat");
            Console.WriteLine($"páros id-val rendelkező kígyók átlagát: {allSnake.Where(x => x.id % 2 == 0).ToList().Average(x => x.avgLength)}");
            Console.WriteLine("10. feladat");
            allSnake.Where(x => x.avgLength > atlag).ToList().ForEach(x => Console.WriteLine("méterben" + x.avgLength / 100));
            Console.WriteLine("11. feladat");
            int atlagFelett = allSnake.Where(x => x.avgLength > atlag).ToList().Count();
            Console.WriteLine($"Ennyi van átlag felett: {atlagFelett}");
            Console.WriteLine("12. feladat");
            int atlagAlatt = allSnake.Where(x => x.avgLength < atlag).ToList().Count();
            Console.WriteLine($"Ennyi van átlag alatt: {atlagAlatt}");

            Console.WriteLine("13. feladat");
            Console.WriteLine($"Arány: {atlagFelett}:{atlagAlatt}");
            Console.WriteLine("14. feladat");
            allSnake.Where(x => x.id % 2 == 0 && x.name.Length <= 10).ToList().ForEach(x => Console.WriteLine($"páros ID-val rendelkező kígyók közül azokat, amelyeknek maximum 10 karakterből áll a neve: " + x));
            Console.WriteLine("15. feladat");
            Console.WriteLine($"Számold meg a páratlan ID-val rendelkező kígyók össz hosszát: {allSnake.Where(x => x.id % 2 != 0).ToList().Sum(x => x.avgLength)}");
        }


        

        private static async Task CreateSnake()
        {
            Console.WriteLine("Add meg a kígyó nevét");
            string name = Console.ReadLine().Trim();
            Console.WriteLine("Add meg a kígyó faj átlagos hosszát");
            string avgInput = Console.ReadLine().Trim();
            double avgLength = 0;
            if (!double.TryParse(avgInput, out avgLength))
            {
                Console.WriteLine("A kígyó hossza csak valós szám lehet");
                return;
            }
            Console.WriteLine("Adj meg egy fun factet a kígyóról (nem kötelező)");
            string funFact = Console.ReadLine().Trim();
            bool succes = await connection.CreateSnakes(name, avgLength, funFact);
            if (succes)
            {
                Console.WriteLine("kígyó sikeresen létrehozva");
            }
            else
            {
                Console.WriteLine("nem sikerült");
            }
        }
    }
}
