using System;
using System.Collections.Generic;

/// <summary>
/// LeetCode 104: Maximum Depth of Binary Tree
/// Easy/Medium Difficulty
/// 
/// Problem: Given the root of a binary tree, return its maximum depth.
/// Maximum depth is the number of nodes along the longest path from root to leaf.
/// 
/// DFS Approach (Recursive):
/// - Recursively find max depth of left and right subtrees
/// - Return 1 + max(left_depth, right_depth)
/// - Base case: null node has depth 0
/// 
/// Time Complexity: O(n) - visit each node once
/// Space Complexity: O(h) - height of tree (recursion stack)
/// </summary>
public class MaximumDepthOfBinaryTree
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

    public int MaxDepth(TreeNode root)
    {
        // Base case: empty subtree has depth 0
        if (root == null)
            return 0;

        // Recursively calculate depth of left subtree
        int leftDepth = MaxDepth(root.left);

        // Recursively calculate depth of right subtree
        int rightDepth = MaxDepth(root.right);

        // Return 1 (current node) + max depth of subtrees
        return 1 + Math.Max(leftDepth, rightDepth);
    }

    /// <summary>
    /// Alternative iterative DFS using Stack (Post-order)
    /// </summary>
    public int MaxDepthIterative(TreeNode root)
    {
        if (root == null)
            return 0;

        // Stack stores tuples of (node, depth)
        var stack = new Stack<(TreeNode node, int depth)>();
        stack.Push((root, 1));
        int maxDepth = 0;

        while (stack.Count > 0)
        {
            var (node, depth) = stack.Pop();
            maxDepth = Math.Max(maxDepth, depth);

            // Push right child first (will be processed after left due to stack LIFO)
            if (node.right != null)
                stack.Push((node.right, depth + 1));

            // Push left child (will be processed first)
            if (node.left != null)
                stack.Push((node.left, depth + 1));
        }

        return maxDepth;
    }
}
