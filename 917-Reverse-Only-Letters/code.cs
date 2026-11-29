using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.ExceptionServices;

var sol = new Solution();

Console.WriteLine(sol.ReverseOnlyLetters("7_28]")); //"7_28]"
Console.WriteLine(sol.ReverseOnlyLetters("ab-cd")); //"dc-ba"
Console.WriteLine(sol.ReverseOnlyLetters("a-bC-dEf-ghIj")); //"j-Ih-gfE-dCba"
Console.WriteLine(sol.ReverseOnlyLetters("Test1ng-Leet=code-Q!")); //"Qedo1ct-eeLg=ntse-T!"

/*

Constraints:

1 <= s.length <= 100
s consists of characters with ASCII values in the range [33, 122].
s does not contain '\"' or '\\'.

*/

public class Solution {

    public string ReverseOnlyLetters(string s) {
        
        // two pointers to adjuste act on left and rigth
        var leftPointer = 0;
        var rightPointer = s.Length -1;
        var mChar = s.ToCharArray();
        Console.WriteLine("");


        // run until leftPointer and rightPoint don't colide
        while(leftPointer < rightPointer)
        {

            var leftIsChar = char.IsAsciiLetter(s[leftPointer]); 
            var rightIsChar = char.IsAsciiLetter(s[rightPointer]); 

            if (leftIsChar &&  rightIsChar )
            {
                // the two pointers have character and need to change your positions
                s = string.Concat(s[0..leftPointer] , s[rightPointer], s[(leftPointer+1)..rightPointer], s[leftPointer], s[(rightPointer+1)..]);

                // solution with char array - esier to change positions
                (mChar[leftPointer], mChar[rightPointer]) = (mChar[rightPointer], mChar[leftPointer]);

            }

            // i need do adjust all the pointer
            leftPointer += leftIsChar && !rightIsChar ? 0 : 1;
            rightPointer -= rightIsChar && !leftIsChar ? 0 : 1;

        }

        Console.WriteLine(String.Join("", mChar));
        Console.WriteLine(s);
        Console.WriteLine("----");

        return s;


    }
}