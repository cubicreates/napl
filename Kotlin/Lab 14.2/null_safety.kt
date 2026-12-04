fun main() {
    println("--- Scenario 1: Non-Nullable vs Nullable Types ---")
    val name: String = "Adit Ghosh"
    // name = null  // Compile-time error: Null cannot be a value of a non-null type String

    var nickname: String? = "Adit"
    println("Name: $name, Nickname: $nickname")

    nickname = null
    println("Nullable assigned null: $nickname")

    println("\n--- Scenario 2: Safe Call Operator (?.) ---")
    println("Length with safe call: ${nickname?.length}")

    println("\n--- Scenario 3: Elvis Operator (?:) ---")
    val displayName = nickname ?: "Guest"
    println("With Elvis operator: $displayName")

    println("\n--- Scenario 4: Force-Unwrap (!!) with Try-Catch ---")
    try {
        println(nickname!!.length)
    } catch (e: NullPointerException) {
        println("Caught NullPointerException from !! operator")
    }
}
