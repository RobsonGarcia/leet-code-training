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

        // cria containers para armazenar todas as possíveis frequências
        var containers = new List<int>[nums.Length + 1];

        foreach(var number in uniqueNumbers)
        {
            // inicializa a lista por demanda
            containers[number.Value] ??= [];
            containers[number.Value].Add(number.Key);
        }


        var resultList = new int[k];
        var resultIndex = 0;

        for(int frequency = containers.Length-1; frequency >= 1 && resultIndex != k; frequency--)
        {
            foreach(var number in containers[frequency] ?? Enumerable.Empty<int>())
            {
                resultList[resultIndex++] = number;
                if (k == resultIndex) break;
            }

        }

        
        return resultList;

    }
}