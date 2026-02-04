using System;

/// <summary>
/// LeetCode 33: Search in Rotated Sorted Array
/// Medium Difficulty
/// 
/// Problem: Given a rotated sorted array and a target value, return the index if target is found, else return -1.
/// Example: [4,5,6,7,0,1,2] is rotated version of [0,1,2,4,5,6,7]
/// 
/// Modified Binary Search:
/// - In rotated array, one half is always sorted
/// - Check if target is in sorted half
/// - If yes, search in that half; else search in other half
/// - This eliminates half of search space each iteration
/// 
/// Time Complexity: O(log n)
/// Space Complexity: O(1)
/// </summary>
public class SearchInRotatedSortedArray
{
    public int Search(int[] nums, int target)
    {
        int left = 0;
        int right = nums.Length - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            // Found target
            if (nums[mid] == target)
                return mid;

            // Determine which half is sorted
            if (nums[left] <= nums[mid])
            {
                // Left half is sorted
                // Check if target is in sorted left half
                if (nums[left] <= target && target < nums[mid])
                {
                    // Target is in left half
                    right = mid - 1;
                }
                else
                {
                    // Target is in right half
                    left = mid + 1;
                }
            }
            else
            {
                // Right half is sorted
                // Check if target is in sorted right half
                if (nums[mid] < target && target <= nums[right])
                {
                    // Target is in right half
                    left = mid + 1;
                }
                else
                {
                    // Target is in left half
                    right = mid - 1;
                }
            }
        }

        // Target not found
        return -1;
    }

    /// <summary>
    /// Helper to understand rotation point
    /// </summary>
    public int FindRotationPoint(int[] nums)
    {
        // The rotation point is where smaller element appears after larger
        int left = 0;
        int right = nums.Length - 1;

        while (left < right)
        {
            int mid = left + (right - left) / 2;

            // If mid > right, rotation point is in right half
            if (nums[mid] > nums[right])
            {
                left = mid + 1;
            }
            // If mid <= right, rotation point is in left half (including mid)
            else
            {
                right = mid;
            }
        }

        return left; // Index of smallest element (rotation point)
    }
}
