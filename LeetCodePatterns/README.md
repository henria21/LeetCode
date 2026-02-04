# LeetCode Patterns - C# Solutions

A comprehensive guide to 8 essential coding patterns with 2 medium-level LeetCode solutions for each pattern. This project includes detailed comments, explanations, and documentation to help you master these patterns.

## Project Structure

```
LeetCodePatterns/
├── Patterns/
│   ├── 1_TwoPointer/
│   │   ├── Solution1_TwoSumII.cs
│   │   ├── Solution2_ContainerWithMostWater.cs
│   │   └── README.md
│   ├── 2_BinaryTreeBFS/
│   │   ├── Solution1_LevelOrderTraversal.cs
│   │   ├── Solution2_RightSideView.cs
│   │   └── README.md
│   ├── 3_TopologicalSort/
│   │   ├── Solution1_CourseSchedule.cs
│   │   ├── Solution2_CourseScheduleII.cs
│   │   └── README.md
│   ├── 4_BinaryTreeDFS/
│   │   ├── Solution1_MaxDepth.cs
│   │   ├── Solution2_ValidateBST.cs
│   │   └── README.md
│   ├── 5_TopKElements/
│   │   ├── Solution1_TopKFrequent.cs
│   │   ├── Solution2_KthLargest.cs
│   │   └── README.md
│   ├── 6_ModifiedBinarySearch/
│   │   ├── Solution1_SearchRotatedArray.cs
│   │   ├── Solution2_FirstLastPosition.cs
│   │   └── README.md
│   ├── 7_Subset/
│   │   ├── Solution1_SubsetsII.cs
│   │   ├── Solution2_Permutations.cs
│   │   └── README.md
│   └── 8_SlidingWindow/
│       ├── Solution1_LongestSubstring.cs
│       ├── Solution2_MinimumWindow.cs
│       └── README.md
└── LeetCodePatterns.csproj

```

## 8 Essential Coding Patterns

### 1. Two Pointer Pattern
**When to use:** Sorted arrays, finding pairs, partitioning, removing duplicates, linked lists  
**Time Complexity:** O(n)  
**Solutions:**
- [LeetCode 167: Two Sum II](Patterns/1_TwoPointer/Solution1_TwoSumII.cs)
- [LeetCode 11: Container With Most Water](Patterns/1_TwoPointer/Solution2_ContainerWithMostWater.cs)
- [LeetCode 26: Remove Duplicates from Sorted Array](Patterns/1_TwoPointer/Solution3_RemoveDuplicates.cs)
- [LeetCode 19: Remove Nth Node From End of List](Patterns/1_TwoPointer/Solution4_RemoveNthNode.cs)
- [Extended: Course Schedule with Route Mapping](Patterns/1_TwoPointer/Solution5_CourseRouteMapping.cs)

**Key Concepts:**
- Initialize pointers at start and end
- Move based on condition (sum comparison)
- Converges in linear time

---

### 2. Binary Tree BFS Pattern
**When to use:** Level-order traversal, perspective views, nearest nodes  
**Time Complexity:** O(n)  
**Space Complexity:** O(w) - width of tree  
**Solutions:**
- [LeetCode 102: Binary Tree Level Order Traversal](Patterns/2_BinaryTreeBFS/Solution1_LevelOrderTraversal.cs)
- [LeetCode 199: Binary Tree Right Side View](Patterns/2_BinaryTreeBFS/Solution2_RightSideView.cs)

**Key Concepts:**
- Use Queue for level-by-level traversal
- Store level size to process one level at a time
- Add both children to queue

---

### 3. Topological Sort Pattern
**When to use:** Dependency resolution, cycle detection, task ordering  
**Time Complexity:** O(V + E)  
**Solutions:**
- [LeetCode 207: Course Schedule](Patterns/3_TopologicalSort/Solution1_CourseSchedule.cs)
- [LeetCode 210: Course Schedule II](Patterns/3_TopologicalSort/Solution2_CourseScheduleII.cs)

