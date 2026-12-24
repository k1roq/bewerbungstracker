using Microsoft.Data.Sqlite;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void InitDataBase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"CREATE TABLE IF NOT EXISTS Applications(Id INTEGER PRIMARY KEY AUTOINCREMENT,
        Company TEXT NOT NULL, Category TEXT NOT NULL, Status TEXT NOT NULL, DateSent TEXT, City TEXT);";
        command.ExecuteNonQuery();
    }
    public void AddApplication(string company, string category, string status, string dateSent, string city)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"INSERT INTO Applications (Company, Category, Status, DateSent, City) VALUES (@company, @category, @status, @dateSent, @city)";
        command.Parameters.AddWithValue("@company", company);
        command.Parameters.AddWithValue("@category", category);
        command.Parameters.AddWithValue("@status", status);
        command.Parameters.AddWithValue("@dateSent", dateSent);
        command.Parameters.AddWithValue("@city", city);
        command.ExecuteNonQuery();
    }

    public List<JobApplication> ShowApplications()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT Id, Company, Category, Status, DateSent, City FROM Applications;";
        using var reader = command.ExecuteReader();
        return ReadApplications(reader);
    }
    public bool UpdateStatus(int id, string newStatus)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"UPDATE Applications SET Status = @status WHERE Id = @id;";
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@status", newStatus);
        int rows = command.ExecuteNonQuery();
        if(rows == 0)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    public bool DeleteApplication(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"DELETE FROM Applications WHERE Id = @id;";
        command.Parameters.AddWithValue("@id", id); 
        int rows = command.ExecuteNonQuery();
        if(rows == 0)
        {
            return false;
        }
        else
        {
            return true;
        }   
    }
    public List<JobApplication> ShowByCategory(string category)
    {  
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT Id, Company, Category, Status, DateSent, City FROM Applications WHERE Category = @category COLLATE NOCASE;";
        command.Parameters.AddWithValue("@category", category);
        using var reader = command.ExecuteReader();
        return ReadApplications(reader);

    }
    private List<JobApplication> ReadApplications(SqliteDataReader reader)
    {
        var list = new List<JobApplication>();
        while (reader.Read())
        {
            var app = new JobApplication
            {
                Id = reader.GetInt32(0),
                Company = reader.GetString(1),
                Category = reader.GetString(2),
                Status = reader.GetString(3),
                DateSent = reader.IsDBNull(4) ? null : reader.GetString(4),
                City = reader.IsDBNull(5) ? null : reader.GetString(5)
            };
            list.Add(app);
        }
        return list;
    }
    public Dictionary<string, int> ShowStatistic()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT Status, COUNT(*) FROM Applications GROUP BY Status COLLATE NOCASE;";
        using var reader = command.ExecuteReader();
        var stats = new Dictionary<string, int>();

        while (reader.Read())
        {
            string status = reader.GetString(0);
            int statusCount = reader.GetInt32(1);
            stats[status] = statusCount;
        }
        return stats;
    }
    public List<JobApplication> FilterByCity(string city)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT Id, Company, Category, Status, DateSent, City FROM Applications WHERE City = @city COLLATE NOCASE;";
        command.Parameters.AddWithValue("@city", city);
        using var reader = command.ExecuteReader();
        return ReadApplications(reader);
    }
    public List<JobApplication> SearchByCompany(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return new List<JobApplication>();
        }
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        query = query.Trim();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT Id, Company, Category, Status, DateSent, City FROM Applications WHERE Company LIKE @query";
        command.Parameters.AddWithValue("@query", $"%{query}%");
        using var reader = command.ExecuteReader();
        return ReadApplications(reader);
    }
}