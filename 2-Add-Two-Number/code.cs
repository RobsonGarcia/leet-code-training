using Microsoft.VisualBasic;

var sol = new Solution();
sol.AddTwoNumbers(new ListNode(2, new ListNode(4, new ListNode(3))), new ListNode(5, new ListNode(6, new ListNode(4)))).PrintConsole();
sol.AddTwoNumbers(new ListNode(0), new ListNode(0)).PrintConsole();
var l2 = new ListNode(9, new ListNode(9, new ListNode(9, new ListNode(9))));
var l1 = new ListNode(9, new ListNode(9, new ListNode(9, new ListNode(9, new ListNode(9, new ListNode(9, new ListNode(9)))))));
sol.AddTwoNumbers(l1, l2).PrintConsole();


public class Solution {
    public ListNode AddTwoNumbers(ListNode l1, ListNode l2) {

        var result = l1;
        do
        {
            var sum = l1.val + (l2 == null ? 0 : l2.val);
            var rest = sum % 10;
            // update l1 as a result
            l1.val = rest;

            if (sum >= 10 || l1.next != null || l2?.next != null)
            {
                if (l1.next == null)
                {
                    l1.next = new ListNode();
                }
                l1.next.val += sum < 10 ? 0: 1;
            }

            l1 = l1.next;
            l2 = l2?.next;
            
        } while (l1 != null);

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
