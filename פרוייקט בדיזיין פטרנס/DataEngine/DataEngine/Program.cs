using DataEngine.Builders;
using DataEngine.Conditions;
using DataEngine.Models;
using DataEngine.Observers;

var notifier = new DataChangeNotifier();
notifier.Subscribe(new LoggerListener());

var db = new Database("MyDatabase", notifier);

var usersTable = new TableBuilder("Users")
    .AddColumn("Name", DataType.String)
    .AddColumn("Age", DataType.Int)
    .AddColumn("IsActive", DataType.Bool)
    .Build();

db.AddTable(usersTable);

Console.WriteLine("=== TABLE CREATED ===");
Console.WriteLine($"Database: {db.Name}");
Console.WriteLine($"Table: {usersTable.Name}");
Console.WriteLine($"Columns: {usersTable.Schema.Columns.Count}");
Console.WriteLine();

var sara = new Row();
sara.SetValue("Name", "Sara");
sara.SetValue("Age", 25);
sara.SetValue("IsActive", true);

var lea = new Row();
lea.SetValue("Name", "Lea");
lea.SetValue("Age", 16);
lea.SetValue("IsActive", true);

var david = new Row();
david.SetValue("Name", "David");
david.SetValue("Age", 30);
david.SetValue("IsActive", false);

Console.WriteLine("=== INSERT ===");

db.Insert("Users", sara);
db.Insert("Users", lea);
db.Insert("Users", david);

Console.WriteLine($"Rows after insert: {usersTable.Rows.Count}");
Console.WriteLine();

Console.WriteLine("=== QUERY: Age > 18 ===");

var adults = db.Query(
    "Users",
    new GreaterThanCondition("Age", 18)
);

foreach (var row in adults)
{
    Console.WriteLine($"{row.GetValue("Name")} - {row.GetValue("Age")}");
}

Console.WriteLine($"Adults found: {adults.Count}");
Console.WriteLine();

Console.WriteLine("=== QUERY: Age > 18 AND IsActive = true ===");

var activeAdults = db.Query(
    "Users",
    new AndCondition(
        new GreaterThanCondition("Age", 18),
        new EqualsCondition("IsActive", true)
    )
);

foreach (var row in activeAdults)
{
    Console.WriteLine($"{row.GetValue("Name")} - active adult");
}

Console.WriteLine($"Active adults found: {activeAdults.Count}");
Console.WriteLine();

Console.WriteLine("=== UPDATE: Lea IsActive = false ===");

var updatedRows = db.Update(
    "Users",
    new EqualsCondition("Name", "Lea"),
    new Dictionary<string, object>
    {
        { "IsActive", false }
    }
);

Console.WriteLine($"Updated rows: {updatedRows.Count}");
Console.WriteLine();

Console.WriteLine("=== DELETE: IsActive = false ===");

var deletedRows = db.Delete(
    "Users",
    new EqualsCondition("IsActive", false)
);

Console.WriteLine($"Deleted rows: {deletedRows.Count}");
Console.WriteLine($"Rows after delete: {usersTable.Rows.Count}");
Console.WriteLine();

Console.WriteLine("=== PROTOTYPE: CLONE TABLE ===");

var clonedTable = usersTable.Clone();

Console.WriteLine($"Original table rows: {usersTable.Rows.Count}");
Console.WriteLine($"Cloned table rows: {clonedTable.Rows.Count}");
Console.WriteLine();

Console.WriteLine("=== DEEP COPY TEST ===");

if (clonedTable.Rows.Count > 0)
{
    clonedTable.RemoveRow(clonedTable.Rows.First());
}

Console.WriteLine($"Original rows after clone change: {usersTable.Rows.Count}");
Console.WriteLine($"Clone rows after remove: {clonedTable.Rows.Count}");
Console.WriteLine();

if (usersTable.Rows.Count != clonedTable.Rows.Count)
{
    Console.WriteLine("Prototype works: clone is independent.");
}
else
{
    Console.WriteLine("Check clone implementation.");
}

Console.WriteLine();
Console.WriteLine("=== DEMO FINISHED ===");