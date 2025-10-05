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
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>Retorna o produto dos números a e b</returns>
        public static int Multiply(int a, int b)
        {
            return a * b;
        }
    }
}