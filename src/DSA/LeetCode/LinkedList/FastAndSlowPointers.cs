namespace DSA.LeetCode.LinkedList;

// Fast and slow pointers: move one pointer two steps for every step of the other, so when the fast one
// reaches the end the slow one is in the middle (and in a cycle the fast one eventually laps the slow one).
public static class FastAndSlowPointers
{
    // Example 1: Given the head of a linked list with an odd number of nodes, return the value of the middle node.
    // e.g. 1 -> 2 -> 3 -> 4 -> 5 returns 3.
    public static int GetMiddle(ListNode head)
    {
        var length = 0;
        for (var node = head; node != null; node = node.Next) length++;

        var middle = head;
        for (var i = 0; i < length / 2; i++) middle = middle.Next!;

        return middle.Value;
    }

    // Example 2: 141. Linked List Cycle
    // Given the head of a linked list, determine if the linked list has a cycle.
    public static bool HasCycle(ListNode head)
    {
        var slow = head;
        var fast = head;

        while (fast?.Next != null)
        {
            slow = slow!.Next;
            fast = fast.Next.Next;
            if (slow == fast) return true;
        }

        return false;
    }

    public static bool HasCycleWithHashSet(ListNode? head)
    {
        HashSet<ListNode> seen = [];

        for (var node = head; node != null; node = node.Next)
        {
            if (!seen.Add(node)) return true;
        }

        return false;
    }

    // Example 3: Given the head of a linked list and an integer k, return the k-th node from the end.
    // e.g. 1 -> 2 -> 3 -> 4 -> 5 and k = 2 returns the node with value 4.
    public static ListNode? FindNode(ListNode head, int k)
    {
        // Give fast a k-node head start; when it falls off the end, slow is k nodes from the end.
        ListNode? slow = head;
        ListNode? fast = head;

        for (var i = 0; i < k; i++)
        {
            fast = fast?.Next;
        }

        while (fast != null)
        {
            fast = fast.Next;
            slow = slow!.Next;
        }

        return slow;
    }

    // https://leetcode.com/problems/middle-of-the-linked-list/
    public static ListNode MiddleNode(ListNode head)
    {
        var length = 0;
        for (var node = head; node != null; node = node.Next) length++;

        var middle = head;
        for (var i = 0; i < length / 2; i++) middle = middle.Next!;

        return middle;
    }

    // https://leetcode.com/problems/remove-duplicates-from-sorted-list/
    public static ListNode DeleteDuplicates(ListNode head)
    {
        var current = head;

        while (current?.Next != null)
        {
            if (current.Next.Value == current.Value) current.Next = current.Next.Next;
            else current = current.Next;
        }

        return head;
    }

    // https://leetcode.com/problems/delete-the-middle-node-of-a-linked-list/
    public static ListNode? DeleteMiddle(ListNode head)
    {
        if (head?.Next == null) return null;

        var slow = head;
        var fast = head;
        var prev = head;

        while (fast?.Next != null)
        {
            prev = slow;
            slow = slow.Next!;
            fast = fast.Next.Next;
        }

        prev.Next = slow.Next;
        return head;
    }

    // https://leetcode.com/problems/remove-nth-node-from-end-of-list/
    public static ListNode? RemoveNthFromEnd(ListNode head, int n)
    {
        var dummy = new ListNode(0) { Next = head };
        ListNode? fast = dummy;
        var slow = dummy;

        // Move fast n + 1 steps ahead, so slow stops right before the node to remove.
        for (var i = 0; i <= n; i++)
        {
            fast = fast!.Next;
        }

        while (fast != null)
        {
            slow = slow.Next!;
            fast = fast.Next;
        }

        slow.Next = slow.Next?.Next;
        return dummy.Next;
    }

    // https://leetcode.com/problems/remove-duplicates-from-sorted-list-ii/
    public static ListNode? DeleteDuplicatesSecond(ListNode head)
    {
        // A dummy node in front of head handles the case where head itself has to be removed.
        var dummy = new ListNode(0) { Next = head };
        var prev = dummy;
        ListNode? current = head;

        while (current != null)
        {
            if (current.Next != null && current.Value == current.Next.Value)
            {
                var duplicate = current.Value;
                while (current != null && current.Value == duplicate)
                {
                    current = current.Next;
                }

                prev.Next = current;
            }
            else
            {
                prev = current;
                current = current.Next;
            }
        }

        return dummy.Next;
    }

    // https://leetcode.com/problems/swapping-nodes-in-a-linked-list/
    public static ListNode SwapNodes(ListNode head, int k)
    {
        var dummy = new ListNode(0) { Next = head };

        // first = k-th node from the start
        var first = head;
        for (var i = 1; i < k; i++)
        {
            first = first.Next!;
        }

        // second = k-th node from the end: walk a runner from first to the last node.
        var second = head;
        for (var runner = first; runner.Next != null; runner = runner.Next)
        {
            second = second.Next!;
        }

        if (first == second) return head;

        // Find the nodes in front of first and second.
        ListNode? prev1 = null;
        ListNode? prev2 = null;
        for (var current = dummy; current.Next != null; current = current.Next)
        {
            if (current.Next == first) prev1 = current;
            if (current.Next == second) prev2 = current;
        }

        prev1!.Next = second;
        prev2!.Next = first;
        (first.Next, second.Next) = (second.Next, first.Next);

        return dummy.Next!;
    }
}
