namespace Infertus.Math.Expressions.Extensions;

public static class CollectionsExtensions
{
    public static IEnumerable<T> Reverted<T>(this IEnumerable<T> source)
    {
        var copy = new List<T>(source);
        copy.Reverse();
        return copy;
    }
}
