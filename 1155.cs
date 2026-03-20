namespace _1155
{
    using System;
    using System.Globalization;

    class Program
    {
        static void Main()
        {
            double s = 0;

            // O laço percorre de 1 até 100
            for (int i = 1; i <= 100; i++)
            {
                // Soma 1 dividido pelo valor atual de i
                s += 1.0 / i;
            }

            // Exibe o resultado com 2 casas decimais
            Console.WriteLine("Aperte enter para exibir valor de S ");
            Console.WriteLine(s.ToString("F2", CultureInfo.InvariantCulture));
        }
    }

}
