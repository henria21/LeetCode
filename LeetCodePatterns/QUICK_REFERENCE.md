# Quick Reference Guide - 8 Coding Patterns

## 🎯 Pattern Selection Decision Tree

```
Is the problem about an array?
├─ YES → Is the array sorted?
│        ├─ YES → Is it asking for pairs/triplets?
│        │        ├─ YES → TWO POINTER
│        │        └─ NO → Is it modified/rotated?
│        │               ├─ YES → MODIFIED BINARY SEARCH
│        │               └─ NO → SLIDING WINDOW
│        └─ NO → Do you need k elements?
│               ├─ YES → TOP K ELEMENTS
│               └─ NO → SLIDING WINDOW
│
└─ NO → Is it a tree/graph problem?
        ├─ YES → Do you need level-by-level?
        │        ├─ YES → BINARY TREE BFS
        │        └─ NO → Is it validating/calculating properties?
        │               ├─ YES → BINARY TREE DFS
        │               └─ NO → Does it have dependencies/cycles?
        │                      └─ YES → TOPOLOGICAL SORT
        │
        └─ NO → Do you need to generate combinations?
               ├─ YES → SUBSET
               └─ NO → Do you need orderings?
                      └─ YES → SUBSET (Permutations)
```

---

## 📋 Pattern At-A-Glance

### 1️⃣ TWO POINTER
```
Use When:
- Sorted array needed
- Find pairs with target sum
- Partition array
- Minimize/maximize with constraints

Time: O(n)
Space: O(1)

Template:
left = 0, right = n-1
while left < right:
    if condition: move left++
    else: move right--
```

**LeetCode:** 167, 11, 125, 392, 80

---

### 2️⃣ BINARY TREE BFS
```
Use When:
- Level-order traversal needed
- Find nodes at specific level
- Tree width/height
- Perspective views (left/right side)

Time: O(n)
Space: O(w) - width

Template:
queue = Queue([root])
while queue:
    levelSize = len(queue)
    process all levelSize nodes
    add their children to queue
```

**LeetCode:** 102, 199, 103, 637, 429

---

### 3️⃣ TOPOLOGICAL SORT
```
Use When:
- Detect cycles in graph
- Order tasks by dependencies
- Find valid ordering of nodes
- Prerequisite problems

Time: O(V + E)
Space: O(V + E)

Template:
1. Build graph, calculate in-degrees
2. Queue all 0 in-degree nodes
3. While queue not empty:
   - Dequeue, process node
   - Decrease neighbors' in-degree
   - Enqueue if in-degree becomes 0
4. If all processed: no cycle
```

**LeetCode:** 207, 210, 269, 310, 1136

---

### 4️⃣ BINARY TREE DFS
```
Use When:
- Calculate tree properties
- Validate tree constraints
- Find paths from root
- Tree reconstruction
- Post-order processing

Time: O(n)
Space: O(h)

Template:
dfs(node):
    if not node: return base_case
    left = dfs(node.left)
    right = dfs(node.right)
    return process(left, right, node)
```

**LeetCode:** 104, 98, 110, 112, 257

---

### 5️⃣ TOP K ELEMENTS
```
Use When:
- Find k largest/smallest
- Most frequent k elements
- K-way merge
- Streaming top k

Time: O(n log k)
Space: O(k)

Template:
1. Count frequencies/values
2. Maintain min-heap of size k
3. Process elements:
   - If heap < k: add
   - If freq > min: remove min, add current
4. Return heap contents
```

**LeetCode:** 347, 215, 703, 1337, 692

---

### 6️⃣ MODIFIED BINARY SEARCH
```
Use When:
- Sorted array with twist
- Find boundaries (first/last)
- Rotated sorted array
- Custom search condition

Time: O(log n)
Space: O(1)

Template:
left, right = 0, n-1
while left <= right:
    mid = left + (right - left) // 2
    if condition1: adjust_left_half()
    elif condition2: adjust_right_half()
```

**LeetCode:** 33, 34, 153, 154, 162

