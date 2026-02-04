using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// LeetCode 46: Permutations
/// Medium Difficulty
/// 
/// Problem: Given an array of distinct integers, return all possible permutations in any order.
/// 
/// Backtracking Approach:
/// - Use backtracking to build permutations
/// - Track which elements are used with a boolean array or HashSet
/// - At each step, try adding each unused element
/// - When permutation is complete (length == array length), add to result
/// 
/// Time Complexity: O(n! * n) - n! permutations, each takes O(n) to generate
/// Space Complexity: O(n) - recursion depth and used array (not counting output)
/// </summary>
public class Permutations
{
    public IList<IList<int>> Permute(int[] nums)
    {
        var result = new List<IList<int>>();
        var used = new bool[nums.Length];

        // Start backtracking with empty permutation
        Backtrack(nums, new List<int>(), used, result);

        return result;
    }

    private void Backtrack(int[] nums, List<int> currentPermutation, bool[] used, IList<IList<int>> result)
    {
        // Base case: permutation is complete
        if (currentPermutation.Count == nums.Length)
        {
            result.Add(new List<int>(currentPermutation));
            return;
        }

        // Try adding each unused element
        for (int i = 0; i < nums.Length; i++)
        {
            // Skip if element is already used
            if (used[i])
                continue;

            // Include nums[i]
            currentPermutation.Add(nums[i]);
            used[i] = true;

            // Backtrack
            Backtrack(nums, currentPermutation, used, result);

            // Remove nums[i] to backtrack
            currentPermutation.RemoveAt(currentPermutation.Count - 1);
            used[i] = false;
        }
    }

    /// <summary>
    /// Alternative using HashSet instead of boolean array
    /// </summary>
    public IList<IList<int>> PermuteWithSet(int[] nums)
    {
        var result = new List<IList<int>>();
        var used = new HashSet<int>();

        Backtrack(nums, new List<int>(), used, result);

        return result;
    }

    private void Backtrack(int[] nums, List<int> currentPermutation, HashSet<int> used, IList<IList<int>> result)
    {
        // Base case: permutation is complete
        if (currentPermutation.Count == nums.Length)
        {
            result.Add(new List<int>(currentPermutation));
            return;
        }

        // Try adding each unused element
        for (int i = 0; i < nums.Length; i++)
        {
            if (used.Contains(nums[i]))
                continue;

            currentPermutation.Add(nums[i]);
            used.Add(nums[i]);

            Backtrack(nums, currentPermutation, used, result);

            currentPermutation.RemoveAt(currentPermutation.Count - 1);
            used.Remove(nums[i]);
        }
    }
}
