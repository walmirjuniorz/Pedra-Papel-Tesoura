using System.Security.Cryptography;

while (true)
{
    const int ESCOLHA_PEDRA = 1;
    const int ESCOLHA_PAPEL = 2;
    const int ESCOLHA_TESOURA = 3;

    // 1. Imput da escolha do jogador
    int escolhaJogador;

    do // vai executar pelo menos uma vez
    {
        Console.Clear();
        Console.WriteLine("-----------------------------");
        Console.WriteLine("Pedra, Papel, Tesoura");
        Console.WriteLine("-----------------------------");
        Console.WriteLine("1 - Pedra");
        Console.WriteLine("2 - Papel");
        Console.WriteLine("3 - Tesoura");
        Console.WriteLine("-----------------------------");

        Console.Write("Digite uma opção válida: ");
        string? strescolhaJogador = Console.ReadLine();
        Console.WriteLine("-----------------------------");

        if (strescolhaJogador == "1" || strescolhaJogador == "2" || strescolhaJogador == "3")
        {
            escolhaJogador = Convert.ToInt32(strescolhaJogador);
            break;
        }
    } while (true);

    // 2. Escolha aleatoria do computador
    int escolhaComputador = RandomNumberGenerator.GetInt32(1, 4);

    // 3. Comparacao dos valores
    if (escolhaJogador == escolhaComputador)
    {
        Console.WriteLine("Empate!");
    }

    else if (escolhaJogador == ESCOLHA_PEDRA)
    {
        Console.Write("Pedra vs ");

        if (escolhaComputador == ESCOLHA_PAPEL)
        {
            Console.WriteLine("Papel");
            Console.WriteLine("O Computador Venceu!");
        }
        else if (escolhaComputador == ESCOLHA_TESOURA)
        {
            Console.WriteLine("Tesoura");
            Console.WriteLine("Voce Venceu!");
        }
    }

    else if (escolhaJogador == ESCOLHA_PAPEL)
    {
        Console.Write("Papel vs");

        if (escolhaComputador == ESCOLHA_TESOURA)
        {
            Console.WriteLine("Tesoura");
            Console.WriteLine("O Computador Venceu!");
        }
        else if (escolhaComputador == ESCOLHA_PEDRA)
        {
            Console.Write("Pedra");
            Console.WriteLine("Voce Venceu!");
        }
    }

    else if (escolhaJogador == ESCOLHA_TESOURA)
    {
        Console.WriteLine("Tesoura vs ");

        if (escolhaComputador == ESCOLHA_PAPEL)
        {
            Console.WriteLine("Papel");
            Console.WriteLine("Voce Venceu!");
        }
    }
    Console.WriteLine("-----------------------------");

    Console.WriteLine("Deseja Continuar? (s/N)");
    string opcaoContinuar = Console.ReadLine()?.ToUpper();

    if (opcaoContinuar != "S")
        break;
}

