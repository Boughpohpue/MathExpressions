using Infertus.Math.Expressions.Enums;
using Infertus.Math.Expressions.Extensions;

namespace Infertus.Math.Expressions;

public class FractionOperationExpression
{
    private string _expression;
    private FractionExpression? _valueExpression;

    public FractionExpression Left { get; init; }
    public FractionExpression Right { get; init; }
    public Operation Operation { get; init; }

    public FractionOperationExpression(string expression)
    {
        _expression = expression;

        var expr = new Expression(expression);
        if (!IsValid(expr))
            throw new ArgumentException($"'{expression}' is not a valid fraction operation expression!");        

        Operation = expr.Operations[0];
        Left = IsValid(expr.Expressions[0])
            ? new FractionOperationExpression(expr.Expressions[0].CleanExpression)
                .GetValueExpression() 
            : FractionExpression.FromMathExpression(expr.Expressions[0]);

        Right = IsValid(expr.Expressions[1])
            ? new FractionOperationExpression(expr.Expressions[1].CleanExpression)
                .GetValueExpression()
            : FractionExpression.FromMathExpression(expr.Expressions[1]);

        CalculationLog.Add($"{_expression}");
    }

    public string ExpressionStr => _expression;
    public string CleanExpression => _expression.CleanExpression();
    public FractionExpression ValueExpression => GetValueExpression();
    public string ResultString => $"RESULT: {ValueExpression.CleanExpression}";
    public string Log => CalculationLog.GetContent();

    public override string ToString() => $"{CleanExpression} = {ValueExpression}";

    public static bool IsValid(Expression expression) =>
        expression.Expressions.Count >= 2
            && expression.Expressions.All(e => FractionExpression.IsValid(e) || IsValid(e));

    public static bool IsValid(string expression) =>
        IsValid(new Expression(expression));

    private FractionExpression GetValueExpression()
    {
        if (_valueExpression == null)
        {
            _valueExpression = Operation switch
            {
                Operation.Add => Add(),
                Operation.Sub => Subtract(),
                Operation.Mul => Multiply(),
                Operation.Div => Divide(),
                _ => throw new InvalidOperationException()
            };
        }

        CalculationLog.Add($"{_expression} = {_valueExpression.CleanExpression}");

        return _valueExpression;
    }

    private FractionExpression Add()
    {
        var ln = Left.Numerator.CleanExpression;
        var ld = Left.Denominator.CleanExpression;
        var rn = Right.Numerator.CleanExpression;
        var rd = Right.Denominator.CleanExpression;

        if (ld == rd)
            return new FractionExpression($"(({ln})+({rn}))/({ld})");

        var commonDen = $"{ld}*{rd}";
        var leftScaled = $"{ln}*{rd}";
        var rightScaled = $"{rn}*{ld}";

        return new FractionExpression($"(({leftScaled})+({rightScaled}))/({commonDen})");
    }

    private FractionExpression Subtract()
    {
        var ln = Left.Numerator.CleanExpression;
        var ld = Left.Denominator.CleanExpression;
        var rn = Right.Numerator.CleanExpression;
        var rd = Right.Denominator.CleanExpression;

        if (ld == rd)
            return new FractionExpression($"(({ln})-({rn}))/({ld})");

        var commonDen = $"{ld}*{rd}";
        var leftScaled = $"{ln}*{rd}";
        var rightScaled = $"{rn}*{ld}";

        return new FractionExpression($"(({leftScaled})-({rightScaled}))/({commonDen})");
    }

    private FractionExpression Multiply()
    {
        var numerator = Left.Numerator.Value * Right.Numerator.Value;
        var denominator = Left.Denominator.Value * Right.Denominator.Value;
        return new FractionExpression($"({numerator}/{denominator})");
    }

    private FractionExpression Divide()
    {
        var numerator = Left.Numerator.Value * Right.Denominator.Value;
        var denominator = Left.Denominator.Value * Right.Numerator.Value;
        return new FractionExpression($"({numerator}/{denominator})");
    }

    private (double leftNum, double rightNum, double commonDenom) PrepareForAddSub()
    {
        var commonDenom = Left.GetBestCommonDenominator(Right);
        var leftNum = Left.Numerator.Value * (commonDenom / Left.Denominator.Value);
        var rightNum = Right.Numerator.Value * (commonDenom / Right.Denominator.Value);
        return (leftNum, rightNum, commonDenom);
    }
}
