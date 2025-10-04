namespace TextRPG.Scripts.Util;

public static class Util
{

    public static T RandomPick<T>(List<T> list)
    {
        Random rnd = new Random();
        return list[rnd.Next(0, list.Count)];
    }
}