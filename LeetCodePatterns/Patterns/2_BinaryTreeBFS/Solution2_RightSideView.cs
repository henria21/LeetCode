using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// LeetCode 199: Binary Tree Right Side View
/// Medium Difficulty
/// 
/// Problem: Given the root of a binary tree, imagine yourself standing on the right side of it,
/// return the values of the nodes you can see ordered from top to bottom.
/// 
/// BFS Approach:
/// - Traverse tree level by level using Queue
/// - For each level, the rightmost node is the one visible from right side
/// - Collect the value of the last node in each level
/// 
/// Time Complexity: O(n) where n is number of nodes
/// Space Complexity: O(w) where w is maximum width of tree
/// </summary>
public class BinaryTreeRightSideView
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

    public IList<int> RightSideView(TreeNode root)
    {
        var result = new List<int>();

        // Edge case: empty tree
        if (root == null)
            return result;

        // Queue for level-order traversal
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        // BFS traversal level by level
        while (queue.Count > 0)
        {
            int levelSize = queue.Count;

            // Process all nodes at current level
            for (int i = 0; i < levelSize; i++)
            {
                TreeNode node = queue.Dequeue();

                // The last node in each level is visible from right side
                if (i == levelSize - 1)
                {
                    result.Add(node.val);
                }

                // Add children to queue for next level
                if (node.left != null)
                    queue.Enqueue(node.left);

                if (node.right != null)
                    queue.Enqueue(node.right);
            }
        }

        return result;
    }
}
