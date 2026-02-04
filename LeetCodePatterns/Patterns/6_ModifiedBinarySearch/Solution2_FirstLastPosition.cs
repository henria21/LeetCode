using System;

/// <summary>
/// LeetCode 34: Find First and Last Position of Element in Sorted Array
/// Medium Difficulty
/// 
/// Problem: Given a sorted array and a target value, find the starting and ending position of target.
/// If target is not found, return [-1, -1].
/// Example: [5,7,7,8,8,10], target=8 → [3,4]
/// 
/// Modified Binary Search (Two Searches):
/// - First binary search to find leftmost position
/// - Second binary search to find rightmost position
/// - Each search is modified to find boundary rather than exact match
/// 
/// Time Complexity: O(log n)
/// Space Complexity: O(1)
/// </summary>
public class FirstAndLastPosition
{
    public int[] SearchRange(int[] nums, int target)
    {
        if (nums.Length == 0)
            return new int[] { -1, -1 };

        // Find leftmost position of target
        int leftmost = FindFirstPosition(nums, target);

        // If target not found, return [-1, -1]
        if (leftmost == -1)
            return new int[] { -1, -1 };

        // Find rightmost position of target
        int rightmost = FindLastPosition(nums, target);

        return new int[] { leftmost, rightmost };
    }

    /// <summary>
    /// Modified binary search to find first (leftmost) occurrence
    /// </summary>
    private int FindFirstPosition(int[] nums, int target)
    {
        int left = 0;
        int right = nums.Length - 1;
        int result = -1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (nums[mid] == target)
            {
                result = mid; // Store this position
                right = mid - 1; // Continue searching left for earlier occurrence
            }
            else if (nums[mid] < target)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return result;
    }

    /// <summary>
    /// Modified binary search to find last (rightmost) occurrence
    /// </summary>
    private int FindLastPosition(int[] nums, int target)
    {
        int left = 0;
        int right = nums.Length - 1;
        int result = -1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (nums[mid] == target)
            {
                result = mid; // Store this position
                left = mid + 1; // Continue searching right for later occurrence
            }
            else if (nums[mid] < target)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return result;
    }

    /// <summary>
    /// Alternative: Combined approach finding both boundaries
    /// </summary>
    public int[] SearchRangeOptimized(int[] nums, int target)
    {
        if (nums.Length == 0)
            return new int[] { -1, -1 };

        // Find any occurrence of target
        int index = BinarySearch(nums, target);

        if (index == -1)
            return new int[] { -1, -1 };

        // Expand left to find first position
        int left = index;
        while (left > 0 && nums[left - 1] == target)
            left--;

        // Expand right to find last position
        int right = index;
        while (right < nums.Length - 1 && nums[right + 1] == target)
            right++;

        return new int[] { left, right };
    }

    private int BinarySearch(int[] nums, int target)
    {
        int left = 0;
        int right = nums.Length - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (nums[mid] == target)
                return mid;
            else if (nums[mid] < target)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return -1;
    }
}
