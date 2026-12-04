package main

import "fmt"

// func main()
// {
// 	fmt.Println("Hello, Go!")
// }

// syntax error: unexpected semicolon or newline before {

// func main(){
// 	fmt.println("Hello, Go!")
// }

// undefined: fmt.println (but have Println)

func main() {
	fmt.Println("Hello, Go!")

	var a, b int = 20, 8
	var x, y float64 = 12.5, 2.5

	fmt.Println("---- Integer Arithmetic ----")
	fmt.Println("Addition      :", a+b)
	fmt.Println("Subtraction   :", a-b)
	fmt.Println("Multiplication:", a*b)

	fmt.Println("---- Floating-Point Arithmetic ----")
	fmt.Println("Addition      :", x+y)
	fmt.Println("Subtraction   :", x-y)
	fmt.Println("Multiplication:", x*y)
}