**Key Concepts:**
- Use Kahn's algorithm with in-degrees
- Start with nodes having 0 in-degree
- If all nodes processed, no cycle exists

---

### 4. Binary Tree DFS Pattern
**When to use:** Tree properties, validation, path problems  
**Time Complexity:** O(n)  
**Space Complexity:** O(h) - height of tree  
**Solutions:**
- [LeetCode 104: Maximum Depth of Binary Tree](Patterns/4_BinaryTreeDFS/Solution1_MaxDepth.cs)
- [LeetCode 98: Validate Binary Search Tree](Patterns/4_BinaryTreeDFS/Solution2_ValidateBST.cs)

**Key Concepts:**
- Recursive traversal (post-order common)
- Maintain constraints/bounds
- Return values built from children

---

### 5. Top K Elements Pattern
**When to use:** Finding k largest/most frequent, selections  
**Time Complexity:** O(n log k)  
**Space Complexity:** O(k)  
**Solutions:**
- [LeetCode 347: Top K Frequent Elements](Patterns/5_TopKElements/Solution1_TopKFrequent.cs)
- [LeetCode 215: Kth Largest Element](Patterns/5_TopKElements/Solution2_KthLargest.cs)

**Key Concepts:**
- Min-heap maintains k largest elements
- Frequency counting with HashMap
- O(n log k) more efficient than sorting O(n log n)

---

### 6. Modified Binary Search Pattern
**When to use:** Rotated arrays, boundaries, special conditions  
**Time Complexity:** O(log n)  
**Solutions:**
- [LeetCode 33: Search in Rotated Array](Patterns/6_ModifiedBinarySearch/Solution1_SearchRotatedArray.cs)
- [LeetCode 34: First and Last Position](Patterns/6_ModifiedBinarySearch/Solution2_FirstLastPosition.cs)

**Key Concepts:**
- One half always sorted in rotated array
- Search within constraints
- Modify comparison for boundaries

---

### 7. Subset & Permutation Pattern
**When to use:** Generate combinations, backtracking, exhaustive search  
**Time Complexity:** O(n * 2^n) for subsets, O(n! * n) for permutations  
**Solutions:**
- [LeetCode 90: Subsets II](Patterns/7_Subset/Solution1_SubsetsII.cs)
- [LeetCode 46: Permutations](Patterns/7_Subset/Solution2_Permutations.cs)

**Key Concepts:**
- Backtracking to explore all possibilities
- Skip duplicates in subsets
- Track used elements in permutations

---

### 8. Sliding Window Pattern
**When to use:** Contiguous subarray/substring, optimization  
**Time Complexity:** O(n)  
**Space Complexity:** O(k)  
**Solutions:**
- [LeetCode 3: Longest Substring Without Repeating](Patterns/8_SlidingWindow/Solution1_LongestSubstring.cs)
- [LeetCode 76: Minimum Window Substring](Patterns/8_SlidingWindow/Solution2_MinimumWindow.cs)

**Key Concepts:**
- Two pointers define window boundaries
- Expand to include new elements
- Shrink to maintain condition

---

## How to Use This Project

### 1. Study Individual Patterns
Each pattern folder contains:
- **Solution 1 & 2**: Complete C# implementations with detailed comments
- **README.md**: Comprehensive explanation including:
  - Pattern overview and key concepts
  - Problem statements and approaches
  - Complexity analysis
  - Step-by-step examples
  - When to use this pattern
  - Common mistakes and tips

### 2. Read the Code
- Start with the problem statement in README
- Read comments in the solution files
- Understand the algorithm before implementation

### 3. Try It Yourself
- Cover the solution and try to code it
- Reference explanations if stuck
- Practice variations of the problems

### 4. Learn the Pattern
- Understand when to apply each pattern
- Recognize pattern indicators in new problems
- Apply to similar problems

## Quick Reference: Pattern Selection

### Choose Pattern Based on Problem Type

