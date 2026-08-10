using LeetCode.Utils;

namespace ValidMountainArray;

public static class Runner
{
    private static readonly int[][] CasosDeTeste =
    [
        [2, 1],           // tamanho menor que 3 -> inválido
        [0, 1, 2, 3, 4],  // só crescente, sem descida -> inválido
        [4, 3, 2, 1, 0],  // só decrescente, sem subida -> inválido
        [0, 1, 2, 1, 0],  // mountain array válida clássica
        [1, 2, 2, 3, 1],  // platô no meio (valores iguais) -> inválido
        [3, 5, 5],        // platô no topo -> inválido
        [0, 3, 2, 1],     // pico logo no início -> válida
    ];

    public static void Run()
    {
        ConsoleStepPrinter.Title("Valid Mountain Array");

        for (var i = 0; i < CasosDeTeste.Length; i++)
        {
            var entrada = CasosDeTeste[i];

            ConsoleStepPrinter.Section($"Caso {i + 1}");
            ConsoleStepPrinter.PrintArray(entrada, label: "entrada");

            var inicial = InitialResolver.Resolver(entrada);
            ConsoleStepPrinter.Result("Inicial", inicial);

            var otimizado = OptimizedResolver.Resolver(entrada);
            ConsoleStepPrinter.Result("Otimizado", otimizado);

            // TODO: comparar os resultados das duas soluções quando implementadas.
        }
    }
}
