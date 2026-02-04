using Infertus.Math.Expressions.Enums;
using Infertus.Math.Expressions.Extensions;
using Infertus.Math.Expressions.Models;

namespace Infertus.Math.Expressions;

public class Expression
{
    private string _expression;
    private double _value = double.NaN;
    private double _calculatedValue = double.NaN;

    public List<Operation> Operations { get; init; } = [];
    public List<Expression> Expressions { get; init; } = [];

    public Expression(string expression)
    {
        _expression = expression;

        if (double.TryParse(CleanExpression, out double value) 
            || double.TryParse(CleanExpression.TryRemoveWrappingBrackets(), out value))
        {
            _value = value;
            return;
        }

        var parsed = ExpressionParser.Parse(CleanExpression);

        if (!parsed.IsValid)
            throw new ArgumentException($"'{expression}' is not a valid math expression!");

        Operations.AddRange(parsed.Operations.Select(o => o.ToOperation()));
        Expressions.AddRange(parsed.Expressions.Select(e => new Expression(e)));
    }

    public Expression(Expression left, Expression right, Operation operation)
        : this($"({left.CleanExpression}{(char)operation}{right.CleanExpression})") { }

    public bool IsScalar => !double.IsNaN(_value);
    public double Value => Calculate();
    public string ExpressionStr => _expression;
    public string CleanExpression => ExpressionStr.CleanExpression();
    public string ResultString => $"RESULT: {Value}";
    public string Log => CalculationLog.GetContent();

    public string ToEvaluationString(bool replaceScalars = true)
    {
        if (IsScalar)
            return "";

        var parts = Expressions.Select(e => 
            replaceScalars && (e.IsScalar || e.Expressions.All(i => i.IsScalar)) 
                ? e.Value.ToString() 
                : e.ToEvaluationString(replaceScalars))
            .Where(p => !string.IsNullOrEmpty(p)).ToList();

        var s = $"{parts[0]}";
        for (int i = 0; i < Operations.Count; i++)
            s += $"{(char)Operations[i]}{parts[i + 1]}";

        return $"({s})";
    }

    public override string ToString()
    {
        if (IsScalar)
            return $"{_value}";

        var s = $"{Expressions[0]}";
        for (var i = 0; i < Operations.Count; i++)
            s += $"{(char)Operations[i]}{Expressions[i + 1]}";

        return _expression.HasWrappingBrackets()
            ? $"({s})"
            : s;
    }

    public static bool IsValid(string expression) =>
        ExpressionParser.Parse(expression).IsValid;

    private double Calculate()
    {
        if (!double.IsNaN(_value))
            return _value;

        if (!double.IsNaN(_calculatedValue))
            return _calculatedValue;

        var chain = new ExpressionChain(Operations, Expressions).GetCompiled();

        var calculatedValue = chain.Expressions[0].Value;

        for (var i = 0; i < chain.Operations.Count; i++)
        {
            var nextExprValue = chain.Expressions[i + 1].Value;

            calculatedValue = chain.Operations[i] switch
            {
                Operation.Add => calculatedValue + nextExprValue,
                Operation.Sub => calculatedValue - nextExprValue,
                Operation.Mul => calculatedValue * nextExprValue,
                Operation.Div => calculatedValue / nextExprValue,
                _ => calculatedValue
            };
        }

        _calculatedValue = calculatedValue;

        var evaluatedStr = ToEvaluationString();

        if (_expression == evaluatedStr)
            CalculationLog.Add($"{_expression} = {calculatedValue}");
        else
            CalculationLog.Add($"{_expression} = {ToEvaluationString()} = {calculatedValue}");

        return calculatedValue;
    }
}
