namespace _1094
{
    using System;
    using System.Globalization;

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Digite o número de casos de teste:");
            int n = int.Parse(Console.ReadLine());

            int totalCoelhos = 0;
            int totalRatos = 0;
            int totalSapos = 0;

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Digite a quantidade e o tipo de cobaia (C, R ou S):");
                string[] entrada = Console.ReadLine().Split(' ');
                int quantia = int.Parse(entrada[0]);
                char tipo = char.Parse(entrada[1]);

                if (tipo == 'C') totalCoelhos += quantia;
                else if (tipo == 'R') totalRatos += quantia;
                else if (tipo == 'S') totalSapos += quantia;
            }

            int totalGeral = totalCoelhos + totalRatos + totalSapos;

            // Cálculos de porcentagem (multiplicar por 100.0 garante que o resultado seja double)
            double pCoelhos = (totalCoelhos * 100.0) / totalGeral;
            double pRatos = (totalRatos * 100.0) / totalGeral;
            double pSapos = (totalSapos * 100.0) / totalGeral;

            // Saída formatada
            Console.WriteLine($"Total: {totalGeral} cobaias");
            Console.WriteLine($"Total de coelhos: {totalCoelhos}");
            Console.WriteLine($"Total de ratos: {totalRatos}");
            Console.WriteLine($"Total de sapos: {totalSapos}");
            Console.WriteLine($"Percentual de coelhos: {pCoelhos.ToString("F2", CultureInfo.InvariantCulture)} %");
            Console.WriteLine($"Percentual de ratos: {pRatos.ToString("F2", CultureInfo.InvariantCulture)} %");
            Console.WriteLine($"Percentual de sapos: {pSapos.ToString("F2", CultureInfo.InvariantCulture)} %");
        }
    }

}
