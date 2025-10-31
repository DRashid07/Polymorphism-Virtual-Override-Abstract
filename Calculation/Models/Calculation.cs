

using System;

namespace Calculation.Models
{
    internal class Calculation

    {

        public void Calculator(string a, string b, string operation)
        {
            double num1, num2;


            bool isNum1 = double.TryParse(a, out num1);
            bool isNum2 = double.TryParse(b, out num2);

            if (!isNum1 || !isNum2)
            {
                Console.WriteLine("Ədəd daxil edilməlidir!");
                return;
            }
            if (operation == "/" && num2 == 0)
            {
                Console.WriteLine("Sıfıra bölmə mümkün deyil!");
                return;
            }
            if(operation!="/" && operation!="-"&& operation!="*"&& operation!="+")
            {
                Console.WriteLine("Düzgün daxil edin");
                return;
            }
            if (operation == "+")
            {
                Console.WriteLine(num1 + num2);
            }
            else if (operation == "-")
            {
                Console.WriteLine(num1 - num2);
            }
            else if (operation == "*")
            {
                Console.WriteLine(num1 * num2);
            }
            else if (operation == "/")
            {
                Console.WriteLine(num1 / num2);
            }
            else
            {
                Console.WriteLine("Yanlış əməliyyat");
            }
        }
    }
}
