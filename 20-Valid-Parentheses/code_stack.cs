var sol = new Solution();
Console.WriteLine(sol.IsValid("([{}]()){}[]"));


public class Solution
{
    public bool IsValid(string s) {
        
        // if is odd is wrong - early return;
        if (s.Length % 2 != 0) return false;

        var stack = new Stack<char>();
        var pairs = new Dictionary<char, char>
        {
            {']', '['},
            {'}', '{'},
            {')', '('}
        };


        foreach(char c in s)
        {
            // if don't exists in pair dictionary is because it is a "open" character
            if (!pairs.ContainsKey(c))
            {
                stack.Push(c);
            }
            // if exists pop from stack and check if is compatible do close open the char c
            else if (stack.Count == 0 || stack.Pop() != pairs[c])
            {
                return false;
            }
            
        }

        // check if exists anything in the stack because if the last characters are "open" chacters only the stack will have elements
        return stack.Count == 0;

    }
}