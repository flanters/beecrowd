namespace _1143
{
    using System;

    class Program
    {
        static void Main()
        {
            // Lê a quantidade de linhas desejada
            Console.WriteLine("Digite a quantidade de linhas desejada:");
            int n = int.Parse(Console.ReadLine());

            // Laço que vai de 1 até N
            for (int i = 1; i <= n; i++)
            {
                // Calcula o quadrado e o cubo
                int quadrado = i * i;
                int cubo = i * i * i;

                // Imprime os três valores separados por espaço
                Console.WriteLine($"{i} {quadrado} {cubo}");
            }
        }
    }

}
