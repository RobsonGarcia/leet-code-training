using Microsoft.VisualBasic;

var sol = new Solution();
sol.AddTwoNumbers(new ListNode(2, new ListNode(4, new ListNode(3))), new ListNode(5, new ListNode(6, new ListNode(4)))).PrintConsole();
sol.AddTwoNumbers(new ListNode(0), new ListNode(0)).PrintConsole();
var l2 = new ListNode(9, new ListNode(9, new ListNode(9, new ListNode(9))));
var l1 = new ListNode(9, new ListNode(9, new ListNode(9, new ListNode(9, new ListNode(9, new ListNode(9, new ListNode(9)))))));
sol.AddTwoNumbers(l1, l2).PrintConsole();


public class Solution {
    public ListNode AddTwoNumbers(ListNode l1, ListNode l2) {

        return RecursiveSumListNode(l1, l2);

    }


    private ListNode RecursiveSumListNode(ListNode? l1, ListNode? l2, int value = 0) {

            var sum = (l1 == null ? 0 : l1.val) + (l2 == null ? 0 : l2.val) + value;
            var rest = sum % 10;
            var result = new ListNode(rest);

            if (sum >= 10 || (l1 != null && l1.next != null) || (l2 != null && l2.next != null)) {
                result.next = RecursiveSumListNode(
                    l1?.next,
                    l2?.next,
                    sum >= 10 ? 1 :0
                );
            }

            return result;

    }

}


  public class ListNode {
    public int val;
    public ListNode? next;
    public ListNode(int val=0, ListNode? next=null) {
        this.val = val;
        this.next = next;
    }
    public void PrintConsole()
    {
        Console.WriteLine(string.Concat("[ ", this.GetSequence(), "]"));
    }


    public string GetSequence()
    {
        return this.val.ToString() + (this.next == null ? "" : ", " + this.next.GetSequence());
    }


  }
