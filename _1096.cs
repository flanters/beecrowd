namespace _1096
{
    using System;

    class Program
    {
        static void Main()
        {
            // I começa em 1, vai até 9 e pula de 2 em 2
            for (int i = 1; i <= 9; i += 2)
            {
                // Para cada I, o J faz o ciclo 7, 6, 5
                for (int j = 7; j >= 5; j--)
                {
                    Console.WriteLine($"I={i} J={j}");
                }
            }
        }
    }

}
