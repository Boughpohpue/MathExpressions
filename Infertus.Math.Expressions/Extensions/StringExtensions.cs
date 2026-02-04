using Infertus.Math.Expressions.Extensions;

namespace Infertus.Math.Expressions.Extensions;

public static class StringExtensions
{
    private static readonly char[] DigitChars = [.. "0123456789"];
    private static readonly char[] ExpressionChars = [.. "0123456789.()+-*/^"];

    public static int Count(this string s, char c) => 
        s.ToArray().ToList().Count(x => x == c);

    public static string CleanExpression(this string expression) =>
        new([.. expression.Where(c => ExpressionChars.Contains(c))]);

    public static bool IsValidExpression(this string expression) =>
        expression.Length > 0
            && expression.IndexOfAny([.. DigitChars]) >= 0
            && expression.Count(c => c == '(') == expression.Count(c => c == ')');

    public static string TryRemoveWrappingBrackets(this string expression) =>
        expression.HasWrappingBrackets()
            ? expression.Substring(1, expression.Length - 1)
            : expression;

    public static bool HasWrappingBrackets(this string expression)
    {
        if (!expression.Contains('('))
            return false;

        var open = 0;
        var close = 0;
        for (var i = 0; i < expression.Length; i++)
        {
            var c = expression[i];
            if (c == '(') open++;
            else if (c == ')')
            {
                close++;
                if (open == close)
                    return i == expression.Length - 1;
            }
        }
        return false;
    }
}
