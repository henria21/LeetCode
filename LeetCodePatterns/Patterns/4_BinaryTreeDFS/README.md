# Binary Tree DFS Pattern

## Overview
Binary Tree Depth-First Search (DFS) explores the tree by going as deep as possible along each branch before backtracking. This pattern is ideal for:
- Calculating tree properties (depth, height, diameter)
- Validating tree properties (BST, balanced)
- Path-related problems
- Tree reconstruction
- Finding specific values/paths

## Key Characteristics
- **Data Structure**: Stack (recursion or explicit stack)
- **Time Complexity**: O(n) - visit each node once
- **Space Complexity**: O(h) - height of tree (recursion stack)
- **Order**: Depends on traversal type (in-order, pre-order, post-order)
- **Ideal for**: Deep analysis, property validation

## DFS Traversal Types

### 1. Pre-order (Root → Left → Right)
```
Visit node, then left subtree, then right subtree
Used for: Creating copy, serialization, expression evaluation
```

### 2. In-order (Left → Root → Right)
```
Left subtree, visit node, then right subtree
Used for: BST validation, sorted order
```

### 3. Post-order (Left → Right → Root)
```
Left subtree, right subtree, then visit node
Used for: Tree deletion, calculating tree properties
```

---

## Solution 1: Maximum Depth of Binary Tree (LeetCode 104)

### Problem Statement
Find maximum depth (longest path from root to any leaf).

### Approach (Recursive DFS)
1. Base case: If node is null, return depth 0
2. Recursively find left subtree depth
3. Recursively find right subtree depth
4. Return 1 + max(left_depth, right_depth)

### Why It Works
- Post-order traversal (process children before parent)
- Each node calculates its depth from its children's depths
- Max depth is built bottom-up from leaf nodes

### Complexity Analysis
- **Time**: O(n) - every node visited once
- **Space**: O(h) - recursion stack; worst case O(n) for skewed tree

### Example
```
Tree:
       3
      / \
     9  20
       /  \
      15   7

MaxDepth(3):
  MaxDepth(9): returns 1 (null children)
  MaxDepth(20):
    MaxDepth(15): returns 1
    MaxDepth(7): returns 1
    returns 1 + max(1, 1) = 2
  returns 1 + max(1, 2) = 3
```

---

## Solution 2: Validate Binary Search Tree (LeetCode 98)

### Problem Statement
Determine if tree is a valid Binary Search Tree (BST).

### Approach (Recursive DFS with Bounds)
1. Maintain lower and upper bounds for valid values
2. For each node, check if value is within bounds
3. For left child: set upper bound = current node value
4. For right child: set lower bound = current node value
5. Recursively validate both subtrees

### Why It Works
- Each node constrains valid range for its descendants
- Left subtree must all be < current node
- Right subtree must all be > current node
- Checking bounds ensures ALL descendants satisfy BST property

### Key Insight
- Simply checking `left.val < node.val < right.val` is **incorrect**
- Must check constraints for ALL descendants
- Example: Right child > node, but its left descendant might be < node!

### Complexity Analysis
- **Time**: O(n) - visit each node once
- **Space**: O(h) - recursion stack depth

### Example
```
Invalid BST (naive check fails):
      5
     / \
    1   4        ← 4 < 5 (right child)
       / \
      3   6      ← But 3 < 5 (should be > 5!)

With bounds checking:
- Process 5: bounds (-∞, ∞)
- Process left (1): bounds (-∞, 5) ✓
- Process right (4): bounds (5, ∞) ✗ (4 not in range)

Valid BST:
      5
     / \
    3   7
   / \
  2   4

- Process 5: bounds (-∞, ∞)
- Process left (3): bounds (-∞, 5) ✓
- Process right (7): bounds (5, ∞) ✓
```

---

## DFS vs BFS for Trees

| Aspect | DFS | BFS |
|--------|-----|-----|
| Data Structure | Stack/Recursion | Queue |
| Memory | O(h) | O(w) |
| Deep trees | Better | Worse |
| Wide trees | Worse | Better |
| Property calculation | Better | Worse |
| Level access | Harder | Easier |

---

## Common DFS Tree Problems
- ✓ Calculate depth/height
- ✓ Validate BST/balanced tree
- ✓ Path sum (root to leaf)
- ✓ Lowest common ancestor
- ✓ Serialize/deserialize
- ✓ Find diameter
- ✓ Tree reconstruction
- ✓ All root-to-leaf paths

## Implementation Tips
1. **Recursive vs Iterative**: Recursive is cleaner; iterative avoids stack overflow
2. **Bounds Tracking**: For BST validation, maintain valid range
3. **Base Cases**: Handle null nodes correctly
4. **Post-order Processing**: Process children before parent for property calculation
5. **Early Termination**: Return false immediately on invalid condition

## Recursion Stack Depth
- Average case: O(log n) for balanced trees
- Worst case: O(n) for skewed trees
- Use iterative if stack overflow risk

## When to Use DFS for Trees
✓ Need to calculate tree properties  
✓ Validate tree constraints  
✓ Path-based problems  
✓ Property depends on descendants  
✓ Tree is relatively balanced  
✓ Need exact traversal order  
