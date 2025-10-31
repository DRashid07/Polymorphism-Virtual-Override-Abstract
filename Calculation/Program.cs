namespace Calculation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var calc = new Calculation.Models.Calculation();
            Console.Write("a: "); string a = Console.ReadLine();
            Console.Write("b: "); string b = Console.ReadLine();
            Console.Write("op: "); string op = Console.ReadLine();
            calc.Calculator(a, b, op);

        }
    }
}
