open System

type Shape() =
    abstract Area: unit -> float
    default _.Area() = 0.0

type Circle(radius: float) =
    inherit Shape()
    override _.Area() = Math.PI * radius * radius

type Rectangle(length: float, width: float) =
    inherit Shape()
    override _.Area() = length * width

let s1: Shape = Shape()
let s2: Shape = Circle(5.0)
let s3: Shape = Rectangle(4.0, 6.0)

printfn "=== F# OOP: Inheritance & Polymorphism ==="
printfn "Base Shape Area : %.2f" (s1.Area())
printfn "Circle Area     : %.2f" (s2.Area())
printfn "Rectangle Area  : %.2f" (s3.Area())

let shapes: Shape list = [ s1; s2; s3 ]
printfn "\nPolymorphic Traversal:"
shapes |> List.iteri (fun i sh -> printfn "  Shape #%d Area -> %.2f" (i + 1) (sh.Area()))
