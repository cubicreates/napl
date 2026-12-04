open System
open System.Text.RegularExpressions

let checkPalindrome (str: string) =
    let reversed = new string(str.ToCharArray() |> Array.rev)

    match str.ToLower() = reversed.ToLower() with
    | true -> printfn "\"%s\" -> Reversed: \"%s\" -> Palindrome" str reversed
    | false -> printfn "\"%s\" -> Reversed: \"%s\" -> Not a Palindrome" str reversed

let transformString (str: string) =
    let isAlpha = str.Length > 0 && (str |> Seq.forall Char.IsLetter)
    let isNumeric = str.Length > 0 && (str |> Seq.forall Char.IsDigit)

    match (isAlpha, isNumeric) with
    | (true, false) -> str.ToUpper()
    | (false, true) -> string (int str * 2)
    | _ -> str

let validateEmail (email: string) =
    let pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"

    match Regex.IsMatch(email, pattern) with
    | true -> printfn "\"%s\" -> Valid Email" email
    | false -> printfn "\"%s\" -> Invalid Email" email

printfn "=== Task 1: Palindrome Check ==="
[ "madam"; "racecar"; "hello" ] |> List.iter checkPalindrome

printfn "\n=== Task 2: String Transformation ==="
[ "hello"; "25"; "abc123" ]
|> List.iter (fun s -> printfn "Input: \"%s\" -> Output: \"%s\"" s (transformString s))

printfn "\n=== Task 3: Email Validation ==="
[ "adit.ghosh@krmu.edu.in"; "student@example.com"; "invalid-email-address" ]
|> List.iter validateEmail
