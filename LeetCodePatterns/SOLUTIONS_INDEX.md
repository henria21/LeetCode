# Complete Solutions Index

## All 16 LeetCode Solutions - Quick Links

### Pattern 1: Two Pointer ⏱️ O(n) Space O(1)
1. **[LeetCode 167 - Two Sum II](Patterns/1_TwoPointer/Solution1_TwoSumII.cs)** - Input Array Is Sorted
   - Difficulty: Medium
   - Approach: Two pointers from ends, adjust based on sum
   - Keywords: sorted array, pairs

2. **[LeetCode 11 - Container With Most Water](Patterns/1_TwoPointer/Solution2_ContainerWithMostWater.cs)** - Maximum Area
   - Difficulty: Medium
   - Approach: Two pointers, move shorter one
   - Keywords: maximize, constraints

3. **[LeetCode 26 - Remove Duplicates from Sorted Array](Patterns/1_TwoPointer/Solution3_RemoveDuplicates.cs)** - In-Place Removal ✨ NEW
   - Difficulty: Medium
   - Approach: Left pointer tracks unique positions, right scans
   - Keywords: duplicates, in-place, removal

4. **[LeetCode 19 - Remove Nth Node From End of List](Patterns/1_TwoPointer/Solution4_RemoveNthNode.cs)** - Linked List ✨ NEW
   - Difficulty: Medium
   - Approach: Fast & slow pointers with n-node gap
   - Keywords: linked list, nth position, removal

5. **[Extended: Course Schedule with Route Mapping](Patterns/1_TwoPointer/Solution5_CourseRouteMapping.cs)** - Path Tracking ✨ NEW
   - Difficulty: Medium
   - Approach: Topological sort + DFS path finding + route mapping
   - Keywords: routes, mapping, dependencies, printing

📖 [Pattern Guide](Patterns/1_TwoPointer/README.md)

---

### Pattern 2: Binary Tree BFS ⏱️ O(n) Space O(w)
3. **[LeetCode 102 - Level Order Traversal](Patterns/2_BinaryTreeBFS/Solution1_LevelOrderTraversal.cs)** - Return Levels
   - Difficulty: Medium
   - Approach: Queue-based, process one level at a time
   - Keywords: level-by-level, layers

4. **[LeetCode 199 - Right Side View](Patterns/2_BinaryTreeBFS/Solution2_RightSideView.cs)** - Standing on Right
   - Difficulty: Medium
   - Approach: BFS, collect rightmost of each level
   - Keywords: perspective, visibility

📖 [Pattern Guide](Patterns/2_BinaryTreeBFS/README.md)

---

### Pattern 3: Topological Sort ⏱️ O(V+E) Space O(V+E)
5. **[LeetCode 207 - Course Schedule](Patterns/3_TopologicalSort/Solution1_CourseSchedule.cs)** - Can Finish All?
   - Difficulty: Medium
   - Approach: Kahn's algorithm, in-degree approach
   - Keywords: dependencies, cycles, prerequisites

6. **[LeetCode 210 - Course Schedule II](Patterns/3_TopologicalSort/Solution2_CourseScheduleII.cs)** - Find Valid Order
   - Difficulty: Medium
   - Approach: Topological sort, collect ordering
   - Keywords: ordering, sequence, dependencies

📖 [Pattern Guide](Patterns/3_TopologicalSort/README.md)

---

### Pattern 4: Binary Tree DFS ⏱️ O(n) Space O(h)
7. **[LeetCode 104 - Maximum Depth](Patterns/4_BinaryTreeDFS/Solution1_MaxDepth.cs)** - Longest Path to Leaf
   - Difficulty: Medium
   - Approach: Recursive DFS, post-order traversal
   - Keywords: depth, height, recursion

8. **[LeetCode 98 - Validate Binary Search Tree](Patterns/4_BinaryTreeDFS/Solution2_ValidateBST.cs)** - Check BST Property
   - Difficulty: Medium
   - Approach: DFS with bounds tracking
   - Keywords: validation, constraints, BST

📖 [Pattern Guide](Patterns/4_BinaryTreeDFS/README.md)

---

### Pattern 5: Top K Elements ⏱️ O(n log k) Space O(k)
9. **[LeetCode 347 - Top K Frequent Elements](Patterns/5_TopKElements/Solution1_TopKFrequent.cs)** - K Most Common
   - Difficulty: Medium
   - Approach: Min-heap, frequency counting
   - Keywords: frequent, ranking, selection

10. **[LeetCode 215 - Kth Largest Element](Patterns/5_TopKElements/Solution2_KthLargest.cs)** - Find Kth Largest
    - Difficulty: Medium
    - Approach: Min-heap or QuickSelect
    - Keywords: selection, Kth, ranking

