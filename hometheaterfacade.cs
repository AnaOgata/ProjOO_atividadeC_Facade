using System;

class TV
{
    public void Ligar()   => Console.WriteLine("[TV] Ligando a TV.");
    public void Desligar() => Console.WriteLine("[TV] Desligando a TV.");
    public void SetEntrada(string entrada) =>
        Console.WriteLine($"[TV] Entrada definida para: {entrada}.");
}

class Projetor
{
    public void Ligar()    => Console.WriteLine("[Projetor] Ligando o projetor.");
    public void Desligar() => Console.WriteLine("[Projetor] Desligando o projetor.");
    public void SetModo(string modo) =>
        Console.WriteLine($"[Projetor] Modo definido para: {modo}.");
}

class Receiver
{
    public void Ligar()    => Console.WriteLine("[Receiver] Ligando o receiver.");
    public void Desligar() => Console.WriteLine("[Receiver] Desligando o receiver.");
    public void SetVolume(int volume) =>
        Console.WriteLine($"[Receiver] Volume ajustado para {volume}.");
}

class PlayerMidia
{
    public void Ligar()    => Console.WriteLine("[Player de Mídia] Ligando o player.");
    public void Desligar() => Console.WriteLine("[Player de Mídia] Desligando o player.");
    public void Play(string midia) =>
        Console.WriteLine($"[Player de Mídia] Reproduzindo: {midia}.");
    public void SetModo(string modo) =>
        Console.WriteLine($"[Player de Mídia] Modo definido para: {modo}.");
}

class SistemaSom
{
    public void Ligar()    => Console.WriteLine("[Som] Ligando o sistema de som.");
    public void Desligar() => Console.WriteLine("[Som] Desligando o sistema de som.");
    public void SetSurroundSound(bool ativo) =>
        Console.WriteLine($"[Som] Surround sound: {(ativo ? "ativado" : "desativado")}.");
}

class LuzAmbiente
{
    public void Ligar()    => Console.WriteLine("[Luz] Ligando a luz ambiente.");
    public void Desligar() => Console.WriteLine("[Luz] Desligando a luz ambiente.");
    public void SetBrilho(int pct) =>
        Console.WriteLine($"[Luz] Brilho ajustado para {pct}%.");
}

class HomeTheaterFacade
{
    private readonly TV _tv;
    private readonly Projetor _projetor;
    private readonly Receiver _receiver;
    private readonly PlayerMidia _player;
    private readonly SistemaSom _som;
    private readonly LuzAmbiente _luz;

    public HomeTheaterFacade(TV tv, Projetor projetor, Receiver receiver,
                              PlayerMidia player, SistemaSom som, LuzAmbiente luz)
    {
        _tv = tv;
        _projetor = projetor;
        _receiver = receiver;
        _player = player;
        _som = som;
        _luz = luz;
    }

    public void AssistirFilme(string filme)
    {
        Console.WriteLine("\n=== Preparando Home Theater para assistir ao filme... ===");
        _luz.Ligar();
        _luz.SetBrilho(20);
        _projetor.Ligar();
        _projetor.SetModo("Widescreen");
        _tv.Ligar();
        _tv.SetEntrada("HDMI-1");
        _receiver.Ligar();
        _receiver.SetVolume(40);
        _som.Ligar();
        _som.SetSurroundSound(true);
        _player.Ligar();
        _player.SetModo("Filme");
        _player.Play(filme);
        Console.WriteLine($"=== Curtindo \"{filme}\"! Boa sessão! ===\n");
    }

    public void OuvirMusica(string playlist)
    {
        Console.WriteLine("\n=== Preparando Home Theater para ouvir música... ===");
        _luz.Ligar();
        _luz.SetBrilho(60);
        _som.Ligar();
        _som.SetSurroundSound(false);
        _receiver.Ligar();
        _receiver.SetVolume(30);
        _player.Ligar();
        _player.SetModo("Música");
        _player.Play(playlist);
        Console.WriteLine($"=== Curtindo a playlist \"{playlist}\"! ===\n");
    }

    public void Desligar()
    {
        Console.WriteLine("\n=== Desligando o Home Theater... ===");
        _player.Desligar();
        _som.Desligar();
        _receiver.Desligar();
        _tv.Desligar();
        _projetor.Desligar();
        _luz.Desligar();
        Console.WriteLine("=== Home Theater desligado. Até logo! ===\n");
    }
}

class Program
{
    static void Main()
    {
        var tv = new TV();
        var projetor = new Projetor();
        var receiver = new Receiver();
        var player = new PlayerMidia();
        var som = new SistemaSom();
        var luz = new LuzAmbiente();

        var homeTheater = new HomeTheaterFacade(tv, projetor, receiver, player, som, luz);

        homeTheater.AssistirFilme("Interestelar");
        homeTheater.Desligar();
        homeTheater.OuvirMusica("Jazz Noturno");
        homeTheater.Desligar();
    }
}
