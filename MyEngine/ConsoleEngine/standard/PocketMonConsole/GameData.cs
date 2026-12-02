namespace PocketMonConsole;

public class Monster
{
    public string Name { get; }
    public int MaxHp { get; }
    public int Hp { get; set; }
    public int Attack { get; }

    public Monster(string name, int maxHp, int attack)
    {
        Name = name;
        MaxHp = maxHp;
        Hp = maxHp;
        Attack = attack;
    }

    public Monster Clone() => new Monster(Name, MaxHp, Attack);
}

public static class PlayerData
{
    public static int X = 5;
    public static int Y = 5;
    public static int Gold = 500;
    public static int PokeBalls = 3;
    public static int PlayerHp = 100;
    public static int PlayerMaxHp = 100;

    // 전투 결과 저장용
    public static int Wins = 0;
    public static int Captures = 0;
    public static List<string> BattleHistory = new List<string>();

    // 사전 정의된 야생 몬스터 풀
    public static readonly Monster[] WildPool =
    {
        new Monster("PIKACHU", 35, 8),
        new Monster("CHARMANDER", 40, 10),
        new Monster("SQUIRTLE", 45, 7),
        new Monster("BULBASAUR", 45, 7),
        new Monster("EEVEE", 38, 9)
    };

    public static void Reset()
    {
        X = 5;
        Y = 5;
        Gold = 500;
        PokeBalls = 3;
        PlayerHp = 100;
        Wins = 0;
        Captures = 0;
        BattleHistory.Clear();
    }
}