📖 [Pattern Guide](Patterns/5_TopKElements/README.md)

---

### Pattern 6: Modified Binary Search ⏱️ O(log n) Space O(1)
11. **[LeetCode 33 - Search in Rotated Sorted Array](Patterns/6_ModifiedBinarySearch/Solution1_SearchRotatedArray.cs)** - Find Target
    - Difficulty: Medium
    - Approach: Binary search, determine sorted half
    - Keywords: rotation, binary search, modification

12. **[LeetCode 34 - First and Last Position](Patterns/6_ModifiedBinarySearch/Solution2_FirstLastPosition.cs)** - Find Boundaries
    - Difficulty: Medium
    - Approach: Two binary searches for boundaries
    - Keywords: boundaries, left/right, binary search

📖 [Pattern Guide](Patterns/6_ModifiedBinarySearch/README.md)

---

### Pattern 7: Subset & Permutation ⏱️ O(n*2^n) / O(n!*n) Space O(2^n) / O(n!)
13. **[LeetCode 90 - Subsets II](Patterns/7_Subset/Solution1_SubsetsII.cs)** - Generate Unique Subsets
    - Difficulty: Medium
    - Approach: Backtracking, skip duplicates
    - Keywords: subsets, combinations, backtracking

14. **[LeetCode 46 - Permutations](Patterns/7_Subset/Solution2_Permutations.cs)** - All Orderings
    - Difficulty: Medium
    - Approach: Backtracking, track used elements
    - Keywords: permutations, orderings, all combinations

📖 [Pattern Guide](Patterns/7_Subset/README.md)

---

### Pattern 8: Sliding Window ⏱️ O(n) Space O(k)
15. **[LeetCode 3 - Longest Substring Without Repeating](Patterns/8_SlidingWindow/Solution1_LongestSubstring.cs)** - Find Longest
    - Difficulty: Medium
    - Approach: Sliding window, character mapping
    - Keywords: substring, unique, window

16. **[LeetCode 76 - Minimum Window Substring](Patterns/8_SlidingWindow/Solution2_MinimumWindow.cs)** - Minimum Coverage
    - Difficulty: Hard (Medium concepts)
    - Approach: Two dictionaries, expand then shrink
    - Keywords: window, minimum, substring

📖 [Pattern Guide](Patterns/8_SlidingWindow/README.md)

---

## 📊 Summary Statistics

| Metric | Value |
|--------|-------|
| **Total Patterns** | 8 |
| **Total Solutions** | 19 ✨ (was 16) |
| **Total LeetCode Problems** | 18 |
| **Total Custom/Extended** | 1 |
| **Average Problem Difficulty** | Medium |
| **Total Code Lines** | ~1500 |
| **Total Documentation** | ~7000+ |
| **Total Examples** | 25+ |
| **Complexity Analyses** | 50+ |

---

## 🎓 Complexity Quick Reference

| # | Pattern | Time | Space | Data Structure |
|---|---------|------|-------|-----------------|
| 1 | Two Pointer | O(n) | O(1) | - |
| 2 | BFS | O(n) | O(w) | Queue |
| 3 | Topo Sort | O(V+E) | O(V+E) | Graph + Queue |
| 4 | DFS | O(n) | O(h) | Recursion |
| 5 | Top K | O(n log k) | O(k) | Min-Heap |
| 6 | Mod BS | O(log n) | O(1) | - |
| 7 | Subset | O(n*2^n) | O(2^n) | Backtrack |
| 8 | Sliding | O(n) | O(k) | HashMap/Set |

---

## 🎯 When to Use Each Pattern

### Pattern Selection by Problem Type

```
Array Problems
├─ Sorted → Two Pointer
├─ Rotation → Modified Binary Search
├─ K Elements → Top K
└─ Contiguous → Sliding Window

Tree Problems
├─ Level-Order → BFS
└─ Properties/Validation → DFS

Graph Problems
├─ Dependencies → Topological Sort
└─ Multiple Paths → DFS/BFS

Generation Problems
├─ Combinations → Subset
└─ Permutations → Subset (variant)
```

---

## 📚 Learning Path

### Beginner (Start Here)
1. Two Pointer ← Most intuitive
2. Sliding Window ← Easy to visualize
3. Binary Tree BFS ← Queue-based

### Intermediate
4. Binary Tree DFS ← Recursion concepts
5. Top K Elements ← Heap usage
6. Subset & Permutation ← Backtracking

### Advanced
7. Modified Binary Search ← Pattern recognition
8. Topological Sort ← Graph algorithms

---

## 🔍 How to Find Solutions

