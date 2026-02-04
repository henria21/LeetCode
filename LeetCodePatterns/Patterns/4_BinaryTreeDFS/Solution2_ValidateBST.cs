using System;
using System.Collections.Generic;

/// <summary>
/// LeetCode 98: Validate Binary Search Tree
/// Medium Difficulty
/// 
/// Problem: Given the root of a binary tree, determine if it is a valid binary search tree (BST).
/// A BST is valid if:
/// - Left subtree values < node value
/// - Right subtree values > node value
/// - Both left and right subtrees are valid BSTs
/// 
/// DFS Approach (Recursive):
/// - Pass valid range (min, max) constraints down the tree
/// - For each node, check if value is within range
/// - For left child, set max = current value
/// - For right child, set min = current value
/// 
/// Time Complexity: O(n) - visit each node once
/// Space Complexity: O(h) - recursion stack depth
/// </summary>
public class ValidateBinarySearchTree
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

    public bool IsValidBST(TreeNode root)
    {
        // Start with infinite bounds
        return ValidateNode(root, long.MinValue, long.MaxValue);
    }

    /// <summary>
    /// Helper function to validate a node with lower and upper bounds
    /// </summary>
    private bool ValidateNode(TreeNode node, long min, long max)
    {
        // Base case: null node is valid
        if (node == null)
            return true;

        // Check if current node violates BST property
        if (node.val <= min || node.val >= max)
            return false;

        // For left subtree: current value becomes the upper bound
        bool leftValid = ValidateNode(node.left, min, node.val);

        // For right subtree: current value becomes the lower bound
        bool rightValid = ValidateNode(node.right, node.val, max);

        // Both subtrees must be valid for this tree to be valid
        return leftValid && rightValid;
    }

    /// <summary>
    /// Alternative iterative DFS using Stack (In-order traversal)
    /// In a valid BST, in-order traversal gives sorted sequence
    /// </summary>
    public bool IsValidBSTIterative(TreeNode root)
    {
        var stack = new Stack<TreeNode>();
        TreeNode current = root;
        long? previous = null;

        // In-order traversal: left -> node -> right
        while (current != null || stack.Count > 0)
        {
            // Go to the left-most node
            while (current != null)
            {
                stack.Push(current);
                current = current.left;
            }

            current = stack.Pop();

            // Check if current value is greater than previous (should be for valid BST)
            if (previous != null && current.val <= previous)
                return false;

            previous = current.val;

            // Visit right subtree
            current = current.right;
        }

        return true;
    }
}
