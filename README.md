# A SIMPLE HABBIT LOGGER
A simple C# console application for tracking a habit using **SQLite**.

I created this project primarily as a practice/learning exercise to understand how SQLite databases work with C#, particularly through **ADO.NET** and raw SQL queries.

The idea for the project was inspired by the **Habit Logger project from [The C# Academy](https://www.thecsharpacademy.com/)**. 

## Purpose

The main goal of this project was not to build a robust/good/whatnot habit-tracking application

Instead I wanted to learn how to:

* Create and work with a SQLite database from C#
* Establish database connections using ADO.NET
* Execute SQL commands from C#
* Insert, retrieve, update, and delete database records (CRUD)
* Read data returned from SQL queries
* Work with `SqliteConnection`, `SqliteCommand`, and `SqliteDataReader`
* Use parameterized SQL queries
* Handle user input and validation
* Understand the basic flow of a CRUD application
* Oh, and i also learned how TryParse and TryParseExact works, heh

I think this project set up a good foundation on how C# connects with SQLite servers.

## 🛠️ Technologies Used

* **C#**
* **.NET**
* **SQLite**
* **ADO.NET**
* **Microsoft.Data.Sqlite**
* **SQL**
* **Visual Studio**

`Microsoft.Data.Sqlite` is a lightweight ADO.NET provider for SQLite, allowing C# applications to work with SQLite through familiar ADO.NET concepts such as connections, commands, and data readers.

## 📋 How It Works

When the application starts, it connects to a local SQLite database.

If the required database/table does not exist, it is created automatically.

The application then presents a menu through which the user can interact with their habit records.

The basic flow is:

```text
Start Application
       │
       ▼
Connect to SQLite Database
       │
       ▼
Create Database/Table if necessary
       │
       ▼
     Main Menu
       │
       ├── View Records
       │
       ├── Add Record
       │
       ├── Update Record
       │
       ├── Delete Record
       │
       └── Exit
```

### 1. Database Creation

The application connects to a local SQLite database file.

If the required table does not exist, SQL is used to create it.

The database stores the information needed to keep track of the habit, including an automatically generated ID, date, and quantity.

### 2. Adding a Record

The user can enter a new habit record through the console.

The application collects the required information, validates the input, and then sends an `INSERT` SQL statement to SQLite.

Parameterized SQL is used when passing user-provided values to the database.

### 3. Viewing Records

The application can retrieve existing records from SQLite using a `SELECT` query.

The returned data is read using an ADO.NET data reader and then displayed in the console.

### 4. Updating a Record

Existing records can be modified by selecting their ID and providing the new information.

The application then executes an SQL `UPDATE` statement against the corresponding record.

### 5. Deleting a Record

Records can also be removed by selecting their ID.

The application executes a `DELETE` SQL statement to remove the selected entry from the database.

## Database

The application uses a local SQLite database rather than storing everything in memory.

This was an important part of the learning process because it meant that the data could persist after the application was closed.

The basic database interaction follows this pattern:

```text
C# Application
      │
      ▼
ADO.NET
      │
      ├── Open Connection
      │
      ├── Create SQL Command
      │
      ├── Execute SQL
      │
      └── Read Results
              │
              ▼
           SQLite
```

Instead of using an ORM such as Entity Framework, this project intentionally works with **raw SQL and ADO.NET** so that the underlying database operations are easier to understand.

## CRUD Operations

The project implements the basic **CRUD** pattern:

| Operation | SQL      | Purpose                   |
| --------- | -------- | ------------------------- |
| Create    | `INSERT` | Add a new habit record    |
| Read      | `SELECT` | Retrieve existing records |
| Update    | `UPDATE` | Modify an existing record |
| Delete    | `DELETE` | Remove a record           |

Understanding these four operations was one of the main reasons for building this project.

## What I Learned

The biggest takeaway from this project was understanding that database interaction isn't something that just "happens" when calling a method.

I learned the basic process of:

1. Creating a database connection
2. Opening the connection
3. Creating a SQL command
4. Supplying parameters
5. Executing the command
6. Reading returned data when necessary
7. Closing/disposing database resources

It also gave me practical experience with SQL syntax and helped me understand how C# objects and user input can be translated into database operations.

## Project Scope

This is a **practice/learning project**, so the application is intentionally simple.

The focus was on learning SQLite and ADO.NET rather than building a polished production application with a complex architecture or user interface.

The project can be improved in the future with things such as:

* Better separation of concerns
* More robust validation
* Improved console UI
* More flexible habit tracking
* Additional database features
* Better error handling
* Unit testing


---

**This project is primarily a learning exercise and a record of my progress while learning database programming with C#.**
