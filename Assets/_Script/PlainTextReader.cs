using System.Collections.Generic;
using UnityEngine;

public static class PlainTextReader
{
    public static List<List<char>> ConvertToList(TextAsset file)
    {
        var lines = TryGetLines(file);
        return lines == null ? null : CreateList(lines);
    }
    
    public static void Print(List<List<char>> contents)
    {
        if (contents == null || contents.Count == 0)
        {
            Debug.LogWarning("Target list is empty or null!");
            return;
        }
        
        var sb = new System.Text.StringBuilder();

        foreach (var row in contents)
        {
            foreach (var ch in row)
            {
                sb.Append('[').Append(ch).Append(']');
            }
            sb.AppendLine();
        }

        Debug.Log(sb.ToString());
    }
    
    private static string[] TryGetLines(TextAsset file)
    {
        if (file == null)
        {
            Debug.LogError("Passed file is null!");
            return null;
        }

        var lines = Sanitise(file);

        if (lines.Length == 0)
        {
            Debug.LogError($"File {file.name} is empty!");
            return null;
        }

        return lines;
    }

    private static string[] Sanitise(TextAsset file)
    => file.text
        .Replace("\r\n", "\n")
        .Replace("\r", "\n")
        .Split("\n", System.StringSplitOptions.RemoveEmptyEntries);

    private static List<List<char>> CreateList(string[] lines)
    {
        var rows = lines.Length;
        var list = new List<List<char>>(rows);
        
        for (var i = 0; i < rows; i++)
        {
            var columns = lines[i].Length;
            var line = new List<char>(columns);
            
            for (var j = 0; j < columns; j++)
            {
                line.Add(lines[i][j]);
            }
            
            list.Add(line);
        }

        return list;
    }
}
