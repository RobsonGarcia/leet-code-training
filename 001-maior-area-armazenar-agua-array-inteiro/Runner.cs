using LeetCode.Utils;

namespace MaiorAreaArmazenarAgua;

public static class Runner
{
    private static readonly int[][] CasosDeTeste =
    [
        [1, 8, 6, 2, 5, 4, 8, 3, 7], // caso clássico do enunciado
        [1, 1],                     // caso mínimo (dois elementos)
        [4, 3, 2, 1, 4],            // extremos iguais, maior área possível nas pontas
        [1, 2, 1],                  // pico no meio, paredes baixas nas pontas
        [1, 2, 4, 3],               // crescente com queda no final
    ];

    public static void Run()
    {
        ConsoleStepPrinter.Title("Maior Área para Armazenar Água");

        for (var i = 0; i < CasosDeTeste.Length; i++)
        {
            var alturas = CasosDeTeste[i];

            ConsoleStepPrinter.Section($"Caso {i + 1}");
            ConsoleStepPrinter.PrintArray(alturas, label: "alturas");

            var inicial = InitialResolver.Resolver(alturas);
            ConsoleStepPrinter.Result("Inicial - maior área", inicial.maiorArea);
            ConsoleStepPrinter.Result("Inicial - índices", $"({inicial.indiceEsquerdo}, {inicial.indiceDireito})");

            var otimizado = OptimizedResolver.Resolver(alturas);
            ConsoleStepPrinter.Result("Otimizado - maior área", otimizado.maiorArea);
            ConsoleStepPrinter.Result("Otimizado - índices", $"({otimizado.indiceEsquerdo}, {otimizado.indiceDireito})");

            ConsoleStepPrinter.Section("Comparação");
            var resultadosIguais = inicial.maiorArea == otimizado.maiorArea;
            ConsoleStepPrinter.Result("Resultados batem?", resultadosIguais ? "Sim" : "Não");
        }
    }
}
