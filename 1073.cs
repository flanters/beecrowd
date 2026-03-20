namespace _1073
{
 
class Program
        {
            static void Main()
            {
            Console.WriteLine("Digite um número:");
            int n = int.Parse(Console.ReadLine());
           
                // Começa em 2, vai até N, pula de 2 em 2
                for (int i = 2; i <= n; i += 2)
                {
                    int quadrado = i * i;
                    Console.WriteLine($"{i}^2 = {quadrado}");
                }
            }
        }

    }

