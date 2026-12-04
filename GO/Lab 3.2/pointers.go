package main

import "fmt"

type Student struct {
	Name string
	Age  int
}

func modifyValue(ptr *int) {
	*ptr = 100
}

func main() {
	value := 42
	ptr := &value

	fmt.Println("=== 1. Pointer Referencing (&) & Dereferencing (*) ===")
	fmt.Printf("Original Value      : %d\n", value)
	fmt.Printf("Address using &     : %p\n", ptr)
	fmt.Printf("Value accessed *ptr : %d\n\n", *ptr)

	fmt.Println("=== 2. Pass-by-Reference via Pointer Parameter ===")
	fmt.Printf("Before modifyValue(): %d\n", value)
	modifyValue(&value)
	fmt.Printf("After modifyValue() : %d\n\n", value)

	fmt.Println("=== 3. Struct Allocation Using new() ===")
	s := new(Student)
	fmt.Printf("Default Student     : Name = %q, Age = %d\n", s.Name, s.Age)
	s.Name = "Adit Ghosh"
	s.Age = 20
	fmt.Printf("Modified Student    : Name = %q, Age = %d\n", s.Name, s.Age)
}
