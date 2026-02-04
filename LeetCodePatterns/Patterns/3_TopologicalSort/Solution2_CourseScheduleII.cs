using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// LeetCode 210: Course Schedule II
/// Medium Difficulty
/// 
/// Problem: There are numCourses courses labeled 0 to numCourses - 1 and prerequisites.
/// Return a valid order to take all courses. If impossible (cycle exists), return empty array.
/// 
/// Topological Sort with Kahn's Algorithm:
/// - Similar to Course Schedule, but we collect the order
/// - Build graph with in-degrees
/// - Process nodes in order of 0 in-degree
/// - Collect processed nodes in order
/// 
/// Time Complexity: O(V + E)
/// Space Complexity: O(V + E)
/// </summary>
public class CourseScheduleII
{
    public int[] FindOrder(int numCourses, int[][] prerequisites)
    {
        // Edge case: single course
        if (numCourses == 1)
            return new int[] { 0 };

        // Step 1: Build adjacency list and calculate in-degrees
        var adjacencyList = new List<int>[numCourses];
        var inDegree = new int[numCourses];

        for (int i = 0; i < numCourses; i++)
            adjacencyList[i] = new List<int>();

        // Build graph: prerequisite[1] -> prerequisite[0]
        foreach (int[] prerequisite in prerequisites)
        {
            int course = prerequisite[0];
            int prerequisiteCourse = prerequisite[1];

            adjacencyList[prerequisiteCourse].Add(course);
            inDegree[course]++;
        }

        // Step 2: Add all courses with 0 in-degree to queue
        var queue = new Queue<int>();
        for (int i = 0; i < numCourses; i++)
        {
            if (inDegree[i] == 0)
                queue.Enqueue(i);
        }

        // Step 3: Process courses and maintain order
        var result = new List<int>();

        while (queue.Count > 0)
        {
            int course = queue.Dequeue();
            result.Add(course);

            // For each course that depends on current course
            foreach (int nextCourse in adjacencyList[course])
            {
                inDegree[nextCourse]--;

                // When in-degree becomes 0, it can be taken
                if (inDegree[nextCourse] == 0)
                    queue.Enqueue(nextCourse);
            }
        }

        // If we processed all courses, return the order; otherwise cycle exists
        return result.Count == numCourses ? result.ToArray() : new int[] { };
    }
}
