/// <summary>
using System;

/// LeetCode 11: Container With Most Water
/// Medium Difficulty
/// 
/// Problem: Given an integer array height of length n, find two lines that together with the x-axis
/// form a container such that the container contains the most water. Return the maximum area of water
/// a container can store.
/// 
/// Two Pointer Approach:
/// - Start with the widest container (left = 0, right = n-1)
/// - Calculate area with current pointers
/// - Move the pointer pointing to shorter line inward (trying to find taller line)
/// - Track the maximum area found
/// 
/// Time Complexity: O(n)
/// Space Complexity: O(1)
/// </summary>
public class ContainerWithMostWater
{
    public int MaxArea(int[] height)
    {
        // Initialize two pointers at the ends
        int left = 0;
        int right = height.Length - 1;
        int maxArea = 0;

        // Continue until pointers meet
        while (left < right)
        {
            // Calculate current width
            int width = right - left;

            // Get the minimum height (limiting factor)
            int currentHeight = Math.Min(height[left], height[right]);

            // Calculate area with current configuration
            int currentArea = width * currentHeight;

            // Update maximum area if current is larger
            maxArea = Math.Max(maxArea, currentArea);

            // Move the pointer pointing to the shorter line
            // This is the only way to potentially find a larger area
            if (height[left] < height[right])
            {
                left++;
            }
            else
            {
                right--;
            }
        }

        return maxArea;
    }
}
