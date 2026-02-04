# Sliding Window Pattern

## Overview
The Sliding Window pattern uses two pointers to maintain a "window" of elements while solving problems on contiguous subarrays/substrings. This pattern is ideal for:
- Finding longest/shortest substring with properties
- Checking for patterns in subarrays
- Problems requiring contiguous elements
- Optimizing brute force O(n²) to O(n)

## Key Characteristics
- **Time Complexity**: Usually O(n) - each element visited at most twice
- **Space Complexity**: Usually O(k) where k = window or character set size
- **Pointers**: Two pointers (left, right) defining window boundaries
- **Movement**: Pointers generally move in one direction (not back and forth)

## Two Types of Sliding Windows

### 1. Fixed-Size Window
- Window size is predetermined
- Example: Moving average of k elements
- Simpler implementation

### 2. Variable-Size Window
- Window size changes based on condition
- Example: Longest substring with unique characters
- More complex but more common

---

## Solution 1: Longest Substring Without Repeating Characters (LeetCode 3)

### Problem Statement
Find length of longest substring without repeating characters.

### Key Insight
- Window contains no duplicate characters
- When duplicate found, shrink from left until duplicate removed
- Track character positions for O(1) duplicate detection

### Approach
1. Use HashMap to store character → latest index
2. Expand right pointer to include new characters
3. If character already in window:
   - Move left pointer to after previous occurrence
   - Update character's position
4. Track maximum window length

### Why This Works
- HashMap lookup is O(1)
- Each character processed at most twice (once by right, once by left)
- Window always maintains no duplicates invariant

### Complexity Analysis
- **Time**: O(n)
  - Each character visited by right pointer: O(n)
  - Each character removed by left pointer at most once: O(n)
  - Total: O(2n) = O(n)
- **Space**: O(min(n, m))
  - n = string length
  - m = alphabet size
  - At most m unique characters in map

### Example
```
s = "abcabcbb"

right=0, 'a': window="a", maxLen=1
  charMap={'a':0}

right=1, 'b': window="ab", maxLen=2
  charMap={'a':0, 'b':1}

right=2, 'c': window="abc", maxLen=3
  charMap={'a':0, 'b':1, 'c':2}

right=3, 'a': duplicate!
  Previous 'a' at index 0, is in window (0 >= 0)
  Move left to 0+1=1
  window="bca"
  charMap={'a':3, 'b':1, 'c':2}

right=4, 'b': duplicate!
  Previous 'b' at index 1, is in window (1 >= 1)
  Move left to 1+1=2
  window="cab"
  charMap={'a':3, 'b':4, 'c':2}

... continue
Maximum: 3 ("abc", "bca", "cab", "abc")
```

### Two Approaches
**HashMap (Optimal):**
- Direct jump to position after duplicate
- Time: O(n), Space: O(min(n, m))

**HashSet:**
- Shrink while duplicate exists
- Time: O(n), Space: O(min(n, m))
- Simpler code, slightly slower

---

## Solution 2: Minimum Window Substring (LeetCode 76)

### Problem Statement
Find minimum window in s containing all characters from t.

### Key Insight
- Need all characters from t (with correct frequency)
- Want minimum window length
- Expand to include characters, shrink to minimize

### Approach
1. Count character frequencies needed from t
2. Expand right pointer until window contains all characters from t
3. When valid window found, shrink from left to minimize
4. Track smallest valid window

### Two Dictionaries Strategy
- **needed**: Target frequencies from t
- **window**: Current frequencies in window
- **formed**: Count of unique chars with correct frequency

### Complexity Analysis
- **Time**: O(n + m)
  - Right pointer traverses s: O(n)
  - Left pointer traverses s: O(n) total across all iterations
  - Other operations: O(1)
  - Total: O(n + m)
- **Space**: O(m)
  - m = alphabet size
  - Needed and window dictionaries

### Example
```
s = "ADOBECODEBANC", t = "ABC"

needed = {'A':1, 'B':1, 'C':1}, required=3

Expand right until valid window:
right=0-6: window="ADOBECOD"
  At right=6: window has A,B,C all with frequency ≥ 1
  formed=3, valid window found!
  
Shrink left:
  left=0: Remove 'A', but 'A' still in window
  left=1: 'A' frequency < 1, invalid
  Stop

Continue expanding right...

Eventually find: "BANC" has all characters
  This is the minimum window
```

### Valid Window Condition
```csharp
formed == required
// All unique characters from t are in window
// with at least required frequency
```

### Why Expand Then Shrink?
- **Expand**: Find any valid window
- **Shrink**: Minimize that window
- This two-phase approach is more efficient than checking every substring

---

## Sliding Window Pattern Template

### Fixed Size
```csharp
for (int right = 0; right < n; right++) {
    // Add s[right] to window
    if (right >= k) {
        // Remove s[right - k] from window
    }
    // Calculate result
}
```

### Variable Size (Two Pointer)
```csharp
int left = 0;
for (int right = 0; right < n; right++) {
    // Add s[right] to window
    
    while (condition not satisfied) {
        // Remove s[left] from window
        left++;
    }
    
    // Update result
}
```

---

## Common Sliding Window Problems
- ✓ Longest substring without repeating
- ✓ Minimum window substring
- ✓ Longest substring with k distinct
- ✓ Maximum sum subarray of size k
- ✓ Permutation in string
- ✓ Fruit into baskets
- ✓ Longest repeating character replacement
- ✓ Max consecutive ones III

---

## Key Implementation Tips
1. **Condition Check**: Define exactly when window is valid/invalid
2. **Expand Phase**: Always expand right pointer
3. **Shrink Phase**: Only shrink when condition requires
4. **State Tracking**: Maintain frequency maps or counts efficiently
5. **Edge Cases**: Handle empty strings, single character

---

## Complexity Comparison

| Problem Type | Brute Force | Sliding Window |
|--------------|------------|----------------|
| Sum subarray size k | O(n*k) | O(n) |
| Max in subarray k | O(n*k) | O(n) |
| Longest substring | O(n²) | O(n) |
| Substring matching | O(n*m) | O(n) |

---

## When to Use Sliding Window
✓ Contiguous subarray/substring problems  
✓ Optimization with constraint  
✓ Finding patterns in sequence  
✓ Efficiently track data in window  
✓ Need O(n) instead of O(n²)  

## When NOT to Use
✗ Non-contiguous elements  
✗ Need to modify window size dramatically  
✗ Complex multi-directional moves  
✗ Disconnected constraints  

---

## Common Mistakes
❌ Shrinking too much (removing needed character)  
❌ Not updating result at right time  
❌ Wrong condition for valid window  
❌ Off-by-one errors in window size  
❌ Not resetting frequency maps  

✓ **Fix**: Trace through example step by step

---

## Optimization Patterns

### Pattern 1: Frequency Array Instead of HashMap
```csharp
// For alphabet only
int[] freq = new int[26];
// Instead of Dictionary<char, int>
```

### Pattern 2: Early Termination
```csharp
while (/* condition */ && left < right) {
    // Stop if possible
}
```

### Pattern 3: Storing Indices
```csharp
// Track position of last seen character
// For quick jump instead of shrinking
```
