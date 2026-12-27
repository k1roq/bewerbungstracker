using System.IO;

public class ObsidianNoteService
{
    public string? ReadNote(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            return null;
        }
        return File.ReadAllText(filePath);
    }

    public bool SaveNote(string filePath, string content)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return false;
        }
        string? folder = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(folder))
        {
            Directory.CreateDirectory(folder);
        }
        File.WriteAllText(filePath, content);
        return true;
    }
}
