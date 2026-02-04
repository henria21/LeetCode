# Top K Elements Pattern

## Overview
The Top K Elements pattern identifies and returns the k largest (or k most frequent) elements from a dataset. This pattern is essential for:
- Finding k largest/smallest elements
- Finding k most frequent elements
- Maintaining streaming top K
- Selection problems

## Key Concepts
- **Heap**: Priority queue for efficient top k selection
- **Min-Heap vs Max-Heap**: Min-heap maintains k largest elements
- **Bucket Sort**: Alternative for frequency-based top k
- **QuickSelect**: Alternative for kth largest (O(n) average)

## Algorithms Comparison

| Algorithm | Time | Space | Use Case |
|-----------|------|-------|----------|
| Heap (Min) | O(n log k) | O(k) | Small k, online processing |
| QuickSelect | O(n) avg, O(n²) worst | O(1) | Large k, static data |
| Bucket Sort | O(n + m) | O(n) | Frequency-based top k |
| Sorting | O(n log n) | O(1) | Simple, small data |

---

## Solution 1: Top K Frequent Elements (LeetCode 347)

### Problem Statement
Given array and integer k, return k most frequent elements in any order.

### Approach (Min-Heap with HashMap)
1. Count frequency of each element using HashMap
2. Maintain min-heap of size k with highest frequencies
3. For each element:
   - If heap size < k, add element
   - Else if element frequency > min in heap, replace min
4. Return k elements from heap

### Why Min-Heap for Top K?
- Min-heap's root is the **smallest among k largest**
- When new element should enter, we remove the smallest
- At end, heap contains exactly k largest elements
- Space efficient: O(k) instead of O(n) for sorting all

### Complexity Analysis
- **Time**: O(n log k)
  - Frequency counting: O(n)
  - Heap operations: O(n log k)
- **Space**: O(n + k)
  - HashMap: O(n)
  - Heap: O(k)

### Example
```
nums = [1,1,1,2,2,3]
k = 2

Step 1: Count frequencies
freq = {1: 3, 2: 2, 3: 1}

Step 2: Min-heap of size 2
- Add 1 (freq 3): heap = [1]
- Add 2 (freq 2): heap = [2, 1] (min at top)
- Process 3 (freq 1): 1 < 2 in heap, don't replace

Result: [1, 2] (frequencies: [3, 2])
```

### Alternative: Bucket Sort
- Create buckets where index = frequency
- Collect k elements from highest frequency buckets
- Time: O(n), Space: O(n)

---

## Solution 2: Kth Largest Element in an Array (LeetCode 215)

### Problem Statement
Find kth largest element (not kth distinct, just kth in sorted order).

### Approach 1: Min-Heap
1. Maintain min-heap of size k
2. Process each number:
   - Add to heap
   - If size > k, remove minimum
3. Heap's top is kth largest

### Approach 2: QuickSelect (Better Average)
1. Use partition logic from quicksort
2. Target index = n - k (kth largest is (n-k)th smallest)
3. Recursively select based on partition result
4. Average O(n), worst O(n²) but better in practice

### Comparison
```
Array = [3,2,1,5,6,4], k = 2
Kth largest = 5

Min-Heap approach:
- heap = [4] (size 1)
- heap = [3, 4] (size 2)
- 2 < 3, remove 3: heap = [2, 4]
- 1 < 2, skip: heap = [2, 4]
- 5 > 2, remove 2: heap = [4, 5]
- 6 > 4, remove 4: heap = [5, 6]
- Result: 5 (top of heap)

QuickSelect approach:
- targetIndex = 6 - 2 = 4
- Partition finds element at index 4
- That element is 5
```

### Complexity Analysis

**Min-Heap:**
- Time: O(n log k)
- Space: O(k)

**QuickSelect:**
- Time: O(n) average, O(n²) worst
- Space: O(1)
- Better when k is close to n

### Example
```
Array = [3,2,1,5,6,4], k = 2

QuickSelect execution:
Initial: [3,2,1,5,6,4], targetIndex = 4
Partition with pivot 5:
  → [3,2,1,4,5,6], pivotIndex = 4
  → targetIndex == pivotIndex, return nums[4] = 5
```

---

## When to Use Each Algorithm

### Min-Heap (Top K Elements)
✓ k is small compared to n  
✓ Need to maintain k largest dynamically  
✓ Streaming data  
✓ Memory constraints  

### QuickSelect (Kth Element)
✓ k can be any size  
✓ Looking for single element  
✓ Can tolerate O(n²) worst case  
✓ Average case performance matters  

### Bucket Sort (Frequency)
✓ Frequency-based top k  
✓ Limited range of frequencies  
✓ Need O(n) time guarantee  

---

## Key Insights

1. **Min-Heap for Top K**: By keeping heap size = k with min at top, we efficiently maintain k largest
2. **QuickSelect Efficiency**: Average O(n) makes it better than sorting O(n log n) for most cases
3. **Frequency Counting**: Always a prerequisite for "most frequent" problems
4. **Early Termination**: QuickSelect can terminate early unlike sorting

---

## Common Top K Problems
- ✓ Top K frequent elements/words
- ✓ Kth largest/smallest element
- ✓ Kth missing positive number
- ✓ Top K hot stocks
- ✓ Merge K sorted lists
- ✓ Top K close points

## Implementation Tips
1. **Min-Heap Size**: Keep exactly k elements
2. **Heap Comparison**: Peek before dequeue when possible
3. **Index Calculation**: For kth largest: targetIndex = n - k
4. **Random Pivot**: QuickSelect should randomize pivot for good average case
5. **Frequency Maps**: Use to count before heap operations

## When NOT to Use Top K Pattern
✗ Need all elements sorted  
✗ Finding elements within range  
✗ Duplicate frequency matters  
✗ Very large k relative to n  
