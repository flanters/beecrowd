using System;

class Program
{
    static void Main()
    {
        //1067 - Números Ímpares
        // Lê a entrada do usuário
        Console.WriteLine("Digite um número inteiro:");
        int x = int.Parse(Console.ReadLine());

        // Percorre de 1 até X
        for (int i = 1; i <= x; i++)
        {
            // Verifica se o número é ímpar
            if (i % 2 != 0)
            {
                Console.WriteLine(i);
            }
        }
    }
}
