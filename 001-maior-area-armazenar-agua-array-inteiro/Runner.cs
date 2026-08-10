using LeetCode.Utils;

namespace MaiorAreaArmazenarAgua;

public static class Runner
{
    public static void Run()
    {
        ConsoleStepPrinter.Title("Maior Área para Armazenar Água");

        int[] alturas = [1, 8, 6, 2, 5, 4, 8, 3, 7];

        ConsoleStepPrinter.Section("Entrada");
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