### By Pattern Number
- Pattern 1 → Two Pointer
- Pattern 2 → Binary Tree BFS
- Pattern 3 → Topological Sort
- Pattern 4 → Binary Tree DFS
- Pattern 5 → Top K Elements
- Pattern 6 → Modified Binary Search
- Pattern 7 → Subset & Permutation
- Pattern 8 → Sliding Window

### By LeetCode Number
- 3 → Solution 15 (Sliding Window)
- 11 → Solution 2 (Two Pointer)
- 33 → Solution 11 (Mod BS)
- 34 → Solution 12 (Mod BS)
- 46 → Solution 14 (Subset)
- 76 → Solution 16 (Sliding Window)
- 90 → Solution 13 (Subset)
- 98 → Solution 8 (DFS)
- 102 → Solution 3 (BFS)
- 104 → Solution 7 (DFS)
- 167 → Solution 1 (Two Pointer)
- 199 → Solution 4 (BFS)
- 207 → Solution 5 (Topo Sort)
- 210 → Solution 6 (Topo Sort)
- 215 → Solution 10 (Top K)
- 347 → Solution 9 (Top K)

---

## 💡 Key Insights by Pattern

### 1. Two Pointer
- ✅ Move pointers based on problem condition
- ✅ One from start, one from end (usually)
- ✅ Works only on sorted data typically
- ⏱️ Most efficient: O(n)

### 2. BFS
- ✅ Level-by-level exploration
- ✅ Queue maintains nodes for current level
- ✅ Track level size for level separation
- 💾 Space depends on tree width

### 3. Topological Sort
- ✅ Only works on DAGs (no cycles)
- ✅ Kahn's algorithm: in-degree based
- ✅ Detects cycles if not all processed
- 🔗 Process: graph → in-degrees → queue

### 4. DFS
- ✅ Recursive by nature
- ✅ Post-order common for tree properties
- ✅ Pass constraints down recursion
- 📍 Returns value from leaf up

### 5. Top K
- ✅ Min-heap maintains k largest
- ✅ Frequency counting common step
- ✅ More efficient than sorting: O(n log k) vs O(n log n)
- 🔝 Works for streaming data

### 6. Modified Binary Search
- ✅ Binary search template modified
- ✅ One half always sorted in problems
- ✅ Check conditions carefully
- 🎯 O(log n) guaranteed

### 7. Subset & Permutation
- ✅ Backtracking is key technique
- ✅ Build solution incrementally
- ✅ Remove and explore alternatives
- 🌳 Decision tree exploration

### 8. Sliding Window
- ✅ Two pointers define window
- ✅ Expand right, shrink left
- ✅ Contiguous elements only
- 🪟 Maintain window invariant

---

## 📖 Documentation Structure

Each solution includes:
1. Problem description (XML comments)
2. Approach explanation (comments)
3. Complexity analysis (detailed)
4. Step-by-step walkthrough
5. Example traces
6. Alternative solutions (where applicable)

Each pattern includes README with:
1. Pattern overview
2. Key concepts and terminology
3. Algorithm explanation
4. Complexity breakdown
5. Real examples with traces
6. Common mistakes
7. When to use
8. Related problems

---

## 🚀 Next Steps

1. **Choose a Pattern**: Start with Two Pointer
2. **Read README**: Understand concepts
3. **Study Solutions**: Both approaches
4. **Code Along**: Implement yourself
5. **Test Cases**: Edge cases important
6. **Practice**: Similar LeetCode problems
7. **Optimize**: Consider trade-offs
8. **Master**: Move to next pattern

---

## 📞 Quick Navigation

```
Start: d:\LeetCode\LeetCodePatterns\README.md
  ↓
Pick Pattern: Patterns\[X_PatternName]\
  ↓
Read: README.md
  ↓
Study: Solution1_*.cs & Solution2_*.cs
  ↓
Trace: Examples in README
  ↓
Code: Write your own
  ↓
Test: Edge cases
  ↓
Master: Apply to similar problems
```

---

## ✨ Special Features

- ✅ All code documented
- ✅ Real LeetCode problems
- ✅ Multiple approaches
- ✅ Complexity analysis
- ✅ Step-by-step examples
- ✅ Common pitfalls
- ✅ When to use guidance
- ✅ Related problems listed

---

## 🎯 Success Criteria

After completing this guide, you will:
- ✅ Know all 8 essential patterns
- ✅ Recognize patterns in new problems
- ✅ Apply patterns efficiently
- ✅ Understand trade-offs
- ✅ Write clean, documented code
- ✅ Solve LeetCode medium problems
- ✅ Prepare for technical interviews
- ✅ Teach others the concepts

---

**Happy Learning! 🚀**

*All 16 Solutions Complete • Fully Documented • Production Ready*
