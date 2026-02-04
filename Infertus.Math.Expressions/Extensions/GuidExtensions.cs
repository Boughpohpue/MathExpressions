namespace Infertus.Math.Expressions.Extensions;

public static class GuidExtensions
{
    public static string ToShortId2(this Guid guid, int length = 6)
    {
        var chars = guid.ToString("N");
        var len = System.Math.Min(length, chars.Length);

        return new string(
            chars
                .OrderBy(_ => Random.Shared.Next())
                .Take(len)
                .ToArray()
        );
    }
}
