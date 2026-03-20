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
            Console.WriteLine($"Digite as três notas do caso de teste {i + 1} (separadas por espaço):");
            // Lê a linha inteira, divide pelos espaços e armazena num array
            string[] valores = Console.ReadLine().Split(' ');

            // Converte cada parte para double usando InvariantCulture (para aceitar ponto '.')
            double a = double.Parse(valores[0], CultureInfo.InvariantCulture);
            double b = double.Parse(valores[1], CultureInfo.InvariantCulture);
            double c = double.Parse(valores[2], CultureInfo.InvariantCulture);

            // Calcula a média ponderada (soma dos pesos: 2 + 3 + 5 = 10)
            double media = (a * 2 + b * 3 + c * 5) / 10.0;

            // Exibe o resultado com 1 casa decimal
            Console.Write("Média: ");
            Console.WriteLine(media.ToString("F1", CultureInfo.InvariantCulture));
        }
    }
}
