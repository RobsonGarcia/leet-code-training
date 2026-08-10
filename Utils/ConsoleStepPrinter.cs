namespace LeetCode.Utils;

/// <summary>
/// Helpers para exibir, no console, o passo a passo de execução de algoritmos
/// e destacar resultados de forma legível durante os treinos de LeetCode.
/// </summary>
public static class ConsoleStepPrinter
{
    public static void Title(string title)
    {
        var border = new string('=', title.Length + 4);
        WriteColored(border, ConsoleColor.Cyan);
        WriteColored($"  {title}", ConsoleColor.Cyan);
        WriteColored(border, ConsoleColor.Cyan);
        Console.WriteLine();
    }

    public static void Section(string title)
    {
        Console.WriteLine();
        WriteColored($"-- {title} --", ConsoleColor.Yellow);
    }

    public static void Step(int number, string description)
    {
        WriteColored($"[passo {number}] ", ConsoleColor.DarkGray, newLine: false);
        Console.WriteLine(description);
    }

    /// <summary>
    /// Imprime um array de inteiros destacando (opcionalmente) até dois índices,
    /// útil para algoritmos de dois ponteiros (ex.: left/right).
    /// </summary>
    public static void PrintArray(IReadOnlyList<int> values, int? left = null, int? right = null, string? label = null)
    {
        if (!string.IsNullOrWhiteSpace(label))
        {
            Console.Write($"{label}: ");
        }

        Console.Write("[ ");
        for (var i = 0; i < values.Count; i++)
        {
            var isLeft = left.HasValue && i == left.Value;
            var isRight = right.HasValue && i == right.Value;

            if (isLeft || isRight)
            {
                var color = isLeft && isRight ? ConsoleColor.Magenta
                    : isLeft ? ConsoleColor.Green
                    : ConsoleColor.Red;
                WriteColored($"{values[i]}", color, newLine: false);
            }
            else
            {
                Console.Write(values[i]);
            }

            Console.Write(i < values.Count - 1 ? ", " : " ");
        }
        Console.WriteLine("]");
    }

    public static void Result(string label, object value)
    {
        Console.WriteLine();
        WriteColored($">> {label}: {value}", ConsoleColor.Green);
    }

    public static void Divider()
    {
        Console.WriteLine(new string('-', 40));
    }

    private static void WriteColored(string text, ConsoleColor color, bool newLine = true)
    {
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = color;
        if (newLine)
        {
            Console.WriteLine(text);
        }
        else
        {
            Console.Write(text);
        }
        Console.ForegroundColor = previous;
    }
}
