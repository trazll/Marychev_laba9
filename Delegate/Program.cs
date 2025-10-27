namespace Delegate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MessageHandler handler = ShowMessage;
            handler("Привет, мир!");
            NumberHandler number = Double;
            number += Square;
            number(10);
        }
        static void ShowMessage(string message)
        {
            Console.WriteLine($"Сообщение: {message}");
        }

            static void Double(int num)
            {
                Console.WriteLine($"Удвоено: {num * 2}");
            }
            static void Square(int num)
            {
                Console.WriteLine($"Квадрат: {num * num}");
            }

        public delegate void NumberHandler(int number);
        public delegate void MessageHandler(string text);
    }
}
