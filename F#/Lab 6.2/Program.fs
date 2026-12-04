open System

let isPrime n =
    if n <= 1 then
        false
    else
        let rec checkDivisor d =
            if d * d > n then true
            elif n % d = 0 then false
            else checkDivisor (d + 1)

        checkDivisor 2

let printResult n =
    if isPrime n then
        printfn "%d is a Prime number" n
    else
        printfn "%d is NOT a Prime number" n

let testInputs = [ 2; 15; 29; 1 ]
testInputs |> List.iter printResult

printf "\nEnter an integer to check: "
let userInput = int (Console.ReadLine())
printResult userInput
