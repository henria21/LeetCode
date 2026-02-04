using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// LeetCode 207 Variant + Mapping: Course Schedule with Route Mapping
/// Medium Difficulty
/// 
/// Problem: Given courses with prerequisites, detect if there's a cycle AND
/// map the start→end path of each course's dependency chain. Print the complete routes.
/// This combines topological sort with path tracking.
/// 
/// Extended Topological Sort with Path Tracking:
/// - Build graph with adjacency list
/// - Track prerequisites map (start course → end course in chain)
/// - Detect cycle using topological sort
/// - Map out complete paths from each course
/// - Print start→end mappings
/// 
/// Time Complexity: O(V + E + paths)
/// Space Complexity: O(V + E)
/// </summary>
public class CourseScheduleWithRouteMapping
{
    public class CourseRoute
    {
        public int StartCourse { get; set; }
        public int EndCourse { get; set; }
        public List<int> Path { get; set; }

        public CourseRoute()
        {
            Path = new List<int>();
        }

        public override string ToString()
        {
            return $"{StartCourse} -> {EndCourse}: {string.Join(" -> ", Path)}";
        }
    }

    /// <summary>
    /// Check if can finish all courses and return route mappings
    /// </summary>
    public bool CanFinishWithRouteMaps(int numCourses, int[][] prerequisites, out List<CourseRoute> routeMaps)
    {
        routeMaps = new List<CourseRoute>();

        // Build adjacency list: prerequisite → dependent courses
        var adjacencyList = new List<int>[numCourses];
        var inDegree = new int[numCourses];
        var prerequisiteMap = new Dictionary<int, List<int>>();

        for (int i = 0; i < numCourses; i++)
        {
            adjacencyList[i] = new List<int>();
            prerequisiteMap[i] = new List<int>();
        }

        // Add edges and track prerequisites
        foreach (int[] prereq in prerequisites)
        {
            int course = prereq[0];
            int prerequisiteCourse = prereq[1];

            adjacencyList[prerequisiteCourse].Add(course);
            inDegree[course]++;
            prerequisiteMap[course].Add(prerequisiteCourse);
        }

        // Kahn's algorithm for topological sort
        var queue = new Queue<int>();
        for (int i = 0; i < numCourses; i++)
        {
            if (inDegree[i] == 0)
                queue.Enqueue(i);
        }

        int processedCourses = 0;
        var topoOrder = new List<int>();

        while (queue.Count > 0)
        {
            int course = queue.Dequeue();
            topoOrder.Add(course);
            processedCourses++;

            foreach (int dependent in adjacencyList[course])
            {
                inDegree[dependent]--;
                if (inDegree[dependent] == 0)
                    queue.Enqueue(dependent);
            }
        }

        // Check for cycle
        if (processedCourses != numCourses)
            return false;

        // Build route maps: for each course, find its complete dependency path
        for (int course = 0; course < numCourses; course++)
        {
            List<int> fullPath = FindCompletePath(course, prerequisiteMap);
            if (fullPath.Count > 1) // Only add if there's a dependency chain
            {
                var route = new CourseRoute
                {
                    StartCourse = fullPath[fullPath.Count - 1], // First prerequisite
                    EndCourse = course, // Target course
                    Path = fullPath
                };
                routeMaps.Add(route);
            }
        }

        return true;
    }

    /// <summary>
    /// Find complete path from start course to end course
    /// </summary>
    private List<int> FindCompletePath(int course, Dictionary<int, List<int>> prerequisiteMap)
    {
        var path = new List<int> { course };
        var visited = new HashSet<int> { course };

        // DFS to find all prerequisites
        void DFS(int current)
        {
            foreach (int prereq in prerequisiteMap[current])
            {
                if (!visited.Contains(prereq))
                {
                    visited.Add(prereq);
                    path.Add(prereq);
                    DFS(prereq);
                }
            }
        }

        DFS(course);
        path.Reverse(); // Reverse to get path from start to end
        return path;
    }

    /// <summary>
    /// Print all route maps in a formatted way
    /// </summary>
    public void PrintRouteMaps(List<CourseRoute> routeMaps)
    {
        Console.WriteLine("\n=== COURSE DEPENDENCY ROUTES ===");
        Console.WriteLine($"Total routes: {routeMaps.Count}\n");

        foreach (var route in routeMaps)
        {
            Console.WriteLine(route.ToString());
        }

        Console.WriteLine("\n=== SUMMARY ===");
        Console.WriteLine($"Courses can be completed: YES");
        Console.WriteLine($"Total dependency chains: {routeMaps.Count}");
    }
}
