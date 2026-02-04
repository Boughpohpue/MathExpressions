using System.Text;

namespace Infertus.Math.Expressions;

public static class CalculationLog
{
    private static readonly List<string> _logged = [];

    public static void Add(string s)
    {
        if (_logged.Contains(s))
            return;

        _logged.Add(s);
    }

    public static string GetContent()
    {
        var sb = new StringBuilder();

        _logged.ForEach(l => sb.AppendLine(l));

        return sb.ToString();
    }
}
