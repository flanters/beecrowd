namespace _1075
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //perguntando valor de n para o usuário
            Console.WriteLine("Digite um número inteiro:");
            int n = int.Parse(Console.ReadLine());
            //criando um laço de repetição para imprimir os números de 1 a 10000
            for (int i = 1; i <= 10000; i++)
            {
                //verificando se o resto da divisão de i por n é igual a 2
                if (i % n == 2)
                {
                    Console.WriteLine(i);
                }
            }
        }
    }
}
