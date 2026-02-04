# Modified Binary Search Pattern

## Overview
Modified Binary Search extends standard binary search to handle variations and edge cases. This pattern is ideal for:
- Searching in rotated or transformed sorted arrays
- Finding boundaries (first/last occurrence)
- Finding elements in special arrangements
- Problems requiring custom comparison logic

## Key Difference from Standard Binary Search
- **Standard BS**: Find exact match in sorted array
- **Modified BS**: Adapt comparison logic for specific problem requirements
- Still maintains O(log n) time complexity
- Requires understanding of array's special property

## Common Modifications
1. **Rotated Array**: One half always sorted
2. **Boundary Search**: Find first/last occurrence
3. **Approximate Search**: Find closest element
4. **Conditional Search**: Search with custom conditions

---

## Solution 1: Search in Rotated Sorted Array (LeetCode 33)

### Problem Statement
Find target in rotated sorted array (or return -1 if not found).

### Key Insight
In a rotated sorted array, **one half is always sorted**.

```
Original: [0,1,2,4,5,6,7]
Rotated:  [4,5,6,7,0,1,2]

At rotation point:
Left half [4,5,6,7] is sorted
Right half [0,1,2] is sorted
```

### Approach (Modified Binary Search)
1. Find middle element
2. Determine which half is sorted
3. Check if target is in sorted half:
   - If yes: search in that half
   - If no: search in other half
4. Repeat until found or search space exhausted

### Algorithm Logic
```
if (nums[left] <= nums[mid]) {
    // Left half is sorted
    if (target in left half range) {
        search left half
    } else {
        search right half
    }
} else {
    // Right half is sorted
    if (target in right half range) {
        search right half
    } else {
        search left half
    }
}
```

### Complexity Analysis
- **Time**: O(log n) - binary search
- **Space**: O(1) - no extra space

### Example
```
nums = [4,5,6,7,0,1,2], target = 0

Step 1: left=0, right=6, mid=3
- nums[3]=7, not target
- nums[0]=4 <= nums[3]=7 (left sorted)
- target=0 not in [4,7]
- Search right: left=4

Step 2: left=4, right=6, mid=5
- nums[5]=1, not target
- nums[4]=0 <= nums[5]=1 (left sorted)
- target=0 in [0,1]
- Search left: right=4

Step 3: left=4, right=4, mid=4
- nums[4]=0 == target
- Return 4
```

---

## Solution 2: Find First and Last Position (LeetCode 34)

### Problem Statement
Find starting and ending position of target in sorted array.

### Key Insight
Use modified binary search twice:
- First search finds **leftmost** occurrence
- Second search finds **rightmost** occurrence

### Approach (Two Modified Searches)

**For First Position:**
```
When target found:
- Store result
- Continue searching LEFT (right = mid - 1)
This finds leftmost
```

**For Last Position:**
```
When target found:
- Store result
- Continue searching RIGHT (left = mid + 1)
This finds rightmost
```

### Complexity Analysis
- **Time**: O(log n) - two binary searches
- **Space**: O(1)

### Example
```
nums = [5,7,7,8,8,10], target = 8

Find First:
- Binary search, when nums[mid]==8, search left
- Result: index 3

Find Last:
- Binary search, when nums[mid]==8, search right
- Result: index 4

Return [3, 4]
```

### Advantages
- O(log n) instead of O(n) linear scan
- Works for any number of duplicates
- More efficient than linear expansion

---

## Common Modified Binary Search Patterns

| Pattern | Modification | Example |
|---------|--------------|---------|
| **Rotated Array** | Check which half sorted | Search Rotated Array |
| **First Occurrence** | Continue left when found | First position |
| **Last Occurrence** | Continue right when found | Last position |
| **Closest Element** | Compare distance | Find closest |
| **Peak Element** | Compare with neighbors | Find peak |
| **Approximate Match** | Find ≤, ≥, < value | Floor/ceiling |

---

## Key Modifications Explained

### 1. Rotated Array Modification
```csharp
if (nums[left] <= nums[mid]) {
    // Left portion is sorted
} else {
    // Right portion is sorted
}
```

### 2. Boundary Search Modification
```csharp
// Find first occurrence
if (nums[mid] == target) {
    result = mid;
    right = mid - 1; // Keep searching left
}

// Find last occurrence
if (nums[mid] == target) {
    result = mid;
    left = mid + 1; // Keep searching right
}
```

### 3. Peak Element Modification
```csharp
if (nums[mid] > nums[mid + 1]) {
    // Peak in left half
    right = mid;
} else {
    // Peak in right half
    left = mid + 1;
}
```

---

## Common Mistakes in Modified BS
❌ Wrong comparison logic for which half is sorted  
❌ Not handling boundaries correctly  
❌ Using wrong direction after finding target  
❌ Off-by-one errors in indices  
❌ Not handling edge cases (empty array, single element)

✓ **Solution**: Trace through examples, verify comparison logic

---

## When to Use Modified Binary Search
✓ Sorted array with special properties  
✓ Finding boundaries in duplicates  
✓ Rotated or transformed arrays  
✓ Finding specific patterns in sorted data  
✓ Need O(log n) solution for sorted data  

## Common Problems
- ✓ Rotated sorted array
- ✓ First/last position of target
- ✓ Peak element
- ✓ Find in rotated array with duplicates
- ✓ Single element in sorted array
- ✓ Search in 2D matrix
- ✓ Find minimum in rotated array
- ✓ Floor/ceiling in sorted array

## Implementation Tips
1. **Understand the Property**: Know what makes array special
2. **Design Comparison**: How does property affect search?
3. **Trace Example**: Walk through with test case
4. **Handle Edge Cases**: Empty array, single element, all same
5. **Verify Boundaries**: left <= right conditions
