var db = new DatabaseService("Data Source=bewerbungen.db");
db.InitDataBase();

void PrintApplications(List<JobApplication> apps)
{
    if (apps.Count == 0)
    {
        Console.WriteLine("No applications found.");
        return;
    }

    foreach (var app in apps)
    {
        Console.WriteLine($"[{app.Id}] [{app.Company}] [{app.Category}] [{app.Status}] [{app.DateSent ?? "—"}] [{app.City ?? "—"}]");
    }
}

while (true)
{
    Console.WriteLine("\n0: Exit | 1: Show all | 2: Add | 3: Update Status | 4: Delete | 5: Filter by Category | 6: Statistics | 7: Filter by City | 8: Search by Company");
    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "0":
            return;

        case "1":
            PrintApplications(db.ShowApplications());
            break;

        case "2":
            Console.Write("Company: ");
            string company = Console.ReadLine() ?? "";
            Console.Write("Category: ");
            string category = Console.ReadLine() ?? "";
            Console.Write("Status: ");
            string status = Console.ReadLine() ?? "";
            Console.Write("Date sent: ");
            string dateSent = Console.ReadLine() ?? "";
            Console.Write("City: ");
            string city = Console.ReadLine() ?? "";
            db.AddApplication(company, category, status, dateSent, city);
            Console.WriteLine("Application added.");
            break;

        case "3":
            Console.Write("Application ID: ");
            if (int.TryParse(Console.ReadLine(), out int updateId))
            {
                Console.Write("New status: ");
                string newStatus = Console.ReadLine() ?? "";
                bool updated = db.UpdateStatus(updateId, newStatus);
                Console.WriteLine(updated ? "Status was successfully updated." : "Application ID is not valid.");
            }
            else
            {
                Console.WriteLine("ID should be a number.");
            }
            break;

        case "4":
            Console.Write("Application ID: ");
            if (int.TryParse(Console.ReadLine(), out int deleteId))
            {
                bool deleted = db.DeleteApplication(deleteId);
                Console.WriteLine(deleted ? "Application was successfully deleted." : "Application ID is not valid.");
            }
            else
            {
                Console.WriteLine("ID should be a number.");
            }
            break;

        case "5":
            Console.Write("Category: ");
            string filterCategory = Console.ReadLine() ?? "";
            PrintApplications(db.ShowByCategory(filterCategory));
            break;

        case "6":
            var stats = db.ShowStatistic();
            if (stats.Count == 0)
            {
                Console.WriteLine("No applications found.");
            }
            else
            {
                int total = 0;
                foreach (var item in stats)
                {
                    total += item.Value;
                    Console.WriteLine($"[{item.Key}] [{item.Value}]");
                }
                Console.WriteLine($"Total: {total}");
            }
            break;

        case "7":
            Console.Write("City: ");
            string filterCity = Console.ReadLine() ?? "";
            PrintApplications(db.FilterByCity(filterCity));
            break;

        case "8":
            Console.Write("Company search query: ");
            string query = Console.ReadLine() ?? "";
            PrintApplications(db.SearchByCompany(query));
            break;

        default:
            Console.WriteLine("Choice should be from 0 to 8.");
            break;
    }
}