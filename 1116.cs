namespace _1116
{
    using System;
    using System.Globalization;

    class Program
    {
        static void Main()
        {
            // Lê a quantidade de casos de teste
            Console.WriteLine("Digite a quantidade de casos de teste:");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                // Lê X e Y na mesma linha
                Console.WriteLine("Digite os valores de X e Y separados por espaço:");
                string[] entrada = Console.ReadLine().Split(' ');
                double x = double.Parse(entrada[0], CultureInfo.InvariantCulture);
                double y = double.Parse(entrada[1], CultureInfo.InvariantCulture);

                // Verifica se a divisão é possível
                if (y == 0)
                {
                    Console.WriteLine("divisao impossivel");
                }
                else
                {
                    double resultado = x / y;
                    // Exibe com uma casa decimal
                    Console.WriteLine(resultado.ToString("F1", CultureInfo.InvariantCulture));
                }
            }
        }
    }

}
