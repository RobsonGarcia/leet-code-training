using System.Diagnostics;

var sol = new Solution();

Console.WriteLine(sol.IsValid("(([]){})"));
Console.WriteLine(sol.IsValid("()[]{}"));
Console.WriteLine(sol.IsValid("()"));
Console.WriteLine(sol.IsValid("([])"));
Console.WriteLine("--------------------------------------");
Console.WriteLine("--------------------------------------");
Console.WriteLine("--------------------------------------");
Console.WriteLine("--------------------------------------");
Console.WriteLine(sol.IsValid("(]"));
Console.WriteLine(sol.IsValid("(("));
Console.WriteLine(sol.IsValid("([)]"));


public class Solution
{

    public bool IsValid(string s) {
        
        // se for impar já está errado
        if (s.Length % 2 != 0) return false;
        
        var tm = s.Length;

        for(var index = 0; index < tm; index++)
        {

            if (IsOpenChar(s[index]))
            {
                continue;
            }
            else
            {
                if(!CheckSequence(index, ref s))
                {
                    return false;
                }
                Console.WriteLine(s);
                index = 0;
                tm = s.Length;
            }

        }

        return s.Length == 0;

    }

    private bool CheckSequence(int finishSequence, ref string s)
    {

        var stringSequence = s[0..(finishSequence+1)].ToCharArray();
        var index = 0;
        // var debit = new List<char>();

        for(index = stringSequence.Length-1; index > 0; index--)
        {

            var left = stringSequence[index-1];
            var right = stringSequence[index];
            var isInvese = CheckInverse(left, right);

            if (!isInvese)
            {
                if (IsOpenChar(right))
                {
                    break;
                }
                return false;
            }
            else
            {
                index--;    
            }
        }

        s = s[0..(index + 1)] + s[(finishSequence+1)..];
        if (s.Length % 2 != 0) return false;
        return true;
    }


    // check 
    private bool CheckInverse(char a, char b)
    {
        return a == '(' && b == ')' || a == '{' && b == '}' || a == '[' && b == ']';
    }

    private bool IsOpenChar(char s)
    {
        return s == '(' || s == '{' || s == '[';
    }


}