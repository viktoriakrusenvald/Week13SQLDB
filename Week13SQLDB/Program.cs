using Microsoft.Data.Sqlite;

ReadData(CreateConnection());
//AddCustomer(CreateConnection());
RemoveCustomer(CreateConnection());


static SqliteConnection CreateConnection()
{
    var connection = new SqliteConnection("Data Source=mydb.db;Foreign Keys=False");

    try
    {
        connection.Open();
        Console.WriteLine("Connection established");
    }
    catch (Exception ex)
    {
        Console.WriteLine("DB connection failed" + ex.Message);
    }

    return connection;
}

static void ReadData(SqliteConnection myConnection)
{

    SqliteDataReader read;
    SqliteCommand command;

    command = myConnection.CreateCommand();
    command.CommandText = "SELECT * FROM customer";

    read = command.ExecuteReader();

    while (read.Read())
    {
        string fName = read.GetString(0);
        string lName = read.GetString(1);
        string dob = read.GetString(2);

        Console.WriteLine($"Full name: {fName} {lName}; DoB: {dob}");
    }

    myConnection.Close();
}



static void AddCustomer(SqliteConnection myConnection)
{
    SqliteCommand command;

    string fName = "Harry";
    string lName = "Potter";
    string dob = "07-31-1980";

    command = myConnection.CreateCommand();
    command.CommandText = $"INSERT INTO customer(firstName, lastName, dateOfBirth) VALUES('{fName}', '{lName}', '{dob}')";

    int rowInserted = command.ExecuteNonQuery();

    Console.Clear();
    Console.WriteLine($"Rows inserted: {rowInserted}");

    ReadData(myConnection);

    myConnection.Close();
}





static void RemoveCustomer(SqliteConnection myConnection)
{
    SqliteCommand command;

    string idToDelete = "9";

    command = myConnection.CreateCommand();
    command.CommandText = $"DELETE FROM customer WHERE rowid = {idToDelete}";

    int rowsDeleted = command.ExecuteNonQuery();

    Console.Clear();
    Console.WriteLine($"Rows deleted: {rowsDeleted}");

    ReadData(myConnection);
}