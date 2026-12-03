namespace ConsoleEngine;

public static class Shapes
{
    public static readonly Shape Sun = new Shape(new[]
    {
        "  . | .  ",
        " - (O) - ",
        "  ' | '  "
    });

    public static readonly Shape Cloud = new Shape(new[]
    {
        "   .--.   ",
        " .(    ). ",
        "(___.__)_)"
    });

    public static readonly Shape Mountain = new Shape(new[]
    {
        "       /^v^       ",
        "      /    ^      ",
        "     /  ^^  ^     ",
        "    /        ^    ",
        "   /   /^^    ^   ",
        "  /   /        ^  ",
        " /___/__________^ "
    });

    public static readonly Shape PineTree = new Shape(new[]
    {
        "   ^   ",
        "  /*^  ",
        " /***^ ",
        "/*****^",
        "  | |  "
    });

    public static readonly Shape Cabin = new Shape(new[]
    {
        "   .-------.   ",
        "  /         ^  ",
        " /___________^ ",
        " |  [=]  _   | ",
        " |      | |  | ",
        " +------+----+ "
    });

    /// <summary>원하는 길이만큼 바닥선을 동적으로 생성해 반환한다.</summary>
    public static Shape CreateGround(int width)
    {
        return new Shape(new[] { new string('=', width) });
    }
}
