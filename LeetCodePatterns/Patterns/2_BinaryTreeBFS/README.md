# Binary Tree BFS Pattern

## Overview
Binary Tree Breadth-First Search (BFS) traverses the tree level by level using a Queue. This pattern is ideal for:
- Finding values at specific levels
- Level-order traversal problems
- Finding nodes at certain distance from root
- Problems requiring horizontal perspective (left/right views)

## Key Characteristics
- **Data Structure**: Queue (FIFO)
- **Time Complexity**: O(n) - visit each node once
- **Space Complexity**: O(w) - width of tree at its widest level
- **Order**: Process nodes level by level, left to right
- **Ideal for**: Layer-by-layer analysis

## BFS vs DFS
| Aspect | BFS | DFS |
|--------|-----|-----|
| Data Structure | Queue | Stack/Recursion |
| Order | Level by level | Deep first |
| Memory | Can be high for wide trees | Can be high for deep trees |
| Use Case | Level-order, shortest path | Traversal, backtracking |

---

## Solution 1: Binary Tree Level Order Traversal (LeetCode 102)

### Problem Statement
Return level order traversal of binary tree (values at each level in separate lists).

### Approach
1. Create Queue and enqueue root
2. While queue is not empty:
   - Get current level size (number of nodes to process)
   - For each node at this level:
     - Dequeue and add value to current level list
     - Enqueue left child if exists
     - Enqueue right child if exists
   - Add current level list to result

### Why It Works
- Queue ensures we process nodes level by level
- Counting queue size at start of each iteration ensures level separation
- Children added to queue are processed in next iteration (next level)

### Complexity Analysis
- **Time**: O(n) - visit each node exactly once
- **Space**: O(w) - maximum width at any level
  - Worst case (complete binary tree): O(n/2) = O(n)
  - Best case (linear tree): O(1)

### Example
```
Tree:
       1
      / \
     2   3
    / \
   4   5

Execution:
1. Queue: [1], Result: []
   - Process 1: Queue: [2,3], Result: [[1]]

2. Queue: [2,3], Result: [[1]]
   - Process 2,3: Queue: [4,5], Result: [[1],[2,3]]

3. Queue: [4,5], Result: [[1],[2,3]]
   - Process 4,5: Queue: [], Result: [[1],[2,3],[4,5]]
```

---

## Solution 2: Binary Tree Right Side View (LeetCode 199)

### Problem Statement
From the right side of tree, which nodes are visible (one per level)?

### Approach
1. Do level-order BFS traversal
2. For each level, only add the **last node** to result
3. The rightmost node at each level is visible from right side

### Key Insight
- At each level, we need the **rightmost** node
- In BFS, the last node dequeued at each level is the rightmost
- We can identify it using index: `if (i == levelSize - 1)`

### Complexity Analysis
- **Time**: O(n) - visit each node once
- **Space**: O(w) - maximum width at widest level

### Example
```
Tree:
       1
      / \
     2   3
      \   \
       5   4

Level 0: [1] → rightmost is 1 ✓
Level 1: [2, 3] → rightmost is 3 ✓
Level 2: [5, 4] → rightmost is 4 ✓

Result: [1, 3, 4]

Visual from right:
    1         (visible)
   / \
  2   3       (visible)
   \ /
    5 4       (visible)
```

---

## Common BFS Tree Problems
- ✓ Level order traversal (horizontal view)
- ✓ Right/Left side view (perspective views)
- ✓ Zigzag level order traversal
- ✓ Average of level nodes
- ✓ Nodes at distance K from root
- ✓ Maximum value at each level
- ✓ Perfect binary tree next pointers

## Implementation Tips
1. **Level Separation**: Store `levelSize = queue.Count` before processing
2. **Node Children**: Add both left and right children (check for null)
3. **Queue Initialization**: Start with root node
4. **Edge Cases**: Handle null root
5. **Memory**: BFS uses O(width) space, consider for very wide trees

## When to Use BFS for Trees
✓ Need level-by-level processing  
✓ Want horizontal/perspective views  
✓ Finding shortest path in tree  
✓ Problems asking for specific levels  
✓ Level-based relationships  
