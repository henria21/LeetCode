using System;
using System.Collections.Generic;

/// <summary>
/// LeetCode 19: Remove Nth Node From End of List
/// Medium Difficulty
/// 
/// Problem: Given the head of a linked list, remove the nth node from the end of the list and return its head.
/// Example: 1->2->3->4->5, n=2 should return 1->2->3->5
/// 
/// Two Pointer Approach (Fast & Slow Pointers):
/// - Create dummy node pointing to head (handles edge case of removing first node)
/// - Use two pointers with n-node gap between them
/// - Move both pointers until fast reaches end
/// - Slow pointer will be at node before target
/// - Remove target by connecting: slow.next = slow.next.next
/// 
/// Time Complexity: O(L) where L is length of list
/// Space Complexity: O(1)
/// </summary>
public class RemoveNthNodeFromEnd
{
    public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode(int val = 0, ListNode next = null)
        {
            this.val = val;
            this.next = next;
        }
    }

    public ListNode RemoveNthFromEnd(ListNode head, int n)
    {
        // Create dummy node pointing to head
        // This handles the edge case where we remove the first node
        ListNode dummy = new ListNode(0);
        dummy.next = head;

        // Initialize two pointers
        ListNode fast = dummy;
        ListNode slow = dummy;

        // Move fast pointer n+1 steps ahead
        // This creates a gap of n nodes between slow and fast
        for (int i = 0; i <= n; i++)
        {
            if (fast == null)
                return head; // n is greater than list length
            fast = fast.next;
        }

        // Move both pointers until fast reaches end
        // Slow pointer will be at node before target
        while (fast != null)
        {
            fast = fast.next;
            slow = slow.next;
        }

        // Remove nth node by skipping it
        slow.next = slow.next.next;

        // Return head (dummy.next points to actual head or new first node)
        return dummy.next;
    }

    /// <summary>
    /// Helper to create linked list from array (for testing)
    /// </summary>
    public static ListNode CreateList(int[] values)
    {
        if (values.Length == 0)
            return null;

        ListNode head = new ListNode(values[0]);
        ListNode current = head;

        for (int i = 1; i < values.Length; i++)
        {
            current.next = new ListNode(values[i]);
            current = current.next;
        }

        return head;
    }

    /// <summary>
    /// Helper to print linked list (for testing)
    /// </summary>
    public static void PrintList(ListNode head)
    {
        ListNode current = head;
        while (current != null)
        {
            Console.Write(current.val + " -> ");
            current = current.next;
        }
        Console.WriteLine("null");
    }
}
