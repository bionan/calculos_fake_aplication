using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculos
{
    /// <summary>
    /// Classe que implementa operações aritméticas básicas.
    /// </summary>
    public static class Aritmetica
    {
        /// <summary>
        /// Enumeração que define os tipos de conversão de temperatura.
        /// </summary>
        public enum ConversaoTemperatura
        {
            Nulo = 0,
            CelsiusParaFahrenheit,
            FahrenheitParaCelsius
        }
        /// <summary>
        /// Método que realiza a soma de dois números inteiros.
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>Retorna a soma de 2 números</returns>
        public static int Somar(int a, int b)
        {
            return a + b;
        }

        /// <summary>
        /// Método que realiza a subtração de dois números inteiros.
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>Retorna a subtração de 2 números</returns>
        public static int Subtrair(int a, int b)
        {
            return a - b;
        }

        public static double ConverterTemperatura(double temperatura, ConversaoTemperatura tipoConversao)
        {
            switch (tipoConversao)
            {
                case ConversaoTemperatura.CelsiusParaFahrenheit:
                    return (temperatura * 9 / 5) + 32;
                case ConversaoTemperatura.FahrenheitParaCelsius:
                    return (temperatura - 32) * 5 / 9;
                default:
                    throw new ArgumentException("Tipo de conversão inválido.");
            }
        }
    }
}