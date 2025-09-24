using Aquality.Selenium.Core.Logging;
using OpenQA.Selenium.DevTools.V137.Input;
using TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Models;

namespace TestJsonPlaceholderApiProject.Core.Utils;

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

    public static Post GeneratePost(int titleLength, int bodyLength, int maxUserId)
    {
        Logger.Instance.Debug($"[{nameof(RandomUtility)}] Generate Post with title length: {titleLength}, body length: {bodyLength}, max userId: {maxUserId}");
        var post = new Post
        {
            Title = GenerateText(random.Next(titleLength)),
            Body = GenerateText(random.Next(bodyLength)),
            UserId = Next(maxUserId)
        };
        
        return post;
    }

    public static int Next(int min, int max)
    {
        var result = random.Next(min, max);
        Logger.Instance.Debug($"[{nameof(RandomUtility)}] Generate number: min value: {min} max value: {max} result: {result}");

        return result;
    }
    
    public static int Next(int length)
    {
        return Next(0, length);
    }
}