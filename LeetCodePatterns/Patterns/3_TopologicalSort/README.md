# Topological Sort Pattern

## Overview
Topological sorting arranges nodes in a directed acyclic graph (DAG) such that for every directed edge u→v, node u comes before node v. This pattern is essential for:
- Detecting cycles in directed graphs
- Finding valid ordering of dependent tasks
- Resolving dependencies
- Processing tasks in valid order

## Key Concepts
- **Directed Acyclic Graph (DAG)**: No cycles allowed
- **In-degree**: Number of incoming edges to a node
- **Out-degree**: Number of outgoing edges from a node
- **Kahn's Algorithm**: In-degree based topological sort

## Two Main Algorithms

### 1. Kahn's Algorithm (In-degree based)
- Uses Queue and in-degree array
- Efficient for cycle detection
- Returns order explicitly

### 2. DFS Algorithm (Out-degree based)
- Uses recursion/Stack
- Can be more intuitive for some
- Requires post-order processing

---

## Solution 1: Course Schedule (LeetCode 207)

### Problem Statement
Given courses with prerequisites, determine if all courses can be completed (cycle detection).

### Approach (Kahn's Algorithm)
1. Build adjacency list: prerequisite → dependent courses
2. Calculate in-degree for each course
3. Add all courses with 0 in-degree to Queue (can be taken immediately)
4. Process queue:
   - Remove course from queue
   - Decrease in-degree of dependent courses
   - Add dependent to queue if its in-degree becomes 0
5. If all courses processed, no cycle exists

### Why It Works
- Courses with in-degree 0 have no dependencies (can be taken)
- After taking a course, dependent courses' in-degree decreases
- If cycle exists, no course will reach in-degree 0
- Final count < total courses means cycle exists

### Complexity Analysis
- **Time**: O(V + E) - each vertex and edge visited once
- **Space**: O(V + E) - adjacency list and in-degree array

### Example
```
numCourses = 4
prerequisites = [[1,0], [2,0], [3,1], [3,2]]

Dependencies:
0 → 1 → 3
0 → 2 ↗

In-degrees: [0, 1, 1, 2]

Process:
1. Queue: [0], processed: 0
2. Remove 0: courses [1,2] depend on 0
   - Decrease in-degree of 1,2: [0, 0, 0, 2]
   - Add 1,2 to queue: Queue: [1,2]
3. Remove 1: course 3 depends on 1
   - Decrease in-degree of 3: [0, 0, 0, 1]
   - 3's in-degree not 0, don't add
4. Remove 2: course 3 depends on 2
   - Decrease in-degree of 3: [0, 0, 0, 0]
   - Add 3 to queue: Queue: [3]
5. Remove 3: no dependents

Processed 4 courses → Can finish all courses = true
```

---

## Solution 2: Course Schedule II (LeetCode 210)

### Problem Statement
Return valid order to complete all courses. If impossible (cycle), return empty array.

### Approach
- Same as Course Schedule, but collect courses in processing order
- The order courses are added to result is the valid completion order
- If fewer courses processed than total, cycle exists

### Key Difference from Solution 1
- Builds the actual **order** of courses
- Returns empty array if cycle detected (not boolean)
- More practical for understanding dependencies

### Complexity Analysis
- **Time**: O(V + E)
- **Space**: O(V + E)

### Example
```
numCourses = 3
prerequisites = [[0,1], [0,2], [1,2]]

Dependency graph:
2 → 1 → 0

In-degrees: [2, 1, 0]

Process:
1. Queue: [2], result: []
   - Remove 2: decrements in-degrees of 1
   - result: [2], in-degrees: [2, 0, 0]
   - Add 1 to queue: Queue: [1]

2. Remove 1: decrements in-degrees of 0
   - result: [2, 1], in-degrees: [1, 0, 0]
   - 0's in-degree not 0 yet, don't add

3. Remove 0: no dependents... wait, that's wrong

Actually:
In-degrees: [2, 1, 0]
Queue starts with [2]
Remove 2: dependent is 1 and 0
  - Decrement 1: [2, 0, 0]
  - Decrement 0: [1, 0, 0]
  - Add 1 to queue

Result: [2, 1, 0] (reverse dependency order)
```

---

## Cycle Detection
- **Cycle exists if**: `processedNodes < totalNodes` after Kahn's algorithm
- **Why**: If cycle exists, no node reaches in-degree 0, so not all nodes processed

---

## Common Topological Sort Problems
- ✓ Course prerequisites (schedule courses)
- ✓ Alien dictionary (word ordering)
- ✓ Build dependency graph
- ✓ Task scheduling with dependencies
- ✓ Compiler dependency resolution
- ✓ Package manager dependency resolution

## Implementation Tips
1. **Graph Representation**: Use adjacency list for sparse graphs
2. **In-degree Calculation**: Count incoming edges accurately
3. **Queue Initialization**: Start with all 0 in-degree nodes
4. **Edge Removal**: Update in-degrees correctly
5. **Cycle Detection**: Compare processed count with total count

## Kahn's Algorithm Steps
1. Calculate in-degree for each node
2. Enqueue all nodes with in-degree 0
3. While queue not empty:
   - Dequeue node, add to result
   - For each outgoing edge (node → neighbor):
     - Decrease in-degree of neighbor
     - If neighbor's in-degree == 0, enqueue it
4. If result.size() == n, valid topological order exists
5. Otherwise, cycle detected

## When to Use Topological Sort
✓ Problem involves dependencies  
✓ Need to detect cycles in directed graph  
✓ Must order tasks respecting constraints  
✓ Resolving package/build dependencies  
✓ Prerequisite checking  
