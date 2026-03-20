namespace _1097
{
    using System;

    class Program
    {
        static void Main()
        {
            // I começa em 1, vai até 9 e pula de 2 em 2
            for (int i = 1; i <= 9; i += 2)
            {
                // J começa em i + 6 e imprime 3 valores em ordem decrescente
                for (int j = i + 6; j >= i + 4; j--)
                {
                    Console.WriteLine($"I={i} J={j}");
                }
            }
        }
    }

}
