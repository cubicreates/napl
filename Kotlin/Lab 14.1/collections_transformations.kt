data class StudentRecord(
    val rollNo: Int,
    val name: String,
    val course: String,
    val percentage: Double
)

fun main() {
    println("--- Task 1: Read-Only & Mutable Collections ---")
    val readOnlyList = listOf("Kotlin", "Java", "Python")
    val mutableList = mutableListOf("Kotlin", "Java", "Python")
    mutableList.add("Go")
    mutableList.remove("Java")
    println("Read-only List: $readOnlyList | Contains 'Java': ${readOnlyList.contains("Java")}")
    println("Mutable List  : $mutableList | Element at 1: ${mutableList[1]}")

    val readOnlySet = setOf(10, 20, 30)
    val mutableSet = mutableSetOf(10, 20, 30)
    mutableSet.remove(10)
    mutableSet.add(40)
    println("Read-only Set : $readOnlySet | Contains 20: ${readOnlySet.contains(20)}")
    println("Mutable Set   : $mutableSet")

    val readOnlyMap = mapOf("A" to 100, "B" to 200)
    val mutableMap = mutableMapOf("A" to 100, "B" to 200)
    mutableMap.remove("A")
    mutableMap["C"] = 300
    println("Read-only Map : $readOnlyMap | Value for 'B': ${readOnlyMap["B"]}")
    println("Mutable Map   : $mutableMap")

    println("\n--- Task 2: Functional Transformations ---")
    val numbers = listOf(1, 2, 3, 4, 5, 6)
    val evens = numbers.filter { it % 2 == 0 }
    val scaled = evens.map { it * 10 }
    val sum = scaled.reduce { acc, v -> acc + v }
    println("Original: $numbers")
    println("Filtered (even): $evens")
    println("Mapped (*10)   : $scaled")
    println("Reduced (sum)  : $sum")

    println("\n--- Task 3: Sort Objects & GroupBy ---")
    val students = listOf(
        StudentRecord(101, "Adit", "CSE", 88.5),
        StudentRecord(102, "Aman", "ECE", 75.0),
        StudentRecord(103, "Rohan", "CSE", 92.0),
        StudentRecord(104, "Sneha", "ECE", 81.0)
    )
    val sorted = students.sortedBy { it.percentage }
    println("Sorted by percentage:")
    sorted.forEach { println("  ${it.name} (${it.course}) - ${it.percentage}%") }

    val grouped = students.groupBy({ it.course }, { it.name })
    println("Grouped by course: $grouped")
}
