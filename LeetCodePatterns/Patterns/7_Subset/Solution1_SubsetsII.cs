using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// LeetCode 90: Subsets II
/// Medium Difficulty
/// 
/// Problem: Given an integer array that may contain duplicates, return all possible subsets (the power set).
/// Solution set must not contain duplicate subsets. Return the subsets in any order.
/// 
/// Backtracking Approach:
/// - Sort array first (to group duplicates together)
/// - Use backtracking to build subsets
/// - Skip duplicate elements at the same recursion level
/// 
/// Time Complexity: O(n * 2^n) - generate 2^n subsets, each takes O(n)
/// Space Complexity: O(2^n) - store all subsets
/// </summary>
public class SubsetsII
{
    public IList<IList<int>> SubsetsWithDup(int[] nums)
    {
        var result = new List<IList<int>>();

        // Sort to group duplicates together
        Array.Sort(nums);

        // Start backtracking
        Backtrack(nums, 0, new List<int>(), result);

        return result;
    }

    private void Backtrack(int[] nums, int start, List<int> currentSubset, IList<IList<int>> result)
    {
        // Add current subset to result
        result.Add(new List<int>(currentSubset));

        // Try adding more elements
        for (int i = start; i < nums.Length; i++)
        {
            // Skip duplicate elements at the same recursion level
            // nums[i] == nums[i-1] means we've already explored this element
            if (i > start && nums[i] == nums[i - 1])
                continue;

            // Include nums[i]
            currentSubset.Add(nums[i]);

            // Backtrack with next elements
            Backtrack(nums, i + 1, currentSubset, result);

            // Remove nums[i] to backtrack
            currentSubset.RemoveAt(currentSubset.Count - 1);
        }
    }
}
