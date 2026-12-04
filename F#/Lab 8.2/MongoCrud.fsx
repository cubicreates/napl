#r "nuget: MongoDB.Driver"

open System
open MongoDB.Driver

[<CLIMutable>]
type StudentDoc = {
    Id: int
    Name: string
    Course: string
    Marks: int
}

let client = MongoClient("mongodb://localhost:27017")
let collection = client.GetDatabase("LibraryDB").GetCollection<StudentDoc>("students")

collection.DeleteMany(Builders<StudentDoc>.Filter.Empty) |> ignore

let students = [
    { Id = 1; Name = "Adit"; Course = "CSE (FSD)"; Marks = 88 }
    { Id = 2; Name = "Priya"; Course = "CSE"; Marks = 82 }
    { Id = 3; Name = "Aman"; Course = "IT"; Marks = 75 }
]

collection.InsertMany(students)
printfn "Inserted %d documents into MongoDB." students.Length

collection.UpdateOne(
    Builders<StudentDoc>.Filter.Eq("Id", 2),
    Builders<StudentDoc>.Update.Set("Course", "Data Science").Set("Marks", 91)
) |> ignore

collection.DeleteOne(Builders<StudentDoc>.Filter.Eq("Id", 3)) |> ignore

let remaining = collection.Find(Builders<StudentDoc>.Filter.Empty).ToList()
for doc in remaining do
    printfn "Id: %d | Name: %s | Course: %s | Marks: %d" doc.Id doc.Name doc.Course doc.Marks
