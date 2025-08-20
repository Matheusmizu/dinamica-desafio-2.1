using System;

class CofreSonoro
{
    static void Main()
    {
        string[] senha = { "RE", "MI", "FA", "SOL" };
        int tentativas = 0;
        bool aberto = false;

        while (tentativas < 3 && !aberto)
        {
            Console.WriteLine("Digite 4 notas:");
            string[] notas = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (notas.Length == 4 &&
                notas[0].ToUpper() == senha[0] &&
                notas[1].ToUpper() == senha[1] &&
                notas[2].ToUpper() == senha[2] &&
                notas[3].ToUpper() == senha[3])
            {
                Console.WriteLine("Cofre aberto com sucesso!");
                aberto = true;
            }
            else
            {
                Console.WriteLine("Sequência incorreta.");
                tentativas++;
            }
        }

        if (!aberto)
            Console.WriteLine("Você excedeu o número de tentativas.");
    }
}