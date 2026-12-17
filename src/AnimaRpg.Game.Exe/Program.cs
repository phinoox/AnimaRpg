namespace AnimaRpg.Game;

class Program
{
    static void Main(string[] args)
    {
        using var game = new AnimaRpgGame();
        game.Run();
    }
}