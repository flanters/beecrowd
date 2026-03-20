namespace _1153
{
    using System;

    class Program
    {
        static void Main()
        {
            // Lê o número N
            Console.WriteLine("Digite um número inteiro para calcular seu fatorial:");
            int n = int.Parse(Console.ReadLine());
            int fatorial = 1;

            // Multiplica de N descendo até 1
            for (int i = n; i >= 1; i--)
            {
                fatorial *= i;
            }

            // Exibe o resultado final
            Console.WriteLine(fatorial);
        }
    }

}
