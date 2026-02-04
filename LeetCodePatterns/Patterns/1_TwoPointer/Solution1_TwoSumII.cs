/// <summary>
/// LeetCode 167: Two Sum II - Input Array Is Sorted
/// Medium Difficulty
/// 
/// Problem: Given a 1-indexed array of integers numbers that is already sorted in non-decreasing order,
/// find two numbers such that they add up to a specific target number.
/// Return the indices of the two numbers (index1 and index2) where 1 <= index1 < index2 <= numbers.length.
/// 
/// Two Pointer Approach:
/// - Initialize left pointer at start and right pointer at end
/// - If sum equals target, return indices
/// - If sum is too small, move left pointer right
/// - If sum is too large, move right pointer left
/// 
/// Time Complexity: O(n)
/// Space Complexity: O(1)
/// </summary>
public class TwoSumII
{
    public int[] TwoSum(int[] numbers, int target)
    {
        // Initialize two pointers at opposite ends
        int left = 0;
        int right = numbers.Length - 1;

        // Continue until the pointers meet
        while (left < right)
        {
            int sum = numbers[left] + numbers[right];

            if (sum == target)
            {
                // Found the target sum, return 1-indexed positions
                return new int[] { left + 1, right + 1 };
            }
            else if (sum < target)
            {
                // Sum is too small, move left pointer to increase sum
                left++;
            }
            else
            {
                // Sum is too large, move right pointer to decrease sum
                right--;
            }
        }

        // Should not reach here if input is valid
        return new int[] { -1, -1 };
    }
}
