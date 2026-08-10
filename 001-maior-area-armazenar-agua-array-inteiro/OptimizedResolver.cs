using LeetCode.Utils;

namespace MaiorAreaArmazenarAgua;

public static class OptimizedResolver
{
    /// <summary>
    /// Técnica de dois ponteiros: começa com a maior largura possível (extremos
    /// do array) e sempre move o ponteiro do lado mais baixo, pois é ele quem
    /// limita a altura (transbordamento). Complexidade O(n) de tempo, O(1) de espaço.
    /// </summary>
    public static (int maiorArea, int indiceEsquerdo, int indiceDireito) Resolver(int[] alturas)
    {
        ConsoleStepPrinter.Section("Otimizado (dois ponteiros)");

        var esquerda = 0;
        var direita = alturas.Length - 1;

        var maiorArea = 0;
        var melhorEsquerda = esquerda;
        var melhorDireita = direita;
        var passo = 1;

        while (esquerda < direita)
        {
            var largura = direita - esquerda;
            var altura = Math.Min(alturas[esquerda], alturas[direita]);
            var area = largura * altura;

            ConsoleStepPrinter.PrintArray(alturas, esquerda, direita);
            ConsoleStepPrinter.Step(passo++, $"largura={largura}, altura=min({alturas[esquerda]}, {alturas[direita]})={altura}, área={area}");

            if (area > maiorArea)
            {
                maiorArea = area;
                melhorEsquerda = esquerda;
                melhorDireita = direita;
            }

            if (alturas[esquerda] < alturas[direita])
            {
                esquerda++;
            }
            else
            {
                direita--;
            }
        }

        return (maiorArea, melhorEsquerda, melhorDireita);
    }
}
