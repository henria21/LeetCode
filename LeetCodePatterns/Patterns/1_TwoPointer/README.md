# Two Pointer Pattern

## Overview
The Two Pointer technique uses two pointers to traverse an array or linked list simultaneously. This pattern is effective when:
- Array is sorted
- You need to find a pair of elements satisfying a condition
- You need to partition the array
- Avoiding nested loops (O(n²) to O(n))

## Key Characteristics
- **Time Complexity**: Usually O(n)
- **Space Complexity**: Usually O(1)
- Works best with sorted or partially sorted data
- Eliminates need for nested loops in many scenarios

---

## Solution 1: Two Sum II - Input Array Is Sorted (LeetCode 167)

### Problem Statement
Given a 1-indexed sorted array, find two numbers that add up to a target.

### Approach
1. Place left pointer at start (index 0)
2. Place right pointer at end (index n-1)
3. Calculate sum of elements at both pointers
4. If sum equals target → found answer
5. If sum < target → move left pointer right (to increase sum)
6. If sum > target → move right pointer left (to decrease sum)

### Why It Works
Since the array is sorted:
- Moving left pointer right increases the sum
- Moving right pointer left decreases the sum
- We converge toward the target efficiently

### Complexity Analysis
- **Time**: O(n) - each element visited at most once
- **Space**: O(1) - only using pointers

### Example
```
numbers = [2,7,11,15], target = 9
[2,7,11,15]
 L         R
2+15=17 > 9, move R left

[2,7,11,15]
 L      R
2+11=13 > 9, move R left

[2,7,11,15]
 L   R
2+7=9 == 9, return [1,2]
```

---

## Solution 2: Container With Most Water (LeetCode 11)

### Problem Statement
Given height array, find two lines that form a container with maximum water capacity.

### Approach
1. Start with the widest container (left = 0, right = n-1)
2. Calculate area = width × min(height[left], height[right])
3. Track maximum area
4. Move the pointer with shorter height inward
5. Repeat until pointers meet

### Why This Works
- The limiting factor is always the shorter line
- To get larger area, we need taller lines
- Moving the pointer pointing to taller line inward only decreases area
- Moving the pointer pointing to shorter line might find a taller line
- So we always move the shorter pointer

### Complexity Analysis
- **Time**: O(n) - each element visited at most once
- **Space**: O(1) - only using pointers

### Example
```
height = [1,8,6,2,5,4,8,3,7]
Area = 8 × min(1,7) = 8 × 1 = 8

[1,8,6,2,5,4,8,3,7]
 L               R
width=8, min_height=1, area=8

Move L (shorter), now at 8
[1,8,6,2,5,4,8,3,7]
   L             R
width=7, min_height=7, area=49 (new max)

Continue this process...
```

---

## Solution 3: Remove Duplicates from Sorted Array (LeetCode 26)

### Problem Statement
Remove duplicates from sorted array in-place, return count of unique elements.

### Approach (Two Pointers)
1. Use left pointer to track position for next unique element
2. Use right pointer to scan through array
3. When new element found (nums[right] != nums[left]):
   - Increment left pointer
   - Place unique element at left position
4. Return left + 1 (count of unique elements)

### Key Insight
- Array is sorted, so duplicates are consecutive
- Modify array in-place without extra space
- Left pointer trails behind right pointer

### Complexity Analysis
- **Time**: O(n) - single pass with right pointer
- **Space**: O(1) - only two pointers

### Example
```
Input: [1,1,2,2,2,3]
left=0, right=1: nums[1]=1 == nums[0]=1, skip
left=0, right=2: nums[2]=2 != nums[0]=1
  left=1, nums[1]=2
left=1, right=3: nums[3]=2 == nums[1]=2, skip
left=1, right=4: nums[4]=2 == nums[1]=2, skip
left=1, right=5: nums[5]=3 != nums[1]=2
  left=2, nums[2]=3
Return: 3, array becomes [1,2,3,...]
```

---

## Solution 4: Remove Nth Node From End of List (LeetCode 19)

### Problem Statement
Remove nth node from end of linked list, return modified head.

### Approach (Fast & Slow Pointers)
1. Create dummy node pointing to head (handles removing first node edge case)
2. Create fast and slow pointers both starting at dummy
3. Move fast pointer n+1 steps ahead
4. Move both pointers until fast reaches end
5. Slow pointer will be at node before target
6. Remove target: slow.next = slow.next.next

### Why This Works
- Gap of n nodes between pointers
- When fast reaches end, slow is before target
- Dummy node safely handles all cases

### Complexity Analysis
- **Time**: O(L) - length of list
- **Space**: O(1) - only two pointers

### Example
```
List: 1->2->3->4->5, n=2
dummy->1->2->3->4->5

Step 1: Move fast n+1=3 steps
fast: 3, slow: dummy

Step 2: Move both until fast is null
fast: null, slow: 3

Step 3: Remove
3.next = 3.next.next (5)

Result: 1->2->3->5
```

---

## Solution 5: Course Schedule with Route Mapping (Extended LeetCode 207)

### Problem Statement
Detect course cycles AND map start→end paths for each dependency chain. Print complete routes.

### Approach (Topological Sort + Path Tracking)
1. Build graph with prerequisite tracking
2. Use Kahn's algorithm to detect cycles
3. For each course, find complete dependency path using DFS
4. Create route objects: Start Course → End Course with full path
5. Print formatted route maps

### Key Features
- **Cycle Detection**: Returns false if cycle found
- **Path Mapping**: Each course knows its full prerequisite chain
- **Route Objects**: Contain start, end, and complete path
- **Formatted Output**: Pretty print all dependency routes

### Complexity Analysis
- **Time**: O(V + E + paths) - topo sort + DFS for paths
- **Space**: O(V + E + output)

### Example Output
```
numCourses = 4
prerequisites = [[1,0], [2,0], [3,1], [3,2]]

COURSE DEPENDENCY ROUTES
Total routes: 2

0 -> 1: 0 -> 1
0 -> 3: 0 -> 1 -> 3

SUMMARY
Courses can be completed: YES
Total dependency chains: 2
```

---

## When to Use Two Pointer Pattern
✓ Finding pairs with specific sum  
✓ Partitioning arrays (like in quicksort)  
✓ Detecting cycles in linked lists  
✓ Removing duplicates in-place  
✓ Comparing from both ends  
✓ Minimizing/maximizing with constraints  
✓ Finding nth element from end  
✓ Mapping routes in linked structures  

## Common Variants
- **Same direction pointers**: Both move forward (useful for cycles, slow/fast)
- **Opposite direction pointers**: One starts at beginning, one at end (useful for pairs)
- **Sliding window with two pointers**: Special case for contiguous subarrays
- **Gap pointers**: Fixed gap between pointers (useful for nth element problems)
- **Path tracking**: Combine with graph algorithms for route mapping
