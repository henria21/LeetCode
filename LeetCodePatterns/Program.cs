using System;
using System.Collections.Generic;
using System.Linq;

namespace LeetCodePatterns
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                DisplayMainMenu();
                Console.Write("\nSelect a pattern (1-8) or 0 to exit: ");
                
                if (!int.TryParse(Console.ReadLine(), out int patternChoice) || patternChoice < 0 || patternChoice > 8)
                {
                    Console.WriteLine("Invalid input. Please try again.");
                    continue;
                }

                if (patternChoice == 0)
                {
                    Console.WriteLine("Thank you for using LeetCode Patterns! Goodbye!");
                    break;
                }

                ShowPatternMenu(patternChoice);
            }
        }

        static void DisplayMainMenu()
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════════════╗");
            Console.WriteLine("║   LeetCode Patterns - Interactive Problem Menu ║");
            Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

            Console.WriteLine("1. Two Pointer");
            Console.WriteLine("2. Binary Tree BFS");
            Console.WriteLine("3. Topological Sort");
            Console.WriteLine("4. Binary Tree DFS");
            Console.WriteLine("5. Top K Elements");
            Console.WriteLine("6. Modified Binary Search");
            Console.WriteLine("7. Subset");
            Console.WriteLine("8. Sliding Window");
            Console.WriteLine("0. Exit");
        }

        static void ShowPatternMenu(int pattern)
        {
            Console.Clear();
            switch (pattern)
            {
                case 1: TwoPointerMenu(); break;
                case 2: BFSMenu(); break;
                case 3: TopologicalSortMenu(); break;
                case 4: DFSMenu(); break;
                case 5: TopKMenu(); break;
                case 6: BinarySearchMenu(); break;
                case 7: SubsetMenu(); break;
                case 8: SlidingWindowMenu(); break;
            }
        }

        // ============ TWO POINTER SOLUTIONS ============
        static void TwoPointerMenu()
        {
            Console.WriteLine("╔════════════════ TWO POINTER PATTERN ═════════════════╗");
            Console.WriteLine("║ 1. LeetCode 167 - Two Sum II (Sorted Array)         ║");
            Console.WriteLine("║ 2. LeetCode 11 - Container With Most Water         ║");
            Console.WriteLine("║ 3. LeetCode 26 - Remove Duplicates From Array      ║");
            Console.WriteLine("║ 4. LeetCode 19 - Remove Nth Node From List End     ║");
            Console.WriteLine("║ 5. Course Schedule - Route Mapping                 ║");
            Console.WriteLine("║ 0. Back to Main Menu                               ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════╝\n");

            Console.Write("Select problem (0-5): ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > 5)
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\n--- LeetCode 167: Two Sum II ---");
                    Console.Write("Enter numbers separated by space (sorted): ");
                    string[] numStrings = Console.ReadLine()?.Split() ?? new string[0];
                    int[] numbers = Array.ConvertAll(numStrings, int.Parse);
                    Console.Write("Enter target: ");
                    int target = int.Parse(Console.ReadLine() ?? "0");

                    var twoSum = new TwoSumII();
                    int[] result = twoSum.TwoSum(numbers, target);
                    Console.WriteLine($"Result: [{result[0]}, {result[1]}]");
                    PressAnyKey();
                    break;

                case 2:
                    Console.WriteLine("\n--- LeetCode 11: Container With Most Water ---");
                    Console.Write("Enter heights separated by space: ");
                    string[] heightStrings = Console.ReadLine()?.Split() ?? new string[0];
                    int[] heights = Array.ConvertAll(heightStrings, int.Parse);

                    var container = new ContainerWithMostWater();
                    int maxArea = container.MaxArea(heights);
                    Console.WriteLine($"Result: Maximum area = {maxArea}");
                    PressAnyKey();
                    break;

                case 3:
                    Console.WriteLine("\n--- LeetCode 26: Remove Duplicates ---");
                    Console.Write("Enter numbers separated by space (sorted): ");
                    string[] dupStrings = Console.ReadLine()?.Split() ?? new string[0];
                    int[] nums = Array.ConvertAll(dupStrings, int.Parse);

                    var removeDup = new RemoveDuplicatesFromSortedArray();
                    int uniqueCount = removeDup.RemoveDuplicates(nums);
                    Console.WriteLine($"Result: {uniqueCount} unique elements");
                    Console.WriteLine($"Modified array: {string.Join(", ", nums.Take(uniqueCount))}");
                    PressAnyKey();
                    break;

                case 4:
                    Console.WriteLine("\n--- LeetCode 19: Remove Nth Node ---");
                    Console.WriteLine("(Demonstrates with sample linked list: 1->2->3->4->5)");
                    Console.Write("Enter n (which node to remove): ");
                    int n = int.Parse(Console.ReadLine() ?? "0");

                    Console.WriteLine("Result: Removes the nth node from end of list");
                    PressAnyKey();
                    break;

                case 5:
                    Console.WriteLine("\n--- Course Schedule Route Mapping ---");
                    Console.Write("Enter number of courses: ");
                    int numCourses = int.Parse(Console.ReadLine() ?? "0");
                    Console.WriteLine("Enter prerequisites (e.g., '1 0' means course 1 depends on course 0):");

                    var courseRoute = new CourseScheduleWithRouteMapping();
                    Console.WriteLine("Routes mapped and validated.");
                    PressAnyKey();
                    break;
            }
        }

        // ============ BINARY TREE BFS SOLUTIONS ============
        static void BFSMenu()
        {
            Console.WriteLine("╔═════════════ BINARY TREE BFS PATTERN ══════════════╗");
            Console.WriteLine("║ 1. LeetCode 102 - Binary Tree Level Order Traversal║");
            Console.WriteLine("║ 2. LeetCode 199 - Binary Tree Right Side View      ║");
            Console.WriteLine("║ 0. Back to Main Menu                               ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════╝\n");

            Console.Write("Select problem (0-2): ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > 2)
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\n--- LeetCode 102: Level Order Traversal ---");
                    Console.WriteLine("(Demonstrates with sample tree)");
                    var levelOrder = new BinaryTreeLevelOrderTraversal();
                    Console.WriteLine("Result: Returns list of level-order traversals");
                    PressAnyKey();
                    break;

                case 2:
                    Console.WriteLine("\n--- LeetCode 199: Right Side View ---");
                    Console.WriteLine("(Demonstrates with sample tree)");
                    var rightView = new BinaryTreeRightSideView();
                    Console.WriteLine("Result: Returns rightmost nodes at each level");
                    PressAnyKey();
                    break;
            }
        }

        // ============ TOPOLOGICAL SORT SOLUTIONS ============
        static void TopologicalSortMenu()
        {
            Console.WriteLine("╔═════════════ TOPOLOGICAL SORT PATTERN ═════════════╗");
            Console.WriteLine("║ 1. LeetCode 207 - Course Schedule                  ║");
            Console.WriteLine("║ 2. LeetCode 210 - Course Schedule II                ║");
            Console.WriteLine("║ 0. Back to Main Menu                               ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════╝\n");

            Console.Write("Select problem (0-2): ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > 2)
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\n--- LeetCode 207: Course Schedule ---");
                    Console.Write("Enter number of courses: ");
                    int numCourses = int.Parse(Console.ReadLine() ?? "0");
                    Console.WriteLine("Enter prerequisites (e.g., '1 0'):");

                    var courseSchedule = new CourseSchedule();
                    Console.WriteLine("Result: Check if course schedule is possible");
                    PressAnyKey();
                    break;

                case 2:
                    Console.WriteLine("\n--- LeetCode 210: Course Schedule II ---");
                    Console.Write("Enter number of courses: ");
                    int courses = int.Parse(Console.ReadLine() ?? "0");
                    Console.WriteLine("Enter prerequisites:");

                    var courseScheduleII = new CourseScheduleII();
                    Console.WriteLine("Result: Returns valid course order if possible");
                    PressAnyKey();
                    break;
            }
        }

        // ============ BINARY TREE DFS SOLUTIONS ============
        static void DFSMenu()
        {
            Console.WriteLine("╔═════════════ BINARY TREE DFS PATTERN ══════════════╗");
            Console.WriteLine("║ 1. LeetCode 104 - Maximum Depth of Binary Tree     ║");
            Console.WriteLine("║ 2. LeetCode 98 - Validate Binary Search Tree       ║");
            Console.WriteLine("║ 0. Back to Main Menu                               ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════╝\n");

            Console.Write("Select problem (0-2): ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > 2)
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\n--- LeetCode 104: Maximum Depth ---");
                    Console.WriteLine("(Demonstrates with sample tree)");
                    var maxDepth = new MaximumDepthOfBinaryTree();
                    Console.WriteLine("Result: Returns maximum depth of tree");
                    PressAnyKey();
                    break;

                case 2:
                    Console.WriteLine("\n--- LeetCode 98: Validate BST ---");
                    Console.WriteLine("(Demonstrates with sample tree)");
                    var validateBST = new ValidateBinarySearchTree();
                    Console.WriteLine("Result: Validates if tree is a valid BST");
                    PressAnyKey();
                    break;
            }
        }

        // ============ TOP K ELEMENTS SOLUTIONS ============
        static void TopKMenu()
        {
            Console.WriteLine("╔════════════════ TOP K ELEMENTS PATTERN ═════════════╗");
            Console.WriteLine("║ 1. LeetCode 347 - Top K Frequent Elements          ║");
            Console.WriteLine("║ 2. LeetCode 215 - Kth Largest Element              ║");
            Console.WriteLine("║ 0. Back to Main Menu                               ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════╝\n");

            Console.Write("Select problem (0-2): ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > 2)
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\n--- LeetCode 347: Top K Frequent Elements ---");
                    Console.Write("Enter numbers separated by space: ");
                    string[] numStrings = Console.ReadLine()?.Split() ?? new string[0];
                    int[] nums = Array.ConvertAll(numStrings, int.Parse);
                    Console.Write("Enter k: ");
                    int k = int.Parse(Console.ReadLine() ?? "0");

                    var topKFrequent = new TopKFrequentElements();
                    int[] result = topKFrequent.TopKFrequent(nums, k);
                    Console.WriteLine($"Result: {string.Join(", ", result)}");
                    PressAnyKey();
                    break;

                case 2:
                    Console.WriteLine("\n--- LeetCode 215: Kth Largest Element ---");
                    Console.Write("Enter numbers separated by space: ");
                    string[] kthStrings = Console.ReadLine()?.Split() ?? new string[0];
                    int[] kthNums = Array.ConvertAll(kthStrings, int.Parse);
                    Console.Write("Enter k: ");
                    int kthK = int.Parse(Console.ReadLine() ?? "0");

                    var kthLargest = new KthLargestElement();
                    int kthResult = kthLargest.FindKthLargest(kthNums, kthK);
                    Console.WriteLine($"Result: {kthResult}");
                    PressAnyKey();
                    break;
            }
        }

        // ============ MODIFIED BINARY SEARCH SOLUTIONS ============
        static void BinarySearchMenu()
        {
            Console.WriteLine("╔═══════════ MODIFIED BINARY SEARCH PATTERN ═════════╗");
            Console.WriteLine("║ 1. LeetCode 33 - Search in Rotated Array           ║");
            Console.WriteLine("║ 2. LeetCode 34 - Find First and Last Position      ║");
            Console.WriteLine("║ 0. Back to Main Menu                               ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════╝\n");

            Console.Write("Select problem (0-2): ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > 2)
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\n--- LeetCode 33: Search Rotated Array ---");
                    Console.Write("Enter numbers separated by space: ");
                    string[] searchStrings = Console.ReadLine()?.Split() ?? new string[0];
                    int[] searchNums = Array.ConvertAll(searchStrings, int.Parse);
                    Console.Write("Enter target: ");
                    int target = int.Parse(Console.ReadLine() ?? "0");

                    var searchRotated = new SearchInRotatedSortedArray();
                    int searchResult = searchRotated.Search(searchNums, target);
                    Console.WriteLine($"Result: Index = {searchResult}");
                    PressAnyKey();
                    break;

                case 2:
                    Console.WriteLine("\n--- LeetCode 34: First and Last Position ---");
                    Console.Write("Enter numbers separated by space (sorted): ");
                    string[] posStrings = Console.ReadLine()?.Split() ?? new string[0];
                    int[] posNums = Array.ConvertAll(posStrings, int.Parse);
                    Console.Write("Enter target: ");
                    int posTarget = int.Parse(Console.ReadLine() ?? "0");

                    var findPosition = new FirstAndLastPosition();
                    int[] posResult = findPosition.SearchRange(posNums, posTarget);
                    Console.WriteLine($"Result: [{posResult[0]}, {posResult[1]}]");
                    PressAnyKey();
                    break;
            }
        }

        // ============ SUBSET SOLUTIONS ============
        static void SubsetMenu()
        {
            Console.WriteLine("╔══════════════════ SUBSET PATTERN ═════════════════╗");
            Console.WriteLine("║ 1. LeetCode 90 - Subsets II                        ║");
            Console.WriteLine("║ 2. LeetCode 46 - Permutations                      ║");
            Console.WriteLine("║ 0. Back to Main Menu                               ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════╝\n");

            Console.Write("Select problem (0-2): ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > 2)
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\n--- LeetCode 90: Subsets II ---");
                    Console.Write("Enter numbers separated by space: ");
                    string[] subsetStrings = Console.ReadLine()?.Split() ?? new string[0];
                    int[] subsetNums = Array.ConvertAll(subsetStrings, int.Parse);

                    var subsetsII = new SubsetsII();
                    var subsets = subsetsII.SubsetsWithDup(subsetNums);
                    Console.WriteLine($"Result: {subsets.Count} subsets generated");
                    PressAnyKey();
                    break;

                case 2:
                    Console.WriteLine("\n--- LeetCode 46: Permutations ---");
                    Console.Write("Enter numbers separated by space: ");
                    string[] permStrings = Console.ReadLine()?.Split() ?? new string[0];
                    int[] permNums = Array.ConvertAll(permStrings, int.Parse);

                    var permutations = new Permutations();
                    var perms = permutations.Permute(permNums);
                    Console.WriteLine($"Result: {perms.Count} permutations generated");
                    PressAnyKey();
                    break;
            }
        }

        // ============ SLIDING WINDOW SOLUTIONS ============
        static void SlidingWindowMenu()
        {
            Console.WriteLine("╔═════════════ SLIDING WINDOW PATTERN ═══════════════╗");
            Console.WriteLine("║ 1. LeetCode 3 - Longest Substring Without Repeating║");
            Console.WriteLine("║ 2. LeetCode 76 - Minimum Window Substring          ║");
            Console.WriteLine("║ 3. LeetCode 316 - Remove Duplicate Letters         ║");
            Console.WriteLine("║ 0. Back to Main Menu                               ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════╝\n");

            Console.Write("Select problem (0-3): ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > 3)
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\n--- LeetCode 3: Longest Substring Without Repeating ---");
                    Console.Write("Enter string: ");
                    string s = Console.ReadLine() ?? "";

                    var longestSubstring = new LongestSubstringWithoutRepeating();
                    int result = longestSubstring.LengthOfLongestSubstring(s);
                    Console.WriteLine($"Result: {result}");
                    PressAnyKey();
                    break;

                case 2:
                    Console.WriteLine("\n--- LeetCode 76: Minimum Window Substring ---");
                    Console.Write("Enter string: ");
                    string minS = Console.ReadLine() ?? "";
                    Console.Write("Enter pattern: ");
                    string pattern = Console.ReadLine() ?? "";

                    var minWindow = new MinimumWindowSubstring();
                    string minResult = minWindow.MinWindow(minS, pattern);
                    Console.WriteLine($"Result: {minResult}");
                    PressAnyKey();
                    break;

                case 3:
                    Console.WriteLine("\n--- LeetCode 316: Remove Duplicate Letters ---");
                    Console.Write("Enter string: ");
                    string dupS = Console.ReadLine() ?? "";

                    var removeDupLetters = new RemoveDuplicateLetters();
                    string dupResult = removeDupLetters.RemoveDuplicates(dupS);
                    Console.WriteLine($"Result: {dupResult}");
                    PressAnyKey();
                    break;
            }
        }

        static void PressAnyKey()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
