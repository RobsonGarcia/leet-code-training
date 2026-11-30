using System.Security.Cryptography;

var sol = new Solution();
Console.WriteLine(sol.LengthOfLongestSubstring("eea"));
Console.WriteLine(sol.LengthOfLongestSubstring("abcabcbb"));
Console.WriteLine(sol.LengthOfLongestSubstring("bbbbb"));
Console.WriteLine(sol.LengthOfLongestSubstring("pwwkew"));


public class Solution {

    // brute force
    public int LengthOfLongestSubstring(string s) {

        // dictionary to check repetitions and position to understand de new start
        var currentCheck = new Dictionary<char,int>();
        var left = 0;
        var currentLenght =0;

        for(var currentIndex = 0; currentIndex < s.Length; currentIndex++)
        {
            var c = s[currentIndex];

            if (currentCheck.TryGetValue(c, out int currentCharIndex))
            {
                left = Math.Max(left, currentCharIndex + 1);
            }

            currentCheck[c] = currentIndex;
            currentLenght = Math.Max(currentIndex - left + 1, currentLenght);

        }

        return currentLenght;

    }
}