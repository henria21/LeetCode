# Subset & Permutation Pattern

## Overview
The Subset and Permutation pattern uses backtracking to generate all possible combinations or arrangements of elements. This pattern is essential for:
- Generating all subsets/power set
- Generating all permutations
- Generating combinations with specific constraints
- Solving combinatorial problems

## Key Concepts
- **Backtracking**: Build solution incrementally, remove choice to explore alternatives
- **Subset**: Order doesn't matter, each element included or excluded
- **Permutation**: Order matters, all elements used exactly once
- **Combination**: Order doesn't matter, specific count or constraint

## Backtracking Template
```csharp
void Backtrack(choices, currentSolution, result) {
    // Base case: solution complete
    if (isSolutionComplete(currentSolution)) {
        result.Add(copy of currentSolution);
        return;
    }

    // Try each choice
    for (choice in choices) {
        currentSolution.Add(choice);
        Backtrack(remaining choices, currentSolution, result);
        currentSolution.Remove(choice); // Backtrack
    }
}
```

---

## Solution 1: Subsets II (LeetCode 90)

### Problem Statement
Generate all subsets from array with possible duplicates (no duplicate subsets).

### Key Insight
- **Subsets**: Each element is either included or excluded
- **Duplicates**: Sort first, then skip duplicate at same level
- **Level**: Same recursion call, not across different branches

### Approach
1. Sort array to group duplicates
2. Use backtracking to build subsets
3. At each level, try starting from each position
4. Skip consecutive duplicates at same level: `if (i > start && nums[i] == nums[i-1])`

### Why Skip Duplicates?
```
Array: [1, 2, 2]
Sorted: [1, 2, 2]

Without duplicate check:
Subsets starting with 2 at index 1: {1,2}
Subsets starting with 2 at index 2: {1,2} ← duplicate

Skip rule: At recursion level start, only use first 2
```

### Duplicate Skip Logic
```csharp
for (int i = start; i < nums.Length; i++) {
    // i > start && nums[i] == nums[i-1]
    // Means: not first iteration AND same as previous
    // Only happens at same level, not different branches
    if (i > start && nums[i] == nums[i-1])
        continue;
}
```

### Complexity Analysis
- **Time**: O(n * 2^n)
  - 2^n subsets generated
  - Each subset takes O(n) to copy
- **Space**: O(2^n) for result (not counting recursion stack)

### Example
```
nums = [1, 2, 2]

backtrack(start=0, []):
  Add [] → result = [[]]
  i=0: Add 1
    backtrack(start=1, [1]):
      Add [1] → result = [[],[1]]
      i=1: Add 2 (first 2)
        backtrack(start=2, [1,2]):
          Add [1,2]
          i=2: 2 == 2 && i > start, SKIP
      i=2: 2 == 2 && i > start, SKIP (same as prev)

Result: [[], [1], [1,2], [2], [2,2]]
```

### Tree Structure
```
                []
           /    |    \
          1     2(1st) 2(2nd)
         / \    |     |
        2  2   2     (none)
       1  2    2
```

---

## Solution 2: Permutations (LeetCode 46)

### Problem Statement
Generate all permutations of distinct elements.

### Key Insight
- **Permutation**: Use ALL elements, order matters
- **Distinct elements**: No duplicate handling needed
- **Used tracking**: Track which elements already used

### Approach (Using Boolean Array)
1. Track used elements with boolean array
2. For each unused element, add to current permutation
3. Mark as used and recurse
4. Backtrack: remove and mark unused
5. When length == array length, permutation complete

### Why Boolean Array?
- O(1) lookup for used status
- More efficient than HashSet for medium-sized arrays
- Cleaner code than HashSet approach

### Complexity Analysis
- **Time**: O(n! * n)
  - n! permutations
  - Each takes O(n) to generate
- **Space**: O(n)
  - Recursion depth: O(n)
  - Used array: O(n)
  - Not counting output

### Example
```
nums = [1, 2, 3]

Permutations generated:
backtrack([], [F,F,F]):
  [1, 2, 3]
  [1, 3, 2]
  [2, 1, 3]
  [2, 3, 1]
  [3, 1, 2]
  [3, 2, 1]
```

### Backtracking Process
```
Step 1: Try 1
  [1] → used=[T,F,F]
  Step 2: Try 2
    [1,2] → used=[T,T,F]
    Step 3: Try 3
      [1,2,3] → Complete! Add to result
      Backtrack: [1,2] used=[T,T,F]
    Backtrack: [1] used=[T,F,F]
  Step 2: Try 3
    [1,3] → used=[T,F,T]
    ... and so on
```

---

## Subset vs Permutation Comparison

| Aspect | Subset | Permutation |
|--------|--------|-------------|
| Order | Doesn't matter | Matters |
| Elements | Subset of all | All elements |
| Count | 2^n | n! |
| Duplicates | Need handling | Don't need (distinct) |
| Base Case | Any point | When length == n |

---

## Common Backtracking Problems
- ✓ Subsets / Power set
- ✓ Permutations
- ✓ Combinations (nCr)
- ✓ Combination sum
- ✓ Palindrome partitioning
- ✓ N-queens
- ✓ Sudoku solver
- ✓ Word search

---

## Template Variants

### Subset Template
```csharp
void Backtrack(int start, List<int> current, ...) {
    result.Add(copy of current); // Add at every step
    for (int i = start; i < nums.Length; i++) {
        current.Add(nums[i]);
        Backtrack(i + 1, current, ...);
        current.RemoveAt(current.Count - 1);
    }
}
```

### Permutation Template
```csharp
void Backtrack(List<int> current, bool[] used, ...) {
    if (current.Length == nums.Length) {
        result.Add(copy of current);
        return;
    }
    for (int i = 0; i < nums.Length; i++) {
        if (used[i]) continue;
        current.Add(nums[i]);
        used[i] = true;
        Backtrack(current, used, ...);
        current.RemoveAt(current.Count - 1);
        used[i] = false;
    }
}
```

---

## Key Implementation Tips
1. **Sort for Duplicates**: Sort before processing subsets with duplicates
2. **Skip Pattern**: `i > start && arr[i] == arr[i-1]` for duplicate subsets
3. **Used Tracking**: Use boolean array for permutations
4. **Deep Copy**: Always copy current solution to result
5. **Backtrack Properly**: Remove and reset state before next iteration

---

## Complexity Analysis Guide
- **Subsets**: 2^n possibilities, O(n * 2^n) with copy
- **Permutations**: n! possibilities, O(n! * n) with copy
- **Combinations nCr**: C(n,r) possibilities
- **N-Queens**: n^n possibilities (reduced by constraints)

---

## When to Use This Pattern
✓ Generate all possibilities  
✓ Combinatorial problems  
✓ Decision tree exploration  
✓ Exhaustive search needed  
✓ Constraint satisfaction  

## When NOT to Use
✗ Need single best solution  
✗ Very large n (factorial explosion)  
✗ Need optimized solution (greedy/DP better)  
