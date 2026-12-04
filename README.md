# New Age Programming Languages Lab (SEC042)

| Field | Details |
| :--- | :--- |
| **Name** | Adit Ghosh |
| **Roll Number** | 2401350016 |
| **Course** | B.Tech CSE (FSD) |
| **Subject** | SEC042 – New Age Programming Languages Lab |

## Folder Index

| # | Folder | Section | Overview |
| :-: | :--- | :--- | :--- |
| 1 | [`GO/`](GO/) | [GO](#go) | Go labs (`Lab 1.1`–`Lab 4.2`), `Lab 5 - Assessment 1` (Inventory Management Module), unit tests, and design/implementation docs. |
| 2 | [`F#/`](F%23/) | [F#](#f) | F# (.NET `net11.0`) labs (`Lab 6.1`–`Lab 8.2`) on pattern matching, recursion, async workflows, higher-order functions, OOP, and SQLite/NoSQL CRUD, plus `Lab 9 - Assessment 2`. |
| 3 | [`Clojure/`](Clojure/) | [Clojure](#clojure) | Clojure labs (`Lab 10.1`–`Lab 11.2`) on immutable collections, sequence pipelines, Java interop, and exception handling, plus `Lab 12 - Assessment 3`. |
| 4 | [`Kotlin/`](Kotlin/) | [Kotlin](#kotlin) | Kotlin labs (`Lab 13.1`–`Lab 14.2`) covering control flow, functions/lambdas, OOP classes, collections, and null safety, plus `Lab 15 - Assessment 4` (Product Catalogue DSL). |

## File Index & Descriptions

### GO

| # | File Name | Description |
| :-: | :--- | :--- |
| 1 | [`Lab 1.1/main.go`](GO/Lab%201.1/main.go) | Introductory `"Hello, Go!"` program with integer and floating-point arithmetic (`+`, `-`, `*`) and commented brace/case syntax-error notes. |
| 2 | [`Lab 1.2/calculator.go`](GO/Lab%201.2/calculator.go) | Menu-driven console calculator performing arithmetic (`+`, `-`, `*`, `/`) on integers and `float64` values using closures, input validation loops, and division-by-zero checks. |
| 3 | [`Lab 1.3/marks_check.go`](GO/Lab%201.3/marks_check.go) | Demonstrates Go variable declarations, default zero values, reading user marks via `fmt.Scan`, and `if-else` pass/fail evaluation (`>= 33`). |
| 4 | [`Lab 1.4/functions_types.go`](GO/Lab%201.4/functions_types.go) | Demonstrates variadic functions (`sum`, `avg`), multiple return values, and a custom `Celcius` type with a `String()` method and Celsius-to-Fahrenheit conversion. |
| 5 | [`Lab 2.1/go.mod`](GO/Lab%202.1/go.mod) | Go module definition (`module lab2_1`) for Lab 2.1 custom packages. |
| 6 | [`Lab 2.1/strutil/strutil.go`](GO/Lab%202.1/strutil/strutil.go) | Reusable string utility package exporting `Reverse` and `CountVowels`. |
| 7 | [`Lab 2.1/mathutil/mathutil.go`](GO/Lab%202.1/mathutil/mathutil.go) | Reusable math utility package exporting `Factorial` and `Power`. |
| 8 | [`Lab 2.1/main.go`](GO/Lab%202.1/main.go) | Entry point importing `lab2_1/strutil` and `lab2_1/mathutil` to demonstrate custom package reusability. |
| 9 | [`Lab 2.2/collections.go`](GO/Lab%202.2/collections.go) | Experiment 3 on Go collections: fixed-size array demo, student-name slice operations (append, update, bounds-checked index removal), and subject-marks map operations (insert, comma-ok lookup, update, delete). |
| 10 | [`Lab 3.1/person.go`](GO/Lab%203.1/person.go) | Experiment 4 defining a `Person` struct with pointer/value receiver methods `ReadData()` and `PrintDetails()` and computing combined salary. |
| 11 | [`Lab 3.2/pointers.go`](GO/Lab%203.2/pointers.go) | Experiment 5 demonstrating pointer referencing (`&`), dereferencing (`*`), pass-by-reference modification, and struct allocation using `new()`. |
| 12 | [`Lab 4.1/concurrency.go`](GO/Lab%204.1/concurrency.go) | Experiment 6 executing concurrent goroutines for square, cube, and Fibonacci calculations synchronized with `sync.WaitGroup` and collected via a buffered `TaskResult` channel. |
| 13 | [`Lab 4.2/go.mod`](GO/Lab%204.2/go.mod) | Go module file (`module lab4_2`) configuring Lab 4.2 for unit testing. |
| 14 | [`Lab 4.2/errors_demo.go`](GO/Lab%204.2/errors_demo.go) | Implements `Divide`, `SquareRoot`, and `ProcessInput` with custom error handling (`fmt.Errorf`) for division by zero, negative inputs, and blank strings. |
| 15 | [`Lab 4.2/errors_demo_test.go`](GO/Lab%204.2/errors_demo_test.go) | Unit tests using `testing.T` subtests (`t.Run`) to verify valid outputs and error cases for `Divide`, `SquareRoot`, and `ProcessInput`. |
| 16 | [`Lab 4.2/screenshot.png`](GO/Lab%204.2/screenshot.png) | Screenshot showing execution and unit test output for Lab 4.2. |
| 17 | [`Lab 5 - Assessment 1/go.mod`](GO/Lab%205%20-%20Assessment%201/go.mod) | Go module definition (`module assessment1`) for Practical Assignment 1 (Inventory Management Module). |
| 18 | [`Lab 5 - Assessment 1/inventory.go`](GO/Lab%205%20-%20Assessment%201/inventory.go) | Concurrency-safe `Inventory` module (`sync.RWMutex`) defining `Item` and `SummaryStats` structs, sentinel validation errors, CRUD methods (`Add`, `Update`, `Remove`, `Get`, `GetAll`), and channel-based async summary statistics (`ComputeSummaryAsync`). |
| 19 | [`Lab 5 - Assessment 1/main.go`](GO/Lab%205%20-%20Assessment%201/main.go) | Automated demonstration runner showcasing item additions, boundary validation errors, updates, removals, and concurrent summary metrics over a channel. |
| 20 | [`Lab 5 - Assessment 1/inventory_test.go`](GO/Lab%205%20-%20Assessment%201/inventory_test.go) | Unit test suite testing CRUD operations, validation sentinel errors, asynchronous summary channel computation, and concurrent read/write safety. |
| 21 | [`Lab 5 - Assessment 1/screenshot.png`](GO/Lab%205%20-%20Assessment%201/screenshot.png) | Screenshot capturing test verification output for Assessment 1. |
| 22 | [`Lab 5 - Assessment 1/screenshot_run.png`](GO/Lab%205%20-%20Assessment%201/screenshot_run.png) | Screenshot capturing the full console demonstration run of Assessment 1. |
| 23 | [`docs/superpowers/specs/2026-10-23-inventory-management-design.md`](GO/docs/superpowers/specs/2026-10-23-inventory-management-design.md) | Design specification outlining models, sentinel errors, CRUD rules, channel concurrency, and testing strategy for Assessment 1. |
| 24 | [`docs/superpowers/plans/2026-10-23-inventory-management.md`](GO/docs/superpowers/plans/2026-10-23-inventory-management.md) | Task-by-task implementation plan for building and testing the Assessment 1 Inventory Management Module. |

### F#

| # | File Name | Description |
| :-: | :--- | :--- |
| 1 | [`Lab 6.1/Lab6_1.fsproj`](F%23/Lab%206.1/Lab6_1.fsproj) | .NET (`net11.0`) F# console project file for Lab 6.1. |
| 2 | [`Lab 6.1/Program.fs`](F%23/Lab%206.1/Program.fs) | Experiment 9 reading marks for four subjects, computing total and percentage, and classifying division via `match` pattern guards. |
| 3 | [`Lab 6.2/Lab6_2.fsproj`](F%23/Lab%206.2/Lab6_2.fsproj) | .NET (`net11.0`) F# console project file for Lab 6.2. |
| 4 | [`Lab 6.2/Program.fs`](F%23/Lab%206.2/Program.fs) | Functional recursive prime-number checker tested across sample lists and interactive user input. |
| 5 | [`Lab 6.3/Lab6_3.fsproj`](F%23/Lab%206.3/Lab6_3.fsproj) | .NET (`net11.0`) F# console project file for Lab 6.3. |
| 6 | [`Lab 6.3/Program.fs`](F%23/Lab%206.3/Program.fs) | Experiment 10 demonstrating palindrome verification, pattern-matched string transformation, and Regex email validation. |
| 7 | [`Lab 7.1/Lab7_1.fsproj`](F%23/Lab%207.1/Lab7_1.fsproj) | .NET (`net11.0`) F# console project file for Lab 7.1. |
| 8 | [`Lab 7.1/Program.fs`](F%23/Lab%207.1/Program.fs) | Launches simulated asynchronous tasks concurrently with `Async.Sleep` and `Async.Parallel`, logging elapsed execution time via `Stopwatch`. |
| 9 | [`Lab 7.2/Lab7_2.fsproj`](F%23/Lab%207.2/Lab7_2.fsproj) | .NET (`net11.0`) F# console project file for Lab 7.2. |
| 10 | [`Lab 7.2/Program.fs`](F%23/Lab%207.2/Program.fs) | Demonstrates functional list processing using pipe (`\|>`) operators with `List.map` (squaring), `List.filter` (evens), `List.fold` (sum and product), and `List.reduce` (maximum). |
| 11 | [`Lab 8.1/Lab8_1.fsproj`](F%23/Lab%208.1/Lab8_1.fsproj) | .NET (`net11.0`) F# console project file for Lab 8.1. |
| 12 | [`Lab 8.1/Program.fs`](F%23/Lab%208.1/Program.fs) | Experiment 14 demonstrating F# OOP with base `Shape`, derived `Circle` and `Rectangle`, method overriding, and polymorphism. |
| 13 | [`Lab 8.2/Lab8_2.fsproj`](F%23/Lab%208.2/Lab8_2.fsproj) | .NET (`net11.0`) F# project file configured with `Microsoft.Data.Sqlite` for Lab 8.2. |
| 14 | [`Lab 8.2/Program.fs`](F%23/Lab%208.2/Program.fs) | Experiment 15 performing full CRUD operations against SQLite (`Microsoft.Data.Sqlite`) and a NoSQL JSON document store (`System.Text.Json`). |
| 15 | [`Lab 8.2/MongoCrud.fsx`](F%23/Lab%208.2/MongoCrud.fsx) | Standalone F# interactive script (`MongoDB.Driver`) demonstrating equivalent MongoDB CRUD operations. |
| 16 | [`Lab 9 - Assessment 2/AssmntStudentManagement.fsproj`](F%23/Lab%209%20-%20Assessment%202/AssmntStudentManagement.fsproj) | .NET (`net11.0`) F# project file configured with `Microsoft.Data.Sqlite` for the Student Management System assessment. |
| 17 | [`Lab 9 - Assessment 2/Program.fs`](F%23/Lab%209%20-%20Assessment%202/Program.fs) | Menu-driven Student Management System using F# `Student` records, pattern matching, list pipelines (pass/fail status and toppers with marks `>= 75`), and async SQLite CRUD operations. |
| 18 | [`Lab 9 - Assessment 2/student.db`](F%23/Lab%209%20-%20Assessment%202/student.db) | SQLite database file persisting student records (`Id`, `Name`, `Age`, `Marks`) for the F# assessment. |

### Clojure

| # | File Name | Description |
| :-: | :--- | :--- |
| 1 | [`deps.edn`](Clojure/deps.edn) | Root Clojure CLI configuration file (`{:paths ["."]}`) for the `Clojure` directory. |
| 2 | [`Lab 10.1/immutable_collections.clj`](Clojure/Lab%2010.1/immutable_collections.clj) | Experiment 17 demonstrating persistent immutable Lists, Vectors, Maps, and Sets along with core operations (`first`, `rest`, `conj`, `get`, `count`, `assoc`, `dissoc`, `contains?`, `disj`). |
| 3 | [`Lab 10.2/sequence_transformations.clj`](Clojure/Lab%2010.2/sequence_transformations.clj) | Experiment 18 applying `map`, `filter`, `reduce`, `take`, `drop`, and thread-last (`->>`) pipelines across vector and list collections. |
| 4 | [`Lab 11.1/java_interop.clj`](Clojure/Lab%2011.1/java_interop.clj) | Experiment 20 demonstrating Java interoperability: static method calls (`Math/abs`, `Math/sqrt`, `System/currentTimeMillis`), `ArrayList`/`HashMap` mutation, and bidirectional Clojure–Java collection conversion. |
| 5 | [`Lab 11.2/exception_handling.clj`](Clojure/Lab%2011.2/exception_handling.clj) | Experiment 23 demonstrating `try`/`catch`/`finally` exception handling for `ArithmeticException`, `NullPointerException`, and custom structured errors via `ex-info`, `ex-message`, and `ex-data`. |
| 6 | [`Lab 12 - Assessment 3/deps.edn`](Clojure/Lab%2012%20-%20Assessment%203/deps.edn) | Clojure CLI dependency configuration declaring `ring-core`, `ring-jetty-adapter`, and `sqlite-jdbc` for the Clojure assessment. |
| 7 | [`Lab 12 - Assessment 3/data_pipeline.clj`](Clojure/Lab%2012%20-%20Assessment%203/data_pipeline.clj) | Data pipeline and Ring/Jetty HTTP server (`localhost:3000/results`) that filters passing students (`marks >= 40`), computes averages, and persists/reads student records in SQLite via JDBC. |
| 8 | [`Lab 12 - Assessment 3/students.db`](Clojure/Lab%2012%20-%20Assessment%203/students.db) | SQLite database storing processed student records for the Clojure data pipeline assessment. |

### Kotlin

| # | File Name | Description |
| :-: | :--- | :--- |
| 1 | [`Lab 13.1/basics_bonus_digits.kt`](Kotlin/Lab%2013.1/basics_bonus_digits.kt) | Experiment 25 implementing an Employee Bonus Calculator (`when` expression across `IT`, `HR`, `SALES` departments and experience) and an Average-of-Digits calculator using a `while` loop. |
| 2 | [`Lab 13.2/functions_higher_order.kt`](Kotlin/Lab%2013.2/functions_higher_order.kt) | Experiment 26 demonstrating Kotlin functions with default parameters, named arguments (`greetUser`), `vararg` parameters (`printNumbers`), and higher-order functions with trailing lambdas (`applyOperation`). |
| 3 | [`Lab 13.3/student_class.kt`](Kotlin/Lab%2013.3/student_class.kt) | Experiment 27 demonstrating Kotlin OOP using a `Student` class with private properties (`rollNo`, `name`, `course`, `percentage`) and `acceptData()` / `displayData()` methods. |
| 4 | [`Lab 14.1/collections_transformations.kt`](Kotlin/Lab%2014.1/collections_transformations.kt) | Experiment 29 demonstrating read-only and mutable `List`, `Set`, and `Map` collections, `filter`/`map`/`reduce` pipelines, and `sortedBy` + `groupBy` on `StudentRecord` objects. |
| 5 | [`Lab 14.2/null_safety.kt`](Kotlin/Lab%2014.2/null_safety.kt) | Experiment 28 demonstrating Kotlin null safety with `String` vs `String?`, safe calls (`?.`), the Elvis operator (`?:`), and `!!` force-unwrap inside `try-catch`. |
| 6 | [`Lab 15 - Assessment 4/product_catalogue_dsl.kt`](Kotlin/Lab%2015%20-%20Assessment%204/product_catalogue_dsl.kt) | Builds a type-safe Kotlin DSL (`CatalogueBuilder` / `catalogue { ... }`) using `data class Product`, nullable fields with Elvis operator (`?:`), extension functions (`finalPrice()`, `details()`), and collection pipelines (`filter`, `map`, `reduce`, `groupBy`). |
