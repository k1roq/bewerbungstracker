using System.IO;
using Microsoft.VisualBasic.FileIO;

public class SyncResult
{
    public int Added { get; set; }
    public int Updated { get; set; }
    public int Skipped { get; set; }
}

public class SheetSyncService
{
    public SyncResult Sync(string csvPath, DatabaseService db)
    {
        var result = new SyncResult();
        if (string.IsNullOrWhiteSpace(csvPath))
        {
            return result;
        }
        if (!File.Exists(csvPath))
        {
            return result;
        }
        using var parser = new TextFieldParser(csvPath, System.Text.Encoding.UTF8)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true
        };
        parser.SetDelimiters(",");
        bool inData = false;
        var existing = db.ShowApplications();
        while (!parser.EndOfData)
        {
            string[]? fields = parser.ReadFields();
            if (fields == null || fields.Length < 8)
                continue;
            if (!inData)
            {
                if (fields[0].Trim() == "Nr.")
                    inData = true;
                continue;
            }
            string dateSent = fields[1].Trim();
            string category = fields[2].Trim();
            string company = fields[3].Trim();
            string city = fields[5].Trim();
            string status = fields[7].Trim();
            if (string.Equals(city, "Keine Angabe", StringComparison.OrdinalIgnoreCase))
            {
                city = "";
            }
            if (string.IsNullOrWhiteSpace(company))
            {
                continue;
            }
            JobApplication? match = existing.FirstOrDefault(a =>
                string.Equals(a.Company, company, StringComparison.OrdinalIgnoreCase));
            if (match == null)
            {
                db.AddApplication(company, category, status, dateSent, city);
                result.Added++;
                existing.Add(new JobApplication { Company = company, Status = status });
            }
            else if (!string.Equals(match.Status, status, StringComparison.OrdinalIgnoreCase))
            {
                db.UpdateStatus(match.Id, status);
                result.Updated++;
            }
            else
            {
                result.Skipped++;
            }
        }
        return result;
    }
}
