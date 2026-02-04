using Infertus.Math.Expressions.Enums;

namespace Infertus.Math.Expressions.Extensions;

public static class OperationExtensions
{
    public static string ToString(this Operation operation) =>
        new ([(char)operation]);

    public static OperationPriority GetPriority(this Operation operation) =>
        operation switch
        {
            Operation.Add => OperationPriority.Additive,
            Operation.Sub => OperationPriority.Additive,
            Operation.Mul => OperationPriority.Multiplicative,
            Operation.Div => OperationPriority.Multiplicative,
            Operation.Pow => OperationPriority.Exponential,
            _ => OperationPriority.None
        };
    
    public static Operation ToOperation(this char c)
    {
        try
        {
            return (Operation)c;
        }
        catch
        {
            return Operation.None;
        }
    }
}
