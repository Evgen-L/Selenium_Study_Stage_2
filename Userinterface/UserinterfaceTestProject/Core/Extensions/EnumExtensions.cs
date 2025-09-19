using Userinterface.Core.Utils;

namespace Userinterface.Core.Extensions;

public static class EnumExtensions
{
    public static string GetDescription(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());

        var attribute = (System.ComponentModel.DescriptionAttribute)
            Attribute.GetCustomAttribute(field, typeof(System.ComponentModel.DescriptionAttribute));

        return attribute?.Description ?? value.ToString();
    }

    public static T GetRandomValue<T>() where T : Enum
    {
        var values = Enum.GetValues(typeof(T));
        return (T)values.GetValue(RandomUtility.Next(values.Length));
    }
}