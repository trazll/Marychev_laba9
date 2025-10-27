namespace Null
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string? name = null;
            //string result = name ?? "Default";
            //Console.WriteLine(name!.Length);

            //int? number = null;
            //number = 10;
            //string? GetUserName(int id)
            //{
            //    return id == 1 ? "Alice" : null;
            //}

            //var user = GetUserName(2);
            //Console.WriteLine(user?.ToUpper());
            //string? input = Console.ReadLine();
            //if (input != null)
            //    Console.WriteLine($"Вы ввели: {input}");
            //else
            //    Console.WriteLine("Вы ничего не ввели!");
            //List<string> names = new() { "Anna", null, "Bob" };

            //foreach (var name in names)
            //{
            //    Console.WriteLine(name?.Length ?? 0);
            //}

            //int? number1 = 5;
            //Nullable<int> number2 = 5;
            //PrintNullable(5);
            //PrintNullable(null);
            //void PrintNullable(int? number)
            //{
            //    if (number.HasValue)
            //    {
            //        Console.WriteLine(number.Value);
            //        Console.WriteLine(number);
            //    }
            //    else
            //    {
            //        Console.WriteLine("параметр равен null");
            //    }
            //}

            int? number = null;
            Console.WriteLine(number.GetValueOrDefault());
            Console.WriteLine(number.GetValueOrDefault(10));
            number = 15;
            Console.WriteLine(number.GetValueOrDefault());
            Console.WriteLine(number.GetValueOrDefault(10));
        }
    }
}
