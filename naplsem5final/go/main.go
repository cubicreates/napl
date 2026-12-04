package main

import "fmt"

func main() {
	var a, b float64
	var op string

	fmt.Print("Enter number 1 : ")
	fmt.Scan(&a)
	fmt.Print("Enter number 2 : ")
	fmt.Scan(&b)
	fmt.Print("Enter operator (+,-,*,/,! [for multiple of 10]) : ")
	fmt.Scan(&op)

	switch op {
	case "+":
		fmt.Printf("%.2f\n", a+b)
	case "-":
		fmt.Printf("%.2f\n", a-b)
	case "*":
		fmt.Printf("%.2f\n", a*b)
	case "/":
		if b == 0 {
			fmt.Println("Cannot divide by 0")
		} else {
			fmt.Printf("%.2f\n", a/b)
		}
	case "!":
		for i := 1; i <= 10; i++ {
			fmt.Printf("%d x %d = %d\n", int(a), i, int(a*float64(i)))
		}
		if int(a)%2 == 0 {
			fmt.Printf("%d is even", int(a))
		}else{
			fmt.Printf("%d is odd", int(a))
		}
	default:
		fmt.Println("Invalid operator")
	}

}
