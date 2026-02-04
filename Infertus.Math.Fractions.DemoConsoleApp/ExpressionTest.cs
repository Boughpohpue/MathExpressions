using Infertus.Math.Expressions;

namespace Infertus.Math.Fractions.DemoConsoleApp;

public static class ExpressionTest
{
    public static void Test()
    {
        var exStr = "(6+9)+(-3+4)*(5+6)-(7+8)/(9-4)";
        Console.WriteLine($"Input expression:\n{exStr}\n");

        Console.WriteLine("Calculations:");
        var expr = new Expression(exStr);
        var resultStr = expr.ResultString;
        Console.WriteLine(expr.Log);
        Console.WriteLine($"{resultStr}");
        Console.WriteLine($"{new((Enumerable.Repeat('=', resultStr.Length)).ToArray())}");
    }
}
