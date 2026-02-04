using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// LeetCode 347: Top K Frequent Elements
/// Medium Difficulty
/// 
/// Problem: Given an integer array nums and an integer k, return the k most frequent elements.
/// You may return the result in any order.
/// 
/// Min-Heap Approach:
/// - Count frequency of each element using HashMap
/// - Maintain a min-heap of size k
/// - For each element:
///   - If heap size < k, add to heap
///   - If frequency > min in heap, remove min and add current
/// - Min-heap ensures we keep k largest elements
/// 
/// Time Complexity: O(n log k) - n elements, each heap operation is log k
/// Space Complexity: O(n + k) - hashmap for counts, heap of size k
/// </summary>
public class TopKFrequentElements
{
    public int[] TopKFrequent(int[] nums, int k)
    {
        // Step 1: Count frequencies of all elements
        var frequencyMap = new Dictionary<int, int>();
        foreach (int num in nums)
        {
            if (frequencyMap.ContainsKey(num))
                frequencyMap[num]++;
            else
                frequencyMap[num] = 1;
        }

        // Step 2: Use min-heap (priority queue) to keep top k frequent elements
        // C# doesn't have built-in min-heap, so we use PriorityQueue
        // We'll use a custom comparer for min-heap by negating frequencies
        var minHeap = new PriorityQueue<int, int>();

        // Add elements to heap, maintaining size k
        foreach (var kvp in frequencyMap)
        {
            int num = kvp.Key;
            int frequency = kvp.Value;

            // If heap has less than k elements, add directly
            if (minHeap.Count < k)
            {
                minHeap.Enqueue(num, frequency);
            }
            // If frequency > min frequency in heap, replace min
            else if (minHeap.Count == k)
            {
                // Peek at the minimum frequency in heap
                // For PriorityQueue in C#, lower priority values are dequeued first
                // So we need to check if new frequency is greater than current min
                minHeap.Enqueue(num, frequency);
                minHeap.Dequeue();
            }
        }

        // Step 3: Extract k elements from heap
        var result = new int[k];
        int index = 0;
        while (minHeap.Count > 0)
        {
            result[index++] = minHeap.Dequeue();
        }

        return result;
    }

    /// <summary>
    /// Alternative approach using SortedDictionary (TreeMap equivalent)
    /// </summary>
    public int[] TopKFrequentAlternative(int[] nums, int k)
    {
        // Count frequencies
        var frequencyMap = new Dictionary<int, int>();
        foreach (int num in nums)
        {
            if (frequencyMap.ContainsKey(num))
                frequencyMap[num]++;
            else
                frequencyMap[num] = 1;
        }

        // Use bucket sort: index = frequency, value = list of numbers with that frequency
        var buckets = new List<int>[nums.Length + 1];
        foreach (var kvp in frequencyMap)
        {
            int num = kvp.Key;
            int frequency = kvp.Value;

            if (buckets[frequency] == null)
                buckets[frequency] = new List<int>();

            buckets[frequency].Add(num);
        }

        // Collect k most frequent from the end (highest frequencies)
        var result = new List<int>();
        for (int i = buckets.Length - 1; i >= 0 && result.Count < k; i--)
        {
            if (buckets[i] != null)
                result.AddRange(buckets[i]);
        }

        return result.Take(k).ToArray();
    }
}
