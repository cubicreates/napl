open System

printf "Enter marks for Subject 1: "
let subject1 = float (Console.ReadLine())

printf "Enter marks for Subject 2: "
let subject2 = float (Console.ReadLine())

printf "Enter marks for Subject 3: "
let subject3 = float (Console.ReadLine())

printf "Enter marks for Subject 4: "
let subject4 = float (Console.ReadLine())

let total = subject1 + subject2 + subject3 + subject4
let percentage = total / 4.0

let division =
    match percentage with
    | p when p >= 60.0 -> "First Division"
    | p when p >= 50.0 -> "Second Division"
    | p when p >= 40.0 -> "Third Division"
    | _ -> "Fail"

printfn "\nTotal Marks: %.2f / 400" total
printfn "Percentage : %.2f%%" percentage
printfn "Division   : %s" division
