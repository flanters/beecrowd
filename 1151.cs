namespace _1151
{
    using System;
    class Program
    {
        static void Main()
        {
            // Lê a quantidade de números da sequência (0 < N < 46)
            Console.WriteLine("Digite a quantidade de números da sequência de Fibonacci (0 < N < 46):");
            int n = int.Parse(Console.ReadLine());

            int a = 0;
            int b = 1;

            for (int i = 0; i < n; i++)
            {
                // Se for o último número, imprime sem espaço depois
                if (i == n - 1)
                {
                    Console.Write(a);
                }
                else
                {
                    Console.Write(a + " ");
                }

                // Lógica para calcular o próximo número
                int proximo = a + b;
                a = b;
                b = proximo;
            }

            // Quebra de linha final obrigatória
            Console.WriteLine();
        }
    }

}
