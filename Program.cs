using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
      
        public static int somar(int a, int b)
        {
            return a + b;
        }
        public static int subtrair(int a, int b)
        {
            return a - b;
        }
        public static int multiplicar(int a, int b)
        {
            return a * b;
        }
        public static int dividir(int a, int b)
        {
            return a / b;
        }

        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new tela1());
        }


    }
}
