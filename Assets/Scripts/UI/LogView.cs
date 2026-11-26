using UnityEngine;
using UnityEngine.UI;

public class LogView
{
    readonly Text text;
    readonly int maxLines;

    public LogView(Text text, int maxLines = 12)
    {
        this.text = text;
        this.maxLines = maxLines;
    }

    public void Clear()
    {
        text.text = "";
    }

    public void Add(string message)
    {
        Debug.Log(message);
        var lines = text.text.Split('\n');
        string next = string.IsNullOrEmpty(text.text) ? message : text.text + "\n" + message;
        lines = next.Split('\n');
        if (lines.Length > maxLines)
        {
            next = string.Join("\n", lines, lines.Length - maxLines, maxLines);
        }
        text.text = next;
    }
}
