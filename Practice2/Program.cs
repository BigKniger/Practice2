using System.Drawing;

namespace Practice2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FigureStorage storage = new FigureStorage(10);

            while (true)
            {
                Console.WriteLine("\n=== GeoCalc Pro ===");
                Console.WriteLine("1. Add figure");
                Console.WriteLine("2. Show all figures");
                Console.WriteLine("3. Compare figures");
                Console.WriteLine("4. Material cost");
                Console.WriteLine("5. Total area");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddFigure(storage);
                        break;

                    case "2":
                        storage.PrintAll();
                        break;

                    case "3":
                        Compare(storage);
                        break;

                    case "4":
                        Cost(storage);
                        break;

                    case "5":
                        Console.WriteLine($"Total area: {storage.GetTotalArea():F2}");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid input.");
                        break;
                }
            }
        }

        static void AddFigure(FigureStorage storage)
        {
            Console.WriteLine("1-Circle 2-Rectangle 3-Triangle");
            string t = Console.ReadLine();

            Console.Write("Color: ");
            string color = Console.ReadLine();

            if (t == "1")
            {
                Console.Write("Radius: ");
                double r = double.Parse(Console.ReadLine());
                storage.AddFigure(new Circle(color, r));
            }
            else if (t == "2")
            {
                Console.Write("W: ");
                double w = double.Parse(Console.ReadLine());
                Console.Write("H: ");
                double h = double.Parse(Console.ReadLine());
                storage.AddFigure(new Rectangle(color, w, h));
            }
            else if (t == "3")
            {
                Console.Write("A: ");
                double a = double.Parse(Console.ReadLine());
                Console.Write("B: ");
                double b = double.Parse(Console.ReadLine());
                Console.Write("C: ");
                double c = double.Parse(Console.ReadLine());
                storage.AddFigure(new Triangle(color, a, b, c));
            }
        }

        static void Compare(FigureStorage storage)
        {
            storage.PrintAll();

            Console.Write("Index 1: ");
            int i1 = int.Parse(Console.ReadLine());

            Console.Write("Index 2: ");
            int i2 = int.Parse(Console.ReadLine());

            var f1 = storage.GetByIndex(i1);
            var f2 = storage.GetByIndex(i2);

            if (f1 > f2)
                Console.WriteLine("First is bigger");
            else if (f1 < f2)
                Console.WriteLine("Second is bigger");
            else
                Console.WriteLine("Equal");
        }

        static void Cost(FigureStorage storage)
        {
            Console.Write("Price per m2: ");
            double price = double.Parse(Console.ReadLine());

            var all = storage.GetAll();

            foreach (var f in all)
            {
                if (f is ICostable c)
                {
                    Console.WriteLine($"{f.Name}: {c.CalculateMaterialCost(price):F2}");
                }
            }
        }
    }
}
