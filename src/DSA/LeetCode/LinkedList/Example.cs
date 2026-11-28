using static DSA.Utils;

namespace DSA.LeetCode.LinkedList;

public static class LinkedListExample
{
    public static void Run()
    {
        Header("Fast and slow pointers");
        Print(FastAndSlowPointers.GetMiddle(BuildLinkedList([1, 2, 3, 4, 5])));
        Print(FastAndSlowPointers.HasCycle(BuildListWithCycle()));
        Print(FastAndSlowPointers.HasCycleWithHashSet(BuildListWithCycle()));
        Print(FastAndSlowPointers.HasCycle(BuildLinkedList([1, 2, 3])));
        Print(FastAndSlowPointers.FindNode(BuildLinkedList([1, 2, 3, 4, 5]), 2)?.Value);
        Print(FastAndSlowPointers.MiddleNode(BuildLinkedList([1, 2, 3, 4, 5])).Value);
        Print(FastAndSlowPointers.MiddleNode(BuildLinkedList([1, 2, 3, 4, 5, 6])).Value);
        Print(FastAndSlowPointers.DeleteDuplicates(BuildLinkedList([1, 1, 2, 3, 3])));
        Print(FastAndSlowPointers.DeleteMiddle(BuildLinkedList([1, 3, 4, 7, 1, 2, 6])));
        Print(FastAndSlowPointers.DeleteMiddle(BuildLinkedList([2, 1])));
        Print(FastAndSlowPointers.RemoveNthFromEnd(BuildLinkedList([1, 2, 3, 4, 5]), 2));
        Print(FastAndSlowPointers.RemoveNthFromEnd(BuildLinkedList([1]), 1));
        Print(FastAndSlowPointers.DeleteDuplicatesSecond(BuildLinkedList([1, 2, 3, 3, 4, 4, 5])));
        Print(FastAndSlowPointers.DeleteDuplicatesSecond(BuildLinkedList([1, 1, 1, 2, 3])));
        Print(FastAndSlowPointers.SwapNodes(BuildLinkedList([1, 2, 3, 4, 5]), 2));
        Print(FastAndSlowPointers.SwapNodes(BuildLinkedList([7, 9, 6, 6, 7, 8, 3, 0, 9, 5]), 5));

        Header("Reversing a linked list");
        Print(ReversingLinkedList.ReverseLinkedList(BuildLinkedList([1, 2, 3, 4])));
        Print(ReversingLinkedList.SwapPairs(BuildLinkedList([1, 2, 3, 4])));
        Print(ReversingLinkedList.ReverseBetween(BuildLinkedList([1, 2, 3, 4, 5]), 2, 4));
        Print(ReversingLinkedList.IsPalindrome(BuildLinkedList([1, 2, 2, 1])));
        Print(ReversingLinkedList.IsPalindrome(BuildLinkedList([1, 1, 2, 1])));
        Print(ReversingLinkedList.ReverseEvenLengthGroups(BuildLinkedList([5, 2, 6, 3, 9, 1, 7, 3, 8, 4])));
        Print(ReversingLinkedList.ReverseEvenLengthGroups(BuildLinkedList([1, 1, 0, 6])));
        Print(ReversingLinkedList.PairSum(BuildLinkedList([5, 4, 2, 1])));
        Print(ReversingLinkedList.PairSum(BuildLinkedList([1, 100000])));
        Print(ReversingLinkedList.RemoveElements(BuildLinkedList([1, 2, 6, 3, 4, 5, 6]), 6));
        Print(ReversingLinkedList.RemoveElements(BuildLinkedList([7, 7, 7, 7]), 7));
        Print(ReversingLinkedList.GetDecimalValue(BuildLinkedList([1, 0, 1])));
        Print(ReversingLinkedList.OddEvenList(BuildLinkedList([1, 2, 3, 4, 5])));
        Print(ReversingLinkedList.OddEvenList(BuildLinkedList([2, 1, 3, 5, 6, 4, 7])));
    }

    // 3 -> 2 -> 0 -> -4, where -4 points back to 2.
    private static ListNode BuildListWithCycle()
    {
        var head = BuildLinkedList([3, 2, 0, -4]);
        var tail = head.Next!.Next!.Next!;
        tail.Next = head.Next;
        return head;
    }
}
