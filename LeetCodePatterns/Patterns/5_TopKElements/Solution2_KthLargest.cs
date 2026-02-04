using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// LeetCode 215: Kth Largest Element in an Array
/// Medium Difficulty
/// 
/// Problem: Given an integer array nums and an integer k, return the kth largest element in the array.
/// Note: kth largest means if array is [3,2,1,5,6,4], then 1st largest is 6, 2nd is 5, etc.
/// 
/// Min-Heap Approach:
/// - Maintain a min-heap of size k
/// - As we process elements, keep only k largest
/// - Min-heap's top is the kth largest element
/// 
/// Time Complexity: O(n log k) - process n elements with log k heap operations
/// Space Complexity: O(k) - heap stores k elements
/// </summary>
public class KthLargestElement
{
    public int FindKthLargest(int[] nums, int k)
    {
        // Use min-heap with size k to keep track of k largest elements
        var minHeap = new PriorityQueue<int, int>();

        // Process each number
        foreach (int num in nums)
        {
            // Add number to heap
            minHeap.Enqueue(num, num);

            // If heap size exceeds k, remove the smallest (min)
            if (minHeap.Count > k)
            {
                minHeap.Dequeue();
            }
        }

        // The top of min-heap is the kth largest element
        // (smallest among the k largest elements)
        return minHeap.Peek();
    }

    /// <summary>
    /// Alternative approach using QuickSelect algorithm
    /// Average case: O(n), Worst case: O(n²)
    /// More efficient in practice than heap approach for average case
    /// </summary>
    public int FindKthLargestQuickSelect(int[] nums, int k)
    {
        // Convert kth largest to kth smallest (from end)
        int targetIndex = nums.Length - k;

        return QuickSelect(nums, 0, nums.Length - 1, targetIndex);
    }

    /// <summary>
    /// QuickSelect helper function
    /// Finds kth smallest element using partition (like quicksort)
    /// </summary>
    private int QuickSelect(int[] nums, int left, int right, int targetIndex)
    {
        // Base case: only one element
        if (left == right)
            return nums[left];

        // Pick a random pivot and partition
        Random random = new Random();
        int pivotIndex = left + random.Next(right - left + 1);

        // Partition and get final pivot position
        pivotIndex = Partition(nums, left, right, pivotIndex);

        // Check where target is relative to pivot
        if (targetIndex == pivotIndex)
            return nums[targetIndex];
        else if (targetIndex < pivotIndex)
            return QuickSelect(nums, left, pivotIndex - 1, targetIndex);
        else
            return QuickSelect(nums, pivotIndex + 1, right, targetIndex);
    }

    /// <summary>
    /// Partition function (Hoare partition scheme)
    /// </summary>
    private int Partition(int[] nums, int left, int right, int pivotIndex)
    {
        int pivot = nums[pivotIndex];

        // Move pivot to end
        (nums[pivotIndex], nums[right]) = (nums[right], nums[pivotIndex]);

        int storeIndex = left;

        // Move all elements smaller than pivot to the left
        for (int i = left; i < right; i++)
        {
            if (nums[i] < pivot)
            {
                (nums[storeIndex], nums[i]) = (nums[i], nums[storeIndex]);
                storeIndex++;
            }
        }

        // Move pivot to its final position
        (nums[right], nums[storeIndex]) = (nums[storeIndex], nums[right]);

        return storeIndex;
    }
}