| Problem Type | Pattern | Example |
|--------------|---------|---------|
| Sorted array with pairs | Two Pointer | Two Sum II |
| Tree level-by-level | BFS | Level Order |
| Dependencies/cycles | Topo Sort | Course Schedule |
| Tree properties | DFS | Max Depth |
| K largest elements | Top K | Top K Frequent |
| Sorted with rotation | Mod Binary Search | Rotated Array |
| All combinations | Subset | Subsets II |
| Contiguous subarray | Sliding Window | Longest Substring |

## Complexity Cheat Sheet

| Pattern | Time | Space | Best Use |
|---------|------|-------|----------|
| Two Pointer | O(n) | O(1) | Sorted data |
| BFS | O(n) | O(w) | Level order |
| Topo Sort | O(V+E) | O(V+E) | DAG ordering |
| DFS | O(n) | O(h) | Tree properties |
| Top K | O(n log k) | O(k) | K selections |
| Mod BS | O(log n) | O(1) | Modified sorted |
| Subset | O(n*2^n) | O(2^n) | All combinations |
| Sliding | O(n) | O(k) | Contiguous |

## Learning Path

### Beginner
1. Two Pointer (simplest to understand)
2. Binary Tree BFS (intuitive queue-based)
3. Sliding Window (easy to visualize)

### Intermediate
4. Binary Tree DFS (builds on recursion)
5. Subset & Permutation (backtracking concepts)
6. Top K Elements (heap/priority queue)

### Advanced
7. Modified Binary Search (pattern recognition)
8. Topological Sort (graph algorithms)

## Tips for Success

✅ **Do:**
- Read explanations before coding
- Trace through examples manually
- Understand time/space complexity
- Practice similar problems
- Explain solution to others

❌ **Don't:**
- Memorize solutions
- Skip the explanations
- Jump to advanced patterns first
- Code without understanding
- Give up on first attempt

## Additional Resources

For each pattern:
- See README.md for detailed explanations
- Review inline code comments
- Study the complexity analysis
- Check the examples

## File Organization

Each pattern folder follows this structure:
```
PatternFolder/
├── Solution1_*.cs       # First LeetCode solution
├── Solution2_*.cs       # Second LeetCode solution
└── README.md           # Pattern guide and documentation
```

## Getting Started

1. Clone or download this repository
2. Open `LeetCodePatterns.csproj` in Visual Studio or VS Code
3. Browse to a pattern folder
4. Read the README.md first
5. Study Solution1 and Solution2
6. Try implementing solutions yourself

## Pattern Statistics

- **Total Patterns**: 8
- **Total Solutions**: 16 (2 per pattern)
- **Total Problem Difficulty**: All Medium
- **Average Solution Length**: 40-80 lines
- **Average Documentation**: 250+ lines per pattern

## LeetCode Problem References

All problems are from LeetCode with links and difficulty indicators:

| # | Pattern | Problem 1 | Problem 2 |
|---|---------|----------|----------|
| 1 | Two Pointer | LeetCode 167 ⭐⭐ | LeetCode 11 ⭐⭐ |
| 2 | BFS | LeetCode 102 ⭐⭐ | LeetCode 199 ⭐⭐ |
| 3 | Topo Sort | LeetCode 207 ⭐⭐ | LeetCode 210 ⭐⭐ |
| 4 | DFS | LeetCode 104 ⭐⭐ | LeetCode 98 ⭐⭐ |
| 5 | Top K | LeetCode 347 ⭐⭐ | LeetCode 215 ⭐⭐ |
| 6 | Mod BS | LeetCode 33 ⭐⭐ | LeetCode 34 ⭐⭐ |
| 7 | Subset | LeetCode 90 ⭐⭐ | LeetCode 46 ⭐⭐ |
| 8 | Sliding | LeetCode 3 ⭐⭐ | LeetCode 76 ⭐⭐⭐ |

---

**Last Updated:** February 2026  
**Language:** C#  
**Framework:** .NET 6.0  
**Status:** Complete - All 8 patterns with solutions and documentation
