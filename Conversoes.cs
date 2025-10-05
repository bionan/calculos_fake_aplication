using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculos
{
    internal static class Conversoes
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
        /// tipo de conversão de distância
        /// </summary>
        public enum ConversaoDistancia
        {
            Nulo = 0,
            QuilometrosParaMilhas,
            MilhasParaQuilometros
        }

        /// <summary>
        /// Classe que implementa operações de conversão.
        /// </summary>
        /// <param name="args"></param>
        /// 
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

        /// <summary>
        /// Converte distância entre quilómetros e milhas.
        /// </summary>
        /// <param name="distancia"></param>
        /// <param name="tipoConversao"></param>
        /// <returns>Retorna o resultado da conversão</returns>
        /// <exception cref="ArgumentException"></exception>
        public static double ConverterDistancia(double distancia, ConversaoDistancia tipoConversao)
        {
            switch (tipoConversao)
            {
                case ConversaoDistancia.QuilometrosParaMilhas:
                    return distancia * 0.621371;
                case ConversaoDistancia.MilhasParaQuilometros:
                    return distancia / 0.621371;
                default:
                    throw new ArgumentException("Tipo de conversão inválido.");
            }
        }

    }
    


}   