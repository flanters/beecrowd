namespace _1157
{
    using System;

    class Program
    {
        static void Main()
        {
            // Lê o número N
            Console.WriteLine("Digite um número inteiro:");
            int n = int.Parse(Console.ReadLine());

            // Percorre de 1 até o próprio N
            for (int i = 1; i <= n; i++)
            {
                // Se o resto da divisão de N por i for 0, i é um divisor
                if (n % i == 0)
                {
                    Console.WriteLine($"Divisor encontrado: {i}");
                    Console.WriteLine(i);
                }
            }
        }
    }

}
