using Microsoft.Data.Sqlite;
using System.Globalization;


namespace Habits
{
    class Program
    {
        static string connectionString = @"Data Source = Habit_Tracker.db";
        static void Main(string[] args)
        {


            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var tableCmd = connection.CreateCommand();
                tableCmd.CommandText = $"CREATE TABLE IF NOT EXISTS Habits(" +
                                            $"ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                                            $"Name TEXT NOT NULL," +
                                            $"Date TEXT NOT NULL," +
                                            $"Amount INTEGER NOT NULL" +
                                            $");";

                tableCmd.ExecuteNonQuery();
                connection.Close();
            }

            GetUserInput();
        }

        private static void GetUserInput()
        {
            Console.Clear();
            bool isClosed = false;

            while (!isClosed)
            {
                Console.WriteLine("----------------------------------------------------------------");
                Console.WriteLine("Welcome to the Main menu! What would you like to do?");
                Console.WriteLine("----------------------------------------------------------------");
                Console.WriteLine("1: Input new data");
                Console.WriteLine("2: Update data");
                Console.WriteLine("3: Delete data");
                Console.WriteLine("4: View data");
                Console.WriteLine("Q: Quit");
                Console.WriteLine("----------------------------------------------------------------");


                switch (Console.ReadLine())
                {
                    case "1":
                        Insert();
                        break;
                    case "2":
                        Update();
                        break;
                    case "3":
                        Delete();
                        break;
                    case "4":
                        View();
                        break;
                    case "Q" or "q":
                        Console.WriteLine("Goodbye!");
                        isClosed = true;
                        break;
                    default:
                        Console.WriteLine("Invalid Input. Try again.");
                        break;
                }

            }
        }

        private static void Update()
        {
            Console.Clear();
            View();

            int toUpdate = GetIntegerInput("Please type the ID of the entry you would like to update:");

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();

                    var CheckCmd = connection.CreateCommand();
                    CheckCmd.CommandText = $"SELECT EXISTS(SELECT 1 FROM Habits WHERE ID = {toUpdate})";
                    int checkQuery = Convert.ToInt32(CheckCmd.ExecuteScalar());

                    if (checkQuery == 0)
                    {
                        Console.WriteLine($"No entry found with the specified ID {toUpdate}");
                        connection.Close();
                        Update();
                    }

                    string newName = GetStringInput("Please re-enter the name of your new hobby:");
                    string newDate = GetDateInput("Please enter the new date (DD-MM-YYYY):");
                    int newAmount = GetIntegerInput("Please enter the new amount:");

                    var tableCmd = connection.CreateCommand();
                    tableCmd.CommandText = $"UPDATE Habits SET Name = '{newName}', Date = '{newDate}', Amount = {newAmount} WHERE ID = {toUpdate}";

                    tableCmd.ExecuteNonQuery();
                    connection.Close();
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
        }
        private static void Delete()
        {
            Console.Clear();
            View();
            int deleteId = GetIntegerInput("What is the ID of the row you wanna delete?");

            using(var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                SqliteCommand tableCmd = connection.CreateCommand();
                tableCmd.CommandText = $"DELETE FROM Habits WHERE ID = {deleteId};";

                int deletedRows = tableCmd.ExecuteNonQuery();

                if (deletedRows == 0)
                {
                    Console.WriteLine($"No row was found with the ID: {deleteId}");
                    Delete();
                }
                else
                    Console.WriteLine($"The row with the ID: {deleteId} has been deleted.");

                connection.Close();
            }
        }

        private static void View()
        {
            Console.Clear();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                SqliteCommand tableCmd = connection.CreateCommand();
                tableCmd.CommandText = $"SELECT * FROM Habits;";

                List<MyHabitEntry> myHabits = new List<MyHabitEntry>();
                var reader = tableCmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        myHabits.Add(new MyHabitEntry
                        {
                            ID = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Date = reader.GetString(2),
                            Amount = reader.GetInt32(3)
                        });
                    }
                }
                else 
                    Console.WriteLine("No data was found.");

                connection.Close();

                foreach (var entry in myHabits)
                {
                    Console.WriteLine($"ID: {entry.ID} | Name: {entry.Name} | Date: {entry.Date} | Amount: {entry.Amount}");
                }
                Console.WriteLine("----------------------------------------------------------------");

            }
        }
        private static void Insert()
        {
            string name = GetStringInput("Please enter the name of your habit: ");
            string date = GetDateInput("Please enter the date(DD-MM-YYYY): ");
            int amount = GetIntegerInput("Please enter the amount(in hours & rounded off)");

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var tableCmd = connection.CreateCommand();
                tableCmd.CommandText = $"INSERT INTO Habits(Name, Date, Amount) VALUES('{name}', '{date}', {amount})";
                tableCmd.ExecuteNonQuery();
                connection.Close();
            }
        }

        internal static string GetStringInput(string message)
        {
            Console.WriteLine(message);
            string input = Console.ReadLine();

            if (input == "Q" || input == "q") GetUserInput();

            return input;
        }
        internal static string GetDateInput(string message)
        {
            Console.WriteLine(message);
            string dateInput = Console.ReadLine();

            if (dateInput.ToLower() == "q")
                GetUserInput();

            while(!DateTime.TryParseExact(dateInput, "dd-MM-yyyy", new CultureInfo("en-IN"), DateTimeStyles.None, out DateTime result))
            {
                Console.WriteLine("Invalid date format, please make sure it's in DD-MM-YYYY.");
                dateInput = Console.ReadLine();
            }

            return dateInput;
        }

        internal static int GetIntegerInput(string message)
        {
            Console.WriteLine(message);
            while (true)
            {
                string stringInput = Console.ReadLine();

                if (stringInput == "Q " || stringInput == "q")
                    GetUserInput();

                if (!int.TryParse(stringInput, out int value))
                {
                    Console.WriteLine("Please enter a valid Integer. Or type 'Q' to quit:");
                }

                else 
                    return value;
                
            }
        }
    }

    public class MyHabitEntry
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Date { get; set; }
        public int Amount { get; set; }
    }
}