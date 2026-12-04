data class Product(val name: String, val price: Double)

fun main() {
   val list = listOf(
        Product("Pen", 20.0),
        Product("Book", 150.0),
        Product("Bag", 600.0),
        Product("Bottle", 120.0)
    )
    
    val a = list.filter { it.price > 100.0 }.map { it.name }
    println(a)
    
    val b = list.sortedBy { it.price }.map { it.name }
    println(b)
    
    val tot = list.sumOf { it.price }
    val mx = list.maxByOrNull { it.price }
    println(tot)
    println(mx?.name)
    
    val discount = { p: Double -> p * 0.9 }
    val d = list.map { discount(it.price) }
    println(d)

}
