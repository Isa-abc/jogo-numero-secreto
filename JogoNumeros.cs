using System;

// int numeroSecreto = 67; (Se quiser deixar o número secreto fixo)
// Usar:
// if e else
// switch e case
// do while

Random numAletorio = new Random();
int numeroSecreto = numAletorio.Next(1, 101);

do
{
    Console.WriteLine("Você consegue acertar o número secreto?");
    Console.WriteLine("Chute algum número entre 1 a 100: ");

    int chute = int.Parse(Console.ReadLine());

    if (chute == numeroSecreto)
    {
        Console.WriteLine("Parabéns! Acertou o número! :D");
    }
    else if (chute < numeroSecreto)
    {
        Console.WriteLine("Poxa, o número é maior!");
    }
    else
    {
        Console.WriteLine("Poxa, o número é menor!");
    }
}
while (true);

