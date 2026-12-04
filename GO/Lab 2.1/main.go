package main

import (
	"fmt"
	"lab2_1/mathutil"
	"lab2_1/strutil"
)

func main() {
	fmt.Println("=== String Utilities ===")
	var str string
	fmt.Print("Enter a string: ")
	fmt.Scan(&str)
	fmt.Printf("Original string: %s\n", str)
	fmt.Printf("Reversed string: %s\n", strutil.Reverse(str))
	fmt.Printf("Vowel count    : %d\n\n", strutil.CountVowels(str))

	fmt.Println("=== Math Utilities ===")
	var num, base, exp int
	fmt.Print("Enter a number for Factorial: ")
	fmt.Scan(&num)
	fmt.Printf("Factorial of %d is: %d\n", num, mathutil.Factorial(num))

	fmt.Print("Enter base: ")
	fmt.Scan(&base)
	fmt.Print("Enter exponent: ")
	fmt.Scan(&exp)
	fmt.Printf("%d to the power of %d is: %d\n", base, exp, mathutil.Power(base, exp))
}
