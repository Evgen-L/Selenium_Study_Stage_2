using Aquality.Selenium.Core.Logging;

namespace YandexApiTestProject.Core.Utils;

public static class RandomUtility
{
    private static readonly Random random = new();
    private const string LatinLowercase = "abcdefghijklmnopqrstuvwxyz";
    private const string LatinCapitals = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Numbers = "0123456789";
    private const string AllChars = LatinLowercase + LatinCapitals + Numbers;

    public static string GenerateText(int length)
    {
        var result = new string(Enumerable.Range(0, length)
            .Select(_ => AllChars[random.Next(AllChars.Length)]).ToArray());

        Logger.Instance.Debug($"[{nameof(RandomUtility)}] Generate Text with chars length: {length} result: {result}");

        return result;
    }
}