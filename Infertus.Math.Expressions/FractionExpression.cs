using Infertus.Math.Expressions.Enums;
using Infertus.Math.Expressions.Extensions;

namespace Infertus.Math.Expressions;

public class FractionExpression
{
    private string _expression;

    public Expression Numerator { get; init; }
    public Expression Denominator { get; init; }

    public FractionExpression(string expression)
    {
        _expression = expression;

        var expr = new Expression(expression);
        CalculationLog.Add($"{expr.ToEvaluationString()}");
        if (!IsValid(expr))
        {
            expr = new Expression($"({expression}) / 1");
        }

        TrySimplify(expr, out expr);

        if (CleanExpression != expr.CleanExpression && CleanExpression != $"({expr.CleanExpression})")
            CalculationLog.Add($"{CleanExpression} = {expr.CleanExpression}");

        _expression = expr.ExpressionStr;
        
        Numerator = FractionOperationExpression.IsValid(expr.Expressions[0])
            ? new Expression(new FractionOperationExpression(expr.Expressions[0].CleanExpression).ValueExpression.CleanExpression)
            : expr.Expressions[0];
        Denominator= FractionOperationExpression.IsValid(expr.Expressions[1])
            ? new Expression(new FractionOperationExpression(expr.Expressions[1].CleanExpression).ValueExpression.CleanExpression)
            : expr.Expressions[1];
    }

    public string ExpressionStr => _expression;
    public string CleanExpression => _expression.CleanExpression();
    public double Value => Numerator.Value / Denominator.Value;
    public string ResultString => $"RESULT: {Value}";
    public string Log => CalculationLog.GetContent();

    public string ToEvaluationString()
    {
        var (simNum, simDen) = SimplifyFraction(Numerator.Value, Denominator.Value);

        var numStr = Numerator.ToEvaluationString();
        if (string.IsNullOrWhiteSpace(numStr))
            numStr = Numerator.CleanExpression;

        var denStr = Denominator.ToEvaluationString();
        if (string.IsNullOrWhiteSpace(denStr))
            denStr = Denominator.CleanExpression;
        
        var numDenStr = $"{numStr}/{denStr}";
        var numDenValStr = $"{Numerator.Value}/{Denominator.Value}";
        var simNumDenStr = $"{simNum}/{simDen}";

        var evaluated = numDenStr;
        if (numDenStr != numDenValStr)
            evaluated += $" = {numDenValStr}";
        if (numDenStr != simNumDenStr)
            evaluated += $" = {simNumDenStr}";

        return evaluated;
    }

    public override string ToString()
    {
        var evaluated = ToEvaluationString();
        var s = CleanExpression;
        if (s != evaluated)
            s += $" = {evaluated}";

        return s;
    }
        

    public static FractionOperationExpression operator +(FractionExpression left, FractionExpression right) 
        => new($"(({left.ExpressionStr})+({right.ExpressionStr}))");
    public static FractionOperationExpression operator -(FractionExpression left, FractionExpression right)
        => new($"(({left.ExpressionStr})-({right.ExpressionStr}))");
    public static FractionOperationExpression operator *(FractionExpression left, FractionExpression right)
        => new($"(({left.ExpressionStr}*({right.ExpressionStr}))");
    public static FractionOperationExpression operator /(FractionExpression left, FractionExpression right)
        => new($"(({left.ExpressionStr})/({right.ExpressionStr}))");

    public static FractionExpression FromMathExpression(Expression expr) =>
        IsValid(expr)
            ? new FractionExpression(expr.CleanExpression)
            : new FractionExpression($"({expr.CleanExpression}/1)");

    public Expression ToExpression() =>
        new Expression(Numerator, Denominator, Operation.Div);

    public static bool IsValid(Expression expression) =>
        expression.Expressions.Count == 2
        && expression.Operations.Count == 1
        && expression.Operations[0] == Operation.Div;

    public static bool IsValid(string expression) =>
        IsValid(new Expression(expression));

    public double GetBestCommonDenominator(FractionExpression other)
    {
        var denominatorA = this.Denominator.Value;
        var denominatorB = other.Denominator.Value;

        if (denominatorA == denominatorB) return denominatorA;

        if (denominatorA < denominatorB && denominatorB % denominatorA == 0) return denominatorB;

        if (denominatorA > denominatorB && denominatorA % denominatorB == 0) return denominatorA;

        return denominatorA * denominatorB;
    }

    private bool TrySimplify(Expression expression, out Expression simplified)
    {
        if (!expression.Expressions[0].IsScalar || !expression.Expressions[1].IsScalar)
        {
            simplified = expression;
            return false;
        }

        var (num, denom) = SimplifyFraction(expression.Expressions[0].Value, expression.Expressions[1].Value);
        simplified = new Expression($"{num}/{denom}");
        return true;
    }

    private static (double numerator, double denominator) SimplifyFraction(double num, double denom)
    {
        double gcd = GetGreatestCommonDivisor(num, denom);
        return (num / gcd, denom / gcd);
    }

    public static double GetLeastCommonDenominator(double a, double b)
    {
        var denominatorA = a;
        var denominatorB = b;

        if (denominatorA == denominatorB) return denominatorA;

        if (denominatorA < denominatorB && denominatorB % denominatorA == 0) return denominatorB;

        if (denominatorA > denominatorB && denominatorA % denominatorB == 0) return denominatorA;

        return denominatorA * denominatorB;
    }

    public static double GetGreatestCommonDivisor(double a, double b)
    {
        while (b != 0)
        {
            var temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }
}