---

### 7️⃣ SUBSET & PERMUTATION
```
Use When:
- Generate all combinations
- Generate all permutations
- Backtracking needed
- Exhaustive search

Time: O(n * 2^n) subsets, O(n! * n) perms
Space: O(2^n) or O(n!)

Template:
backtrack(start, current):
    if complete:
        result.add(copy(current))
        return
    for i in range(start, len):
        current.add(arr[i])
        backtrack(i+1, current)
        current.pop()
```

**LeetCode:** 46, 47, 90, 77, 39

---

### 8️⃣ SLIDING WINDOW
```
Use When:
- Contiguous subarray/substring
- Find longest/shortest with property
- Fixed or variable window
- Optimization needed

Time: O(n)
Space: O(k)

Template:
left = 0
for right in range(n):
    add arr[right] to window
    while condition_violated:
        remove arr[left] from window
        left++
    update_result()
```

**LeetCode:** 3, 76, 209, 239, 30

---

## 🚀 Quick Pattern Identification

### If problem asks for...

| Requirement | Pattern |
|-------------|---------|
| **Pairs summing to target** | Two Pointer |
| **Level-order traversal** | BFS |
| **Course prerequisites** | Topological Sort |
| **Tree depth/height** | DFS |
| **K most frequent** | Top K |
| **Rotated array search** | Mod Binary Search |
| **All permutations** | Subset |
| **Longest substring** | Sliding Window |

---

## ⏱️ Time Complexity Comparison

```
O(1)          - Constant
O(log n)      - Binary Search, Mod Binary Search
O(n)          - Two Pointer, BFS, DFS, Sliding Window
O(n log n)    - Sorting, Top K with heap
O(n log k)    - Top K Elements
O(V+E)        - Topological Sort (graph)
O(n²)         - Nested loops
O(n * 2^n)    - Subset generation
O(n!)         - Permutations
```

---

## 💾 Space Complexity Comparison

```
O(1)        - Two Pointer, Mod Binary Search
O(n)        - Most algorithms (input dependent)
O(h)        - DFS (recursion stack)
O(w)        - BFS (queue width)
O(k)        - Top K (heap)
O(V+E)      - Topological Sort (graph)
O(2^n)      - Subset output storage
O(n!)       - Permutation output storage
```

---

## 🎓 Study Plan

### Week 1: Foundation
```
Day 1-2: Two Pointer (easiest)
Day 3-4: Binary Tree BFS
Day 5-6: Sliding Window
Day 7:   Practice & Review
```

### Week 2: Recursion & Trees
```
Day 1-2: Binary Tree DFS
Day 3-4: Subset & Permutation
Day 5-6: Top K Elements
Day 7:   Practice & Review
```

### Week 3: Advanced
```
Day 1-2: Modified Binary Search
Day 3-4: Topological Sort
Day 5-7: Integrated practice
```

---

## 🔍 How to Recognize Each Pattern

### Two Pointer Indicators
- ✅ Sorted array mentioned
- ✅ Find pair with sum
- ✅ Partition or move elements
- ✅ Array from both ends

### BFS Indicators
- ✅ Tree level-order needed
- ✅ Find widest/average level
- ✅ Perspective view required
- ✅ "Level by level" mentioned

### Topological Sort Indicators
- ✅ Prerequisites/dependencies
- ✅ "Cycle detection" needed
- ✅ Ordering tasks
- ✅ DAG mentioned

### DFS Indicators
- ✅ Tree properties asked
- ✅ Path from root needed
- ✅ Validate BST
- ✅ Deep recursion pattern

### Top K Indicators
- ✅ "K largest/smallest"
- ✅ "K most frequent"
- ✅ Need heap/priority queue
- ✅ Top k rankings

### Modified Binary Search Indicators
- ✅ Rotated sorted array
- ✅ Find first/last position
- ✅ Special sorted condition
- ✅ O(log n) expected

### Subset Indicators
- ✅ Generate combinations
- ✅ Generate permutations
- ✅ All possibilities needed
- ✅ Backtracking mentioned

