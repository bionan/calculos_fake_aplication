using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Aplicação Cálculos");

            Console.WriteLine("Soma: " + new Aritmetica().Somar(10, 20));
            Console.WriteLine("Subtração: " + new Aritmetica().Subtrair(10, 20));

            // Já tipo estático, não precisa instanciar
            Console.WriteLine("Celsius para Fahrenheit: " + new Aritmetica().ConverterTemperatura(0, Aritmetica.ConversaoTemperatura.CelsiusParaFahrenheit));
            Console.WriteLine("Fahrenheit para Celsius: " + new Aritmetica().ConverterTemperatura(32, Aritmetica.ConversaoTemperatura.FahrenheitParaCelsius));


            Console.ReadKey();
        }
    }
}
