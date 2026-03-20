namespace _1142
{
    using System;

    class Program
    {
        static void Main()
        {
            // Lê a quantidade de linhas (ex: 7)
            Console.WriteLine("Digite a quantidade de linhas:");
            int n = int.Parse(Console.ReadLine());
            int inicio = 1;

            for (int i = 0; i < n; i++)
            {
                // Imprime o número atual, o próximo, o próximo do próximo e "PUM"
                Console.WriteLine($"{inicio} {inicio + 1} {inicio + 2} PUM");

                // Pula para o início da próxima linha (soma 4)
                inicio += 4;
            }
        }
    }

}
