using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// LeetCode 3: Longest Substring Without Repeating Characters
/// Medium Difficulty
/// 
/// Problem: Given a string, find the length of the longest substring without repeating characters.
/// Example: "abcabcbb" → 3 (substring "abc")
/// 
/// Sliding Window Approach:
/// - Use two pointers (left, right) to define window
/// - Expand right pointer to include new characters
/// - Track character positions in HashMap
/// - If duplicate found, shrink window from left
/// 
/// Time Complexity: O(n) - each character visited at most twice
/// Space Complexity: O(min(n, m)) - HashMap size (m = alphabet size)
/// </summary>
public class LongestSubstringWithoutRepeating
{
    public int LengthOfLongestSubstring(string s)
    {
        // Character to index mapping
        var charIndexMap = new Dictionary<char, int>();
        int maxLength = 0;
        int left = 0; // Left pointer of sliding window

        // Expand window with right pointer
        for (int right = 0; right < s.Length; right++)
        {
            char currentChar = s[right];

            // If character exists in current window
            if (charIndexMap.ContainsKey(currentChar) && charIndexMap[currentChar] >= left)
            {
                // Move left pointer to skip the duplicate
                // Move just after the previous occurrence
                left = charIndexMap[currentChar] + 1;
            }

            // Update character's latest position
            charIndexMap[currentChar] = right;

            // Update max length
            int currentLength = right - left + 1;
            maxLength = Math.Max(maxLength, currentLength);
        }

        return maxLength;
    }

    /// <summary>
    /// Alternative using HashSet (simpler but slightly less efficient)
    /// </summary>
    public int LengthOfLongestSubstringHashSet(string s)
    {
        var charSet = new HashSet<char>();
        int maxLength = 0;
        int left = 0;

        for (int right = 0; right < s.Length; right++)
        {
            // Shrink window from left while duplicate exists
            while (charSet.Contains(s[right]))
            {
                charSet.Remove(s[left]);
                left++;
            }

            // Add current character
            charSet.Add(s[right]);

            // Update max length
            maxLength = Math.Max(maxLength, right - left + 1);
        }

        return maxLength;
    }
}
