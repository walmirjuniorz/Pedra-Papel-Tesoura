using System.Security.Cryptography;
using PedraPapelTesoura.ConsoleaApp.Entidades;
using PedraPapelTesoura.ConsoleApp.Entidades;

namespace PedraPapelTesoura.ConsoleaApp;

class Program
{
    static void Main() // Main é como se fosse um tecnico o time
    {
        while (true)
        {
            int escolhaJogador = Jogador.ObterEscolhaJogador();

            int escolhaComputador = Computador.ObterEscolhaComputador();

            Jogo.CompararEscolhas(escolhaJogador, escolhaComputador);

            Console.WriteLine("Deseja Continuar? (s/N)");
            string opcaoContinuar = Console.ReadLine()?.ToUpper();

            if (opcaoContinuar != "S")
                break;
        }
    }
}