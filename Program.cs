
void Apresentacao()
{
    Console.WriteLine(@"
 █████╗ ██████╗ ██╗██╗   ██╗██╗███╗   ██╗██╗  ██╗ █████╗      ██████╗     ███╗   ██╗██╗   ██╗███╗   ███╗███████╗██████╗  ██████╗ 
██╔══██╗██╔══██╗██║██║   ██║██║████╗  ██║██║  ██║██╔══██╗    ██╔═══██╗    ████╗  ██║██║   ██║████╗ ████║██╔════╝██╔══██╗██╔═══██╗
███████║██║  ██║██║██║   ██║██║██╔██╗ ██║███████║███████║    ██║   ██║    ██╔██╗ ██║██║   ██║██╔████╔██║█████╗  ██████╔╝██║   ██║
██╔══██║██║  ██║██║╚██╗ ██╔╝██║██║╚██╗██║██╔══██║██╔══██║    ██║   ██║    ██║╚██╗██║██║   ██║██║╚██╔╝██║██╔══╝  ██╔══██╗██║   ██║
██║  ██║██████╔╝██║ ╚████╔╝ ██║██║ ╚████║██║  ██║██║  ██║    ╚██████╔╝    ██║ ╚████║╚██████╔╝██║ ╚═╝ ██║███████╗██║  ██║╚██████╔╝
╚═╝  ╚═╝╚═════╝ ╚═╝  ╚═══╝  ╚═╝╚═╝  ╚═══╝╚═╝  ╚═╝╚═╝  ╚═╝     ╚═════╝     ╚═╝  ╚═══╝ ╚═════╝ ╚═╝     ╚═╝╚══════╝╚═╝  ╚═╝ ╚═════╝ 
     
|=================================================================================================================================|
|                                                   R E G R A S  D O  G A M E                                                     |
|=================================================================================================================================|
|                               1º REGRA - Você tem apenas 3 tentativas para adivinhar o numero                                   |
|                               2º REGRA - Serão gerados número inteiros de 1 a 10 aleatóriamente                                 |
|                               3ª REGRA - Cada palavra acertada gera 1 ponto, e eles se acumulam                                 |
|                               4ª REGRA - A cada nova palavra para adivinha você renovara as 3 tentativas                        |");
}

void DesbloquearTela()
{
    string espacos = new string(' ', 45);
    Console.WriteLine("\n\n"+espacos + ">>Pressione qualquer tecla para Iniciar<<");
    Console.ReadKey(true);
}
 
int GerarNumero()
{
    var rand = new Random();
    return rand.Next(1, 11);
}

string GerarMensagem(int numeroGerado, int numeroUsuario, bool erroEntrada)
{
    if (erroEntrada)
        return new string(' ', 25) + "Número fornecido é inválido" + new string(' ', 51);
    if (numeroUsuario > numeroGerado)
        return new string(' ', 8) + "DICA: O numero que você colocou é maior que o numero a ser adivinhado" + new string(' ', 26);
    else
        return new string(' ', 8) + "DICA: O numero que você colocou é menor que o numero a ser adivinhado" + new string(' ', 26);

}

void GerarHUD(int tentativa, int pontos, string? mensagem)
{
    if (mensagem == null)
        mensagem = new string(' ', 103);

    Console.WriteLine(@$"|=================================================================================================================================|
|   Pontos {pontos}pt |{mensagem}| Vidas x{tentativa} |
|=================================================================================================================================|");

}

bool AdivinharNumero(int numeroGerado, int numeroUsuario)
{
    try
    {
        if(numeroUsuario == numeroGerado)
        {
            Console.WriteLine("Você ganhou");
            return true;
        }
       
        return false;
    }
    catch (Exception ex) 
    {
        Console.WriteLine("Numero inválido");
        return false;
    }
    
}

#region Efeitos Sonoros
void GerarEfeitoSonoroErro()
{
    // Frequências baixas para efeito de erro
    int[] notasErro = { 600, 500, 400 };
    int duracao = 150; // duração de cada beep em ms

    foreach (var nota in notasErro)
    {
        Console.Beep(nota, duracao);
        Thread.Sleep(50); // pequena pausa entre os beeps
    }
}

void GerarEfeitoSonoroSucesso()
{
    // Frequências ascendentes para efeito de sucesso
    int[] notasSucesso = { 400, 500, 600, 700, 800 };
    int duracao = 150; // duração de cada beep em ms

    foreach (var nota in notasSucesso)
    {
        Console.Beep(nota, duracao);
        Thread.Sleep(50); // pequena pausa entre as notas
    }
}

void GerarEfeitoFimGame()
{
    // Notas da melodia (frequência em Hz)
    int[] notes = { 523, 659, 784, 1047, 784, 659, 523 };
    // Duração de cada nota (em ms)
    int[] durations = { 300, 300, 300, 500, 300, 300, 600 };

    for (int i = 0; i < notes.Length; i++)
    {
        Console.Beep(notes[i], durations[i]);
        Thread.Sleep(50); // pequeno intervalo entre as notas
    }
}

#endregion

Apresentacao();
DesbloquearTela();

int numeroGerado = GerarNumero();
int pontos = 0;
int tentativas = 3;
string? msgHud = null;

while (tentativas > 0)
{ 
    Console.Clear();
    Apresentacao();
    GerarHUD(tentativas, pontos, msgHud);
    Console.Write("   Qual é o numero? ");
    var numeroUsuario = Console.ReadLine();

    try
    {
        if (AdivinharNumero(numeroGerado, int.Parse(numeroUsuario)))
        {
            tentativas = 3;
            numeroGerado = GerarNumero();
            pontos++;
            msgHud = null;
            GerarEfeitoSonoroSucesso();
        }
        else
        {
            tentativas--;
            msgHud = GerarMensagem(numeroGerado, int.Parse(numeroUsuario), false);
            if(tentativas != 0)
                GerarEfeitoSonoroErro();
        }
    }
    catch (Exception)
    {
        Console.Clear();
        GerarEfeitoSonoroErro();
        GerarHUD(tentativas, pontos, new string(' ', 25) + "Número fornecido é inválido" + new string(' ', 51));
        Console.WriteLine(new string(' ', 45) + ">>Pressione qualquer tecla para Continuar<<");
        Console.ReadKey(true);
    }
}

if(tentativas == 0)
{
    Console.WriteLine("Você perdeu, o numero era " + numeroGerado);
    GerarEfeitoFimGame();
}