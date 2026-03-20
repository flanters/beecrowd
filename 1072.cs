using System;

class Program
{
    static void Main()
    {
        // Lê a quantidade N
        int n = int.Parse(Console.ReadLine());

        int dentro = 0;
        int fora = 0;

        for (int i = 0; i < n; i++)
        {
            // Lê cada valor X
            int x = int.Parse(Console.ReadLine());

            if (x >= 10 && x <= 20)
            {
                dentro++;
            }
            else
            {
                fora++;
            }
        }

        // Exibe os resultados
        Console.WriteLine($"{dentro} in");
        Console.WriteLine($"{fora} out");
    }
}
