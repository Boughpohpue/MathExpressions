namespace Infertus.Math.Expressions.Models;

public class ParsedExpression(string exp)
{
    public string Expression { get; init; } = exp;
    public List<char> Operations { get; init; } = [];
    public List<string> Expressions { get; init; } = [];

    public bool IsValid =>
        //Operations.Count > 0 &&
        Expressions.Count == Operations.Count + 1;
}
