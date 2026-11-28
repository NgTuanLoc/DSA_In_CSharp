namespace DSA.LeetCode.LinkedList;

public static class ReversingLinkedList
{
    public static ListNode? ReverseLinkedList(ListNode head)
    {
        ListNode? prev = null;
        ListNode? current = head;

        while (current != null)
        {
            var next = current.Next; // save the rest of the list
            current.Next = prev;     // reverse the link
            prev = current;          // move prev forward
            current = next;          // move current forward
        }

        return prev; // prev is the new head
    }

    // https://leetcode.com/problems/swap-nodes-in-pairs/
    public static ListNode? SwapPairs(ListNode? head)
    {
        if (head?.Next == null) return head;

        var newHead = head.Next;
        ListNode? prev = null;

        while (head?.Next != null)
        {
            prev?.Next = head.Next;
            prev = head;

            var next = head.Next.Next;
            head.Next.Next = head;
            head.Next = next;
            head = next;
        }

        return newHead;
    }

    // https://leetcode.com/problems/reverse-linked-list-ii/
    public static ListNode ReverseBetween(ListNode head, int left, int right)
    {
        if (left == right) return head;

        var dummy = new ListNode(0) { Next = head };
        var prev = dummy;

        for (var i = 1; i < left; i++)
        {
            prev = prev.Next!;
        }

        // Repeatedly move the node after curr to the front of the sub-list.
        var curr = prev.Next!;
        for (var i = left; i < right; i++)
        {
            var next = curr.Next!;
            curr.Next = next.Next;
            next.Next = prev.Next;
            prev.Next = next;
        }

        return dummy.Next!;
    }

    // https://leetcode.com/problems/palindrome-linked-list/
    public static bool IsPalindrome(ListNode head)
    {
        // Build a reversed copy, then compare it with the original node by node.
        ListNode? reversed = null;
        for (var node = head; node != null; node = node.Next)
        {
            reversed = new ListNode(node.Value) { Next = reversed };
        }

        for (var node = head; node != null; node = node.Next)
        {
            if (node.Value != reversed!.Value) return false;
            reversed = reversed.Next;
        }

        return true;
    }

    // https://leetcode.com/problems/reverse-nodes-in-even-length-groups/
    public static ListNode ReverseEvenLengthGroups(ListNode head)
    {
        var dummy = new ListNode(0) { Next = head };
        var prev = dummy;
        var groupLength = 1;

        while (prev.Next != null)
        {
            // The last group may be shorter than groupLength.
            var actualLength = 0;
            for (var node = prev.Next; node != null && actualLength < groupLength; node = node.Next)
            {
                actualLength++;
            }

            if (actualLength % 2 == 0)
            {
                var groupPrev = prev.Next;
                var groupCurr = groupPrev.Next;

                for (var i = 1; i < actualLength; i++)
                {
                    var next = groupCurr!.Next;
                    groupCurr.Next = groupPrev;
                    groupPrev = groupCurr;
                    groupCurr = next;
                }

                // Reconnect the reversed group with the rest of the list.
                var tail = prev.Next;
                prev.Next = groupPrev;
                tail.Next = groupCurr;
                prev = tail;
            }
            else
            {
                for (var i = 0; i < actualLength; i++)
                {
                    prev = prev.Next!;
                }
            }

            groupLength++;
        }

        return dummy.Next!;
    }

    // https://leetcode.com/problems/maximum-twin-sum-of-a-linked-list/
    public static int PairSum(ListNode head)
    {
        // Find the middle with fast and slow pointers.
        var slow = head;
        var fast = head;

        while (fast?.Next != null)
        {
            slow = slow.Next!;
            fast = fast.Next.Next;
        }

        // Reverse the second half in place.
        ListNode? prev = null;
        ListNode? curr = slow;

        while (curr != null)
        {
            var next = curr.Next;
            curr.Next = prev;
            prev = curr;
            curr = next;
        }

        // Walk both halves together; twins meet at the same step.
        var max = 0;
        var firstHalf = head;

        for (var secondHalf = prev; secondHalf != null; secondHalf = secondHalf.Next)
        {
            max = Math.Max(max, firstHalf.Value + secondHalf.Value);
            firstHalf = firstHalf.Next!;
        }

        return max;
    }

    // https://leetcode.com/problems/remove-linked-list-elements/
    public static ListNode? RemoveElements(ListNode? head, int val)
    {
        var dummy = new ListNode(0) { Next = head };
        var prev = dummy;

        while (prev.Next != null)
        {
            if (prev.Next.Value == val) prev.Next = prev.Next.Next;
            else prev = prev.Next;
        }

        return dummy.Next;
    }

    // https://leetcode.com/problems/convert-binary-number-in-a-linked-list-to-integer/
    public static int GetDecimalValue(ListNode head)
    {
        var sum = 0;

        for (var node = head; node != null; node = node.Next)
        {
            sum = sum * 2 + node.Value;
        }

        return sum;
    }

    // https://leetcode.com/problems/odd-even-linked-list/
    public static ListNode? OddEvenList(ListNode head)
    {
        if (head?.Next == null) return head;

        var odd = head;
        var even = head.Next;
        var evenHead = even;

        while (even?.Next != null)
        {
            odd.Next = even.Next;
            odd = odd.Next;
            even.Next = odd.Next;
            even = even.Next;
        }

        odd.Next = evenHead;
        return head;
    }
}
