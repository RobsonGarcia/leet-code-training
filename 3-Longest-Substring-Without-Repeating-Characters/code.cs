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
        // var currentLongestString = "";
        var currentLenght =0;
        var currentString = "";

        for(var currentIndex = 0; currentIndex < s.Length; currentIndex++)
        {
            var c = s[currentIndex];
            if (currentCheck.TryGetValue(c, out int cIndex))
            {
                if (currentLenght < currentCheck.Count)
                {
                    currentLenght = currentCheck.Count;
                    // currentLongestString = currentString;
                }
                currentString = "";
                currentIndex = cIndex;
                currentCheck.Clear();
                continue;
            }
            currentString += c;
            currentCheck.Add(c, currentIndex);

        }

        if (currentString.Length > currentLenght)
        {
            currentLenght = currentString.Length;
            // currentLongestString = currentString;
        }

        // Console.WriteLine(currentLongestString);

        return currentLenght;


    }
}