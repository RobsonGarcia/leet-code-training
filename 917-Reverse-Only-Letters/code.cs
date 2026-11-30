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
        var mChar = s.ToCharArray();
        var leftPointer = 0;
        var rightPointer = mChar.Length -1;


        // run until leftPointer and rightPoint don't colide
        while(leftPointer < rightPointer)
        {

            var leftIsChar = char.IsAsciiLetter(mChar[leftPointer]); // (mChar[leftPointer] >= 'a' && mChar[leftPointer] <= 'z') && (mChar[leftPointer] >= 'A' && mChar[leftPointer] <= 'Z')
            var rightIsChar = char.IsAsciiLetter(mChar[rightPointer]); // (mChar[rightPointer] >= 'a' && mChar[rightPointer] <= 'z') && (mChar[rightPointer] >= 'A' && mChar[rightPointer] <= 'Z')

            if (leftIsChar &&  rightIsChar )
            {
                (mChar[leftPointer], mChar[rightPointer]) = (mChar[rightPointer], mChar[leftPointer]);
            }

            leftPointer += leftIsChar && !rightIsChar ? 0 : 1;
            rightPointer -= rightIsChar && !leftIsChar ? 0 : 1;

        }

        return new string(mChar);


    }
}