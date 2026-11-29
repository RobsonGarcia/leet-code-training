using System;
using System.Collections.Generic;

var sol = new Solution();
Console.WriteLine(sol.LongestConsecutive(new[] { 100,4,200,1,3,2 })); // Saída esperada: 4
Console.WriteLine(sol.LongestConsecutive(new[] { 0,3,7,2,5,8,4,6,0,1 })); // Saída esperada: 9
Console.WriteLine(sol.LongestConsecutive(new[] { 1,0,1,2 })); // Saída esperada: 3

public class Solution {
public int LongestConsecutive(int[] nums) {
        // ordenar array ou estrutura de pesquisa mais rápida
        // se array fosse sempre pequeno o custo seria menor
        // para arrays grandes o custo de ordenar seria O(n log n)
        // para um dictionary o custo é O(n)

        Console.WriteLine(string.Join(", ", nums));
        Console.WriteLine(nums.Length);


        // se menor ou igual a um
        if (nums.Length <= 1) return nums.Length;

        var dic_nums = new HashSet<int>(nums);

        // armazena a sequência mais longa
        var longest_consecutive = 0;

        // percorrer o hasset uma vez, verificar internamente se tem elementos com +1, sequencialmente para ver se é uma sequência
        foreach(var currente_initial_number in dic_nums) {

            // se o antecessor desse número estiver no hashSet ele é parte de uma sequência e não inicial e pode ser pulado
            if (dic_nums.Contains(currente_initial_number-1)) continue;

            var tm_current_sequence = 1;
            var next_number = currente_initial_number +1;
            while (dic_nums.Contains(next_number++)) {
                tm_current_sequence++;
            }

            if (tm_current_sequence > longest_consecutive) longest_consecutive = tm_current_sequence;

        }



        Console.WriteLine(">>>>>>>>>>>>>>>> Resultado: {0}", longest_consecutive);

        return longest_consecutive;        
    }
}