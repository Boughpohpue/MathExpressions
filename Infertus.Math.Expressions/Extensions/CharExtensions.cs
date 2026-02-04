namespace Infertus.Math.Expressions.Extensions;

public static class CharExtensions
{
    private const string OperationChars = "+-*/^";

    public static bool IsOperationChar(char c) =>
        OperationChars.IndexOf(c) >= 0;
}
