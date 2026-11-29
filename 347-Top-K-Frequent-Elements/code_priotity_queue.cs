using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.ExceptionServices;

var sol = new Solution();
Console.WriteLine("[ {0} ]", String.Join(", ", sol.TopKFrequent(new[] { 1,1,1,2,2,3 }, 2))); // Saída esperada: 2
Console.WriteLine("[ {0} ]", String.Join(", ", sol.TopKFrequent(new[] { 1 }, 1))); // Saída esperada: 1
Console.WriteLine("[ {0} ]", String.Join(", ", sol.TopKFrequent(new[] { 1,2,1,2,1,2,3,1,3,2 }, 2))); // Saída esperada: 3
Console.WriteLine("[ {0} ]", String.Join(", ", sol.TopKFrequent(new[] { 11,-2,1,-2,1,-2,3,3,3,-2 }, 2))); // Saída esperada: 3

/*

Constraints:

1 <= nums.length <= 105
-104 <= nums[i] <= 104
k is in the range [1, the number of unique elements in the array].
It is guaranteed that the answer is unique.

*/

public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {


        // dictionary para armazenar cada número único e contar frequência
        var uniqueNumbers = new Dictionary<int, int>();


        // varre somente uma ver o array de nums O(n)
        foreach(var number in nums)
        {
            if (uniqueNumbers.TryGetValue(number, out int frequency))
            {
                uniqueNumbers[number] = frequency + 1;
            }
            else
            {
                uniqueNumbers[number] = 1;
            }
        }

        // dictionary para armazenar cada número único e contar frequência
        var frequencyQueue = new PriorityQueue<int, int>();

        // varre somente uma ver o array de nums O(n)
        foreach(var item in uniqueNumbers)
        {
            frequencyQueue.Enqueue(item.Key, item.Value);
            if (frequencyQueue.Count > k) frequencyQueue.Dequeue();
        }


        var resultList = new int[k];
        for(int i = k-1; i >= 0; i --)
        {
            resultList[i] = frequencyQueue.Dequeue();
        }

        
        return resultList;

    }
}