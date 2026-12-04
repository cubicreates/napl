package strutil

import "strings"

// Reverse returns the rune-reversed copy of s.
func Reverse(s string) string {
	runes := []rune(s)
	for i, j := 0, len(runes)-1; i < j; i, j = i+1, j-1 {
		runes[i], runes[j] = runes[j], runes[i]
	}
	return string(runes)
}

// CountVowels counts the number of ASCII vowels (a, e, i, o, u) in s.
func CountVowels(s string) int {
	count := 0
	for _, ch := range strings.ToLower(s) {
		if strings.ContainsRune("aeiou", ch) {
			count++
		}
	}
	return count
}
