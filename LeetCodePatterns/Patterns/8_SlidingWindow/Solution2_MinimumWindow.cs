using System;
using System.Collections.Generic;

/// <summary>
/// LeetCode 76: Minimum Window Substring
/// Hard/Medium Difficulty
/// 
/// Problem: Given two strings s and t, return the minimum window in s which will contain all 
/// characters in t in any order. If no such window exists, return empty string.
/// 
/// Sliding Window Approach:
/// - Expand right pointer to include characters
/// - Track character frequencies needed vs found
/// - When window contains all characters, try to shrink from left
/// - Track minimum window that satisfies condition
/// 
/// Time Complexity: O(n + m) where n = len(s), m = len(t)
/// Space Complexity: O(m) for character frequency maps
/// </summary>
public class MinimumWindowSubstring
{
    public string MinWindow(string s, string t)
    {
        // Edge case
        if (s.Length < t.Length)
            return "";

        // Map to store required character frequencies
        var needed = new Dictionary<char, int>();
        foreach (char c in t)
        {
            if (needed.ContainsKey(c))
                needed[c]++;
            else
                needed[c] = 1;
        }

        // Map to store current window character frequencies
        var window = new Dictionary<char, int>();

        int left = 0;
        int formed = 0; // Number of unique characters in current window with desired frequency
        int required = needed.Count; // Number of unique characters that need desired frequency

        // (window length, left pointer, right pointer)
        var result = new int[] { int.MaxValue, 0, 0 };

        // Expand window with right pointer
        for (int right = 0; right < s.Length; right++)
        {
            char character = s[right];

            // Add character to current window
            if (window.ContainsKey(character))
                window[character]++;
            else
                window[character] = 1;

            // If frequency of current character matches needed frequency
            if (needed.ContainsKey(character) && window[character] == needed[character])
            {
                formed++;
            }

            // Try to shrink window from left
            while (left <= right && formed == required)
            {
                character = s[left];

                // Update result if current window is smaller
                if (right - left + 1 < result[0])
                {
                    result[0] = right - left + 1;
                    result[1] = left;
                    result[2] = right;
                }

                // Remove character from left of window
                if (window.ContainsKey(character))
                    window[character]--;

                // If frequency drops below needed, we no longer have valid window
                if (needed.ContainsKey(character) && window[character] < needed[character])
                {
                    formed--;
                }

                left++;
            }
        }

        // Return minimum window substring
        if (result[0] == int.MaxValue)
            return "";

        return s.Substring(result[1], result[2] - result[1] + 1);
    }
}
