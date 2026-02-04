using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// LeetCode 207: Course Schedule
/// Medium Difficulty
/// 
/// Problem: There are numCourses courses labeled 0 to numCourses - 1 and prerequisites.
/// To take course A, you must take course B first. Return true if you can finish all courses.
/// 
/// Topological Sort with Kahn's Algorithm (In-degree approach):
/// - Build graph and count in-degrees
/// - Start with nodes having 0 in-degree (no dependencies)
/// - Process node and remove its edges
/// - If all nodes processed, cycle doesn't exist
/// 
/// Time Complexity: O(V + E) where V = courses, E = prerequisites
/// Space Complexity: O(V + E) for graph and queue
/// </summary>
public class CourseSchedule
{
    public bool CanFinish(int numCourses, int[][] prerequisites)
    {
        // Edge case: no prerequisites
        if (prerequisites.Length == 0)
            return true;

        // Step 1: Build adjacency list and in-degree array
        var adjacencyList = new List<int>[numCourses];
        var inDegree = new int[numCourses];

        for (int i = 0; i < numCourses; i++)
            adjacencyList[i] = new List<int>();

        // Add edges: if [a, b], then b -> a (must take b before a)
        foreach (int[] prerequisite in prerequisites)
        {
            int course = prerequisite[0];
            int prerequisiteCourse = prerequisite[1];

            adjacencyList[prerequisiteCourse].Add(course);
            inDegree[course]++;
        }

        // Step 2: Find all nodes with 0 in-degree
        var queue = new Queue<int>();
        for (int i = 0; i < numCourses; i++)
        {
            if (inDegree[i] == 0)
                queue.Enqueue(i);
        }

        // Step 3: Process nodes with 0 in-degree
        int processedCourses = 0;

        while (queue.Count > 0)
        {
            int course = queue.Dequeue();
            processedCourses++;

            // Reduce in-degree for dependent courses
            foreach (int dependent in adjacencyList[course])
            {
                inDegree[dependent]--;

                // If in-degree becomes 0, add to queue
                if (inDegree[dependent] == 0)
                    queue.Enqueue(dependent);
            }
        }

        // If all courses processed, no cycle exists
        return processedCourses == numCourses;
    }
}
