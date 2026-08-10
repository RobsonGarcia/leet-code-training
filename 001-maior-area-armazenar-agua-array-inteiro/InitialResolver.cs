using LeetCode.Utils;

namespace MaiorAreaArmazenarAgua;

public static class InitialResolver
{
    /// <summary>
    /// Testa todas as combinações possíveis de pares (i, j) e mantém a maior área.
    /// Complexidade O(n²) de tempo, O(1) de espaço extra.
    /// </summary>
    public static (int maiorArea, int indiceEsquerdo, int indiceDireito) Resolver(int[] alturas)
    {
        ConsoleStepPrinter.Section("Força bruta (todas as combinações)");

        var maiorArea = 0;
        var melhorEsquerda = 0;
        var melhorDireita = 0;
        var passo = 1;

        for (var i = 0; i < alturas.Length; i++)
        {
            for (var j = i + 1; j < alturas.Length; j++)
            {
                var largura = j - i;
                var altura = Math.Min(alturas[i], alturas[j]);
                var area = largura * altura;

                ConsoleStepPrinter.Step(passo++, $"(i={i}, j={j}) largura={largura}, altura=min({alturas[i]}, {alturas[j]})={altura}, área={area}");

                if (area > maiorArea)
                {
                    maiorArea = area;
                    melhorEsquerda = i;
                    melhorDireita = j;
                }
            }
        }

        return (maiorArea, melhorEsquerda, melhorDireita);
    }
}
