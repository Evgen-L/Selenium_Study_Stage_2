using System.Text;
using System.Text.RegularExpressions;
using Aquality.Selenium.Core.Logging;

namespace Userinterface.Core.Utils;

public class RandomUtility
{
    private static readonly Random _random = new();
    private const string LatinLowercase = "abcdefghijklmnopqrstuvwxyz";
    private const string LatinCapitals = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Numbers = "0123456789";
    private const string CyrillicLetters = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
    private const string AllChars = LatinLowercase + LatinCapitals + Numbers;
    private const string LatinPattern = "[a-z || A-Z]";

    public static string GenerateText(int length)
    {
        var result = new string(Enumerable.Range(0, length)
            .Select(_ => AllChars[_random.Next(AllChars.Length)]).ToArray());

        Logger.Instance.Debug($"[GENERATE TEXT] chars length: {length} result: {result}");

        return result;
    }

    public static int Next(int min, int max)
    {
        var result = _random.Next(min, max);
        Logger.Instance.Debug($"[NEXT NUM] min: {min} max: {max} result: {result}");

        return result;
    }
    
    public static int Next(int length)
    {
        return Next(0, length);
    }
    
    public static string GetRandomPassword(string email, int length)
    {
        Logger.Instance.Debug($"[GENERATE PASSWORD] email: {email} length: {length}");
        if (length < 10) //Здесь нужно будет поменять и получать значение из конфига по идее
        {
            Logger.Instance.Info($"[GENERATE PASSWORD] Warning: password length must be at least 10. Current length: {length}. Will generate password with minimum length 10.");
            length = 10;//Здесь соответсвенно тоже
        }

        return GeneratePassword(email, length);
    }

    private static string GeneratePassword(string email, int length)
    {
        var stringBuilder = new StringBuilder();
        
        stringBuilder.Append(LatinCapitals[_random.Next(LatinCapitals.Length)]);
        stringBuilder.Append(Numbers[_random.Next(Numbers.Length)]);
        
        var emailLetters = Regex.Matches(email.ToLower(), LatinPattern);
        if (emailLetters.Count > 0)
        {
            stringBuilder.Append(emailLetters[_random.Next(emailLetters.Count)].Value);
        }
        else
        {
            Logger.Instance.Error($"[GENERATE PASSWORD] Argument exception: email {email} must contain at least one letter for password generate.");
            throw new ArgumentException();
        }
        
        stringBuilder.Append(CyrillicLetters[_random.Next(CyrillicLetters.Length)]);
        
        while (stringBuilder.Length < length)
        {
            stringBuilder.Append(AllChars[_random.Next(AllChars.Length)]);
        }
        
        return new string(stringBuilder.ToString().OrderBy(_ => _random.Next()).ToArray());
    }
}