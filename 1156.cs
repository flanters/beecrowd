namespace _1156
{
    using System;
    using System.Globalization;

    class Program
    {
        static void Main()
        {
            double s = 1.0;
            double denominador = 2.0;

            // O numerador começa em 3 e pula de 2 em 2
            for (int numerador = 3; numerador <= 39; numerador += 2)
            {
                // Soma a fração atual
                s += (double)numerador / denominador;

                // Dobra o denominador para a próxima volta
                denominador *= 2;
            }

            // Exibe com 2 casas decimais
            Console.WriteLine("O resultado é:");
            Console.WriteLine(s.ToString("F2", CultureInfo.InvariantCulture));
        }
    }

}
