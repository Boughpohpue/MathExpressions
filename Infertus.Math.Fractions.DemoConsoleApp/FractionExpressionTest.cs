using Infertus.Math.Expressions;

namespace Infertus.Math.Fractions.DemoConsoleApp;

public static class FractionExpressionTest
{
    public static void Test()
    {
        // Simple fractions
        //var f1 = new FractionExpression("1/2");
        //var f2 = new FractionExpression("1/3");
        //Console.WriteLine($"f1 = {f1}");
        //Console.WriteLine($"f2 = {f2}");

        //// Addition
        //var add = new FractionOperationExpression("(1/2) + (1/3)");
        //Console.WriteLine($"Addition: {add}"); // Expect (3/6 + 2/6) = 5/6

        //// Subtraction
        //var sub = new FractionOperationExpression("(1/2) - (1/4)");
        //Console.WriteLine($"Subtraction: {sub}"); // Expect (2/4 - 1/4) = 1/4

        //// Multiplication
        //var mul = new FractionOperationExpression("(2/3) * (3/4)");
        //Console.WriteLine($"Multiplication: {mul}"); // Expect (2*3)/(3*4) = 6/12

        //// Division
        //var div = new FractionOperationExpression("(2/5) / (3/7)");
        //Console.WriteLine($"Division: {div}"); // Expect (2*7)/(5*3) = 14/15

        // Nested fractions
        var nestedStr = "((1/2) + (1/3)) / ((2/5) * (3/4))";
        Console.WriteLine($"Nested fraction operation expression:\n{nestedStr}\n");
        Console.WriteLine($"Calculations:\n{nestedStr}");
        var nestedExpr = new FractionOperationExpression(nestedStr);
        var resultStr = nestedExpr.ResultString;
        Console.WriteLine(nestedExpr.Log);
        Console.WriteLine($"{resultStr}");
        Console.WriteLine($"{new((Enumerable.Repeat('=', resultStr.Length)).ToArray())}");
    }
}
