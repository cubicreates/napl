open System
open System.IO
open System.Text.Json
open Microsoft.Data.Sqlite

type StudentDoc = {
    Id: int
    Name: string
    Course: string
    Marks: int
}

// ==================== PART 1: RELATIONAL CRUD (SQLite) ====================
let runSqliteCrud () =
    printfn "=== PART 1: Relational Database CRUD Operations (SQLite) ==="
    use conn = new SqliteConnection("Data Source=lab8_2_students.db")
    conn.Open()

    let exec sql =
        use cmd = conn.CreateCommand()
        cmd.CommandText <- sql
        cmd.ExecuteNonQuery() |> ignore

    let printAll label =
        printfn "\n--- %s ---" label
        use cmd = conn.CreateCommand()
        cmd.CommandText <- "SELECT Id, Name, Course, Marks FROM Students ORDER BY Id"
        use reader = cmd.ExecuteReader()
        while reader.Read() do
            printfn "  Id: %d | Name: %-6s | Course: %-12s | Marks: %d"
                (reader.GetInt32(0)) (reader.GetString(1)) (reader.GetString(2)) (reader.GetInt32(3))

    exec "DROP TABLE IF EXISTS Students"
    exec "CREATE TABLE Students (Id INT PRIMARY KEY, Name TEXT, Course TEXT, Marks INT)"

    exec "INSERT INTO Students VALUES (1, 'Adit', 'CSE (FSD)', 88)"
    exec "INSERT INTO Students VALUES (2, 'Priya', 'CSE', 82)"
    exec "INSERT INTO Students VALUES (3, 'Aman', 'IT', 75)"
    printAll "After CREATE"

    exec "UPDATE Students SET Marks = 91, Course = 'Data Science' WHERE Id = 2"
    printAll "After UPDATE (Id=2)"

    exec "DELETE FROM Students WHERE Id = 3"
    printAll "After DELETE (Id=3)"

// ==================== PART 2: NoSQL DOCUMENT CRUD (JSON Store) ====================
let runNoSqlDocumentCrud () =
    printfn "\n=== PART 2: NoSQL Document Store CRUD Operations ==="
    let storePath = "students_nosql.json"

    let saveDocs (docs: StudentDoc list) =
        let opts = JsonSerializerOptions(WriteIndented = true)
        File.WriteAllText(storePath, JsonSerializer.Serialize(docs, opts))

    let loadDocs () : StudentDoc list =
        if File.Exists(storePath) then
            JsonSerializer.Deserialize<StudentDoc list>(File.ReadAllText(storePath))
        else
            []

    let printDocs label docs =
        printfn "\n--- %s ---" label
        docs
        |> List.iter (fun d -> printfn "  { Id: %d, Name: \"%s\", Course: \"%s\", Marks: %d }" d.Id d.Name d.Course d.Marks)

    let initialDocs = [
        { Id = 1; Name = "Adit"; Course = "CSE (FSD)"; Marks = 88 }
        { Id = 2; Name = "Priya"; Course = "CSE"; Marks = 82 }
        { Id = 3; Name = "Aman"; Course = "IT"; Marks = 75 }
    ]
    saveDocs initialDocs
    printDocs "After INSERT" (loadDocs ())

    let updated =
        loadDocs ()
        |> List.map (fun d -> if d.Id = 2 then { d with Course = "Data Science"; Marks = 91 } else d)
    saveDocs updated
    printDocs "After UPDATE (Id=2)" (loadDocs ())

    let remaining = loadDocs () |> List.filter (fun d -> d.Id <> 3)
    saveDocs remaining
    printDocs "After DELETE (Id=3)" (loadDocs ())

runSqliteCrud ()
runNoSqlDocumentCrud ()
