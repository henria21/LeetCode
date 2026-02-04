using System;
using System.Collections.Generic;

/// <summary>
/// LeetCode 316: Remove Duplicate Letters
/// Hard Difficulty
/// 
/// Problem: Given a string s, remove duplicate letters such that the result is 
/// the smallest in lexicographic order and contains all distinct characters.
/// You must remove exactly one letter for each duplicate.
/// 
/// Sliding Window / Greedy Stack Approach:
/// - Use a stack to build the result string
/// - Track which characters are in the stack using a HashSet
/// - Track the last occurrence of each character
/// - For each character, if we haven't used it yet:
///   - Remove larger characters from stack if they appear later
///   - Add current character to stack
/// - This maintains lexicographic order while ensuring all unique chars present
/// 
/// Time Complexity: O(n) - single pass through string
/// Space Complexity: O(1) - at most 26 unique lowercase letters
/// </summary>
public class RemoveDuplicateLetters
{
    /// <summary>
    /// Remove duplicate letters maintaining lexicographic order
    /// Example: "bcabc" -> "abc"
    /// </summary>
    public string RemoveDuplicates(string s)
    {
        if (string.IsNullOrEmpty(s))
            return s;

        // Track last occurrence of each character
        Dictionary<char, int> lastOccurrence = new Dictionary<char, int>();
        for (int i = 0; i < s.Length; i++)
        {
            lastOccurrence[s[i]] = i;
        }

        // Track which characters are in the result stack
        HashSet<char> inStack = new HashSet<char>();
        Stack<char> stack = new Stack<char>();

        for (int i = 0; i < s.Length; i++)
        {
            char current = s[i];

            // If character already in result, skip it
            if (inStack.Contains(current))
                continue;

            // Remove larger characters from stack if they appear later
            while (stack.Count > 0 && 
                   stack.Peek() > current && 
                   lastOccurrence[stack.Peek()] > i)
            {
                char removed = stack.Pop();
                inStack.Remove(removed);
            }

            // Add current character
            stack.Push(current);
            inStack.Add(current);
        }

        // Build result from stack
        System.Text.StringBuilder result = new System.Text.StringBuilder();
        foreach (char c in stack)
        {
            result.Insert(0, c);
        }

        return result.ToString();
    }

    /// <summary>
    /// Simpler approach: Remove duplicates keeping first occurrence
    /// Example: "abcab" -> "abc"
    /// </summary>
    public string RemoveDuplicatesSimple(string s)
    {
        if (string.IsNullOrEmpty(s))
            return s;

        HashSet<char> seen = new HashSet<char>();
        System.Text.StringBuilder result = new System.Text.StringBuilder();

        foreach (char c in s)
        {
            // If character not seen before, add it
            if (!seen.Contains(c))
            {
                seen.Add(c);
                result.Append(c);
            }
            // If already seen, skip it (duplicate)
        }

        return result.ToString();
    }

    /// <summary>
    /// Example usage
    /// </summary>
    public static void Main()
    {
        RemoveDuplicateLetters solver = new RemoveDuplicateLetters();

        // Test cases for optimal lexicographic order
        Console.WriteLine(solver.RemoveDuplicates("bcabc"));        // Output: "abc"
        Console.WriteLine(solver.RemoveDuplicates("cbaacabcac"));   // Output: "acab"
        Console.WriteLine(solver.RemoveDuplicates("ecbacba"));      // Output: "eacb"

        // Test cases for simple first occurrence removal
        Console.WriteLine(solver.RemoveDuplicatesSimple("abcab"));  // Output: "abc"
        Console.WriteLine(solver.RemoveDuplicatesSimple("aabbcc")); // Output: "abc"
    }
}
