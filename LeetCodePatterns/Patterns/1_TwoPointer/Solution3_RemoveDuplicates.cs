using System;
using System.Collections.Generic;

/// <summary>
/// LeetCode 26: Remove Duplicates from Sorted Array
/// Medium Difficulty
/// 
/// Problem: Given an integer array nums sorted in non-decreasing order,
/// remove the duplicates in-place such that each unique element appears only once.
/// Return the number of unique elements.
/// 
/// Two Pointer Approach:
/// - Use left pointer to track position for next unique element
/// - Use right pointer to scan through array
/// - When new unique element found, place it at left position
/// - Return left + 1 (count of unique elements)
/// 
/// Time Complexity: O(n)
/// Space Complexity: O(1)
/// </summary>
public class RemoveDuplicatesFromSortedArray
{
    public int RemoveDuplicates(int[] nums)
    {
        // Left pointer tracks position for next unique element
        int left = 0;

        // Right pointer scans through array
        for (int right = 1; right < nums.Length; right++)
        {
            // When we find a different element
            if (nums[right] != nums[left])
            {
                // Move left pointer to next position
                left++;

                // Place unique element at left position
                nums[left] = nums[right];
            }
            // If nums[right] == nums[left], it's a duplicate, skip it
        }

        // Return count of unique elements (left is 0-indexed, so add 1)
        return left + 1;
    }

    /// <summary>
    /// Alternative iterative approach showing how many duplicates removed
    /// </summary>
    public int RemoveDuplicatesAlternative(int[] nums)
    {
        if (nums.Length == 0)
            return 0;

        int uniqueCount = 1; // First element is always unique

        // Compare each element with previous
        for (int i = 1; i < nums.Length; i++)
        {
            if (nums[i] != nums[i - 1])
            {
                // Place unique element at uniqueCount position
                nums[uniqueCount] = nums[i];
                uniqueCount++;
            }
        }

        return uniqueCount;
    }
}