### Sliding Window Indicators
- ✅ Substring/subarray problem
- ✅ Longest/shortest needed
- ✅ Contiguous elements
- ✅ No nesting possible

---

## 🛠️ Common Code Patterns

### Two Pointer Pattern
```csharp
int left = 0, right = n - 1;
while (left < right) {
    if (nums[left] + nums[right] == target) return true;
    else if (nums[left] + nums[right] < target) left++;
    else right--;
}
```

### BFS Template
```csharp
Queue<TreeNode> queue = new Queue<TreeNode>();
queue.Enqueue(root);
while (queue.Count > 0) {
    int levelSize = queue.Count;
    for (int i = 0; i < levelSize; i++) {
        TreeNode node = queue.Dequeue();
        // Process node
        if (node.left != null) queue.Enqueue(node.left);
        if (node.right != null) queue.Enqueue(node.right);
    }
}
```

### DFS Template
```csharp
int DFS(TreeNode node) {
    if (node == null) return 0;
    int left = DFS(node.left);
    int right = DFS(node.right);
    return 1 + Math.Max(left, right);
}
```

### Backtracking Template
```csharp
void Backtrack(List<int> current, List<IList<int>> result) {
    if (current.Count == target) {
        result.Add(new List<int>(current));
        return;
    }
    for (int i = start; i < nums.Length; i++) {
        current.Add(nums[i]);
        Backtrack(current, result);
        current.RemoveAt(current.Count - 1);
    }
}
```

### Sliding Window Template
```csharp
int left = 0;
for (int right = 0; right < n; right++) {
    window.Add(s[right]);
    while (!isValid(window)) {
        window.Remove(s[left]);
        left++;
    }
    maxLen = Math.Max(maxLen, right - left + 1);
}
```

---

## 📊 Problem Difficulty Distribution

| Pattern | Easy | Medium | Hard |
|---------|------|--------|------|
| Two Pointer | 4 | 6 | 2 |
| BFS | 2 | 4 | 2 |
| Topo Sort | 0 | 3 | 2 |
| DFS | 2 | 6 | 3 |
| Top K | 1 | 4 | 3 |
| Mod BS | 0 | 5 | 3 |
| Subset | 0 | 4 | 3 |
| Sliding | 0 | 5 | 2 |

---

## ✨ Tips for Pattern Mastery

1. **Recognize First**: Identify the pattern before coding
2. **Understand Why**: Know why this pattern works
3. **Template Know**: Remember the general template
4. **Practice Variants**: Try similar problems
5. **Optimize**: Consider space/time trade-offs
6. **Explain**: Teach the pattern to others

---

## 🎯 Interview Tips

- ✅ State the pattern clearly
- ✅ Explain time/space complexity
- ✅ Handle edge cases first
- ✅ Code while explaining
- ✅ Ask clarifying questions
- ✅ Consider optimizations
- ✅ Test with examples

---

## 📚 File Locations

```
Project Root: d:\LeetCode\LeetCodePatterns\

Pattern Folders:
├── Patterns/1_TwoPointer/
├── Patterns/2_BinaryTreeBFS/
├── Patterns/3_TopologicalSort/
├── Patterns/4_BinaryTreeDFS/
├── Patterns/5_TopKElements/
├── Patterns/6_ModifiedBinarySearch/
├── Patterns/7_Subset/
└── Patterns/8_SlidingWindow/

Main Resources:
├── README.md (Full guide)
├── SUMMARY.md (Project overview)
└── QUICK_REFERENCE.md (This file)
```

---

## 🚀 Get Started

1. **Pick a Pattern**: Start with Two Pointer (easiest)
2. **Read README**: Understand the pattern
3. **Study Solution 1**: Follow the code and comments
4. **Try Yourself**: Code without looking
5. **Review Solution 2**: See alternative approach
6. **Practice**: Solve related LeetCode problems

**Happy Learning! 🎉**

---

*This quick reference complements the detailed documentation in each pattern folder.*
