namespace _1080
{
    using System;

    class Program
    {
        static void Main()
        {
            int maior = -1;
            int posicao = 0;

            for (int i = 1; i <= 100; i++)
            {
                Console.WriteLine("Digite 100 números inteiros:");
                int n = int.Parse(Console.ReadLine());

                // Se o número atual for maior que o guardado, atualiza
                if (n > maior)
                {
                    maior = n;
                    posicao = i;
                }
            }
            Console.WriteLine("O maior número é:");
            Console.WriteLine(maior);
            Console.WriteLine("A posição do maior número é:");
            Console.WriteLine(posicao);
        }
    }

}
