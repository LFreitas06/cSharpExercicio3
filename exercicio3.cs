using System;

class exercicio3
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite um número inteiro:");
        int numero = int.Parse(Console.ReadLine());

        if (numero < 0)
        {
            Console.WriteLine($"O número {numero} é negativo.");
        }
        else
        {
            Console.WriteLine($"O número {numero} é positivo.");
        }
    }
 }