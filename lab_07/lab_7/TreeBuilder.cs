using System;
using System.Collections.Generic;

public static class TreeBuilder
{
    private const string BeginPrefix = "BEGIN ";
    private const string EndMarker = "END";

    public static string Build(string[] lines)
    {
        if (lines.Length == 0 || string.IsNullOrWhiteSpace(lines[0]))
        {
            throw new FormatException("Не указан корневой каталог.");
        }

        int lineIndex = 1;
        List<string> tree = new List<string> { lines[0].Trim() };
        tree.AddRange(ReadTree(lines, ref lineIndex, 0));

        return string.Join(Environment.NewLine, tree);
    }

    private static List<string> ReadTree(string[] lines, ref int lineIndex, int depth)
    {
        List<string> tree = new List<string>();
        SkipEmptyLines(lines, ref lineIndex);

        while (lineIndex < lines.Length)
        {
            string line = lines[lineIndex].Trim();
            lineIndex++;

            if (line == EndMarker)
            {
                if (depth == 0)
                {
                    throw new FormatException($"Лишний END в строке {lineIndex}.");
                }

                return tree;
            }

            if (!line.StartsWith(BeginPrefix, StringComparison.Ordinal))
            {
                throw new FormatException($"Некорректная строка {lineIndex}: {line}");
            }

            string name = line.Substring(BeginPrefix.Length).Trim();
            List<string> children = ReadTree(lines, ref lineIndex, depth + 1);
            SkipEmptyLines(lines, ref lineIndex);

            bool isLast = lineIndex == lines.Length || lines[lineIndex].Trim() == EndMarker;
            AddBranch(tree, name, children, isLast);
        }

        if (depth > 0)
        {
            throw new FormatException("Отсутствует END для вложенного каталога.");
        }

        return tree;
    }

    private static void SkipEmptyLines(string[] lines, ref int lineIndex)
    {
        while (lineIndex < lines.Length && string.IsNullOrWhiteSpace(lines[lineIndex]))
        {
            lineIndex++;
        }
    }

    private static void AddBranch(List<string> tree, string name, List<string> children, bool isLast)
    {
        tree.Add((isLast ? "└─" : "├─") + name);
        string indent = isLast ? "  " : "│ ";

        foreach (string child in children)
        {
            tree.Add(indent + child);
        }
    }
}
