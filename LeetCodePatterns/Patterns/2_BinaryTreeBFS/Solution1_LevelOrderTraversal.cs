using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// LeetCode 102: Binary Tree Level Order Traversal
/// Medium Difficulty
/// 
/// Problem: Given the root of a binary tree, return the level order traversal of its nodes' values.
/// (i.e., from left to right, level by level)
/// 
/// BFS Approach:
/// - Use a Queue to explore nodes level by level
/// - For each level, process all nodes currently in queue
/// - Add children of current level nodes to queue for next level
/// 
/// Time Complexity: O(n) where n is number of nodes
/// Space Complexity: O(w) where w is maximum width of tree
/// </summary>
public class BinaryTreeLevelOrderTraversal
{
    public class TreeNode
    {
        public int val;
        public TreeNode left;
        public TreeNode right;
        public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
        {
            this.val = val;
            this.left = left;
            this.right = right;
        }
    }

    public IList<IList<int>> LevelOrder(TreeNode root)
    {
        var result = new List<IList<int>>();

        // Edge case: empty tree
        if (root == null)
            return result;

        // Queue for BFS traversal
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        // Process each level
        while (queue.Count > 0)
        {
            int levelSize = queue.Count; // Number of nodes at current level
            var currentLevel = new List<int>();

            // Process all nodes at current level
            for (int i = 0; i < levelSize; i++)
            {
                TreeNode node = queue.Dequeue();
                currentLevel.Add(node.val);

                // Add children to queue for next level
                if (node.left != null)
                    queue.Enqueue(node.left);

                if (node.right != null)
                    queue.Enqueue(node.right);
            }

            result.Add(currentLevel);
        }

        return result;
    }
}
