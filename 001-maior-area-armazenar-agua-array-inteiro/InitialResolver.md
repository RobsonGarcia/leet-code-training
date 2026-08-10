# InitialResolver

## Ideia geral

Essa solução testa **todas as combinações possíveis** de pares de paredes `(i, j)` do array de alturas, calcula a área de cada uma e mantém a maior encontrada. É a abordagem mais direta: não tenta ser esperta, apenas verifica exaustivamente cada possibilidade.

## Como funciona

```csharp
for (var i = 0; i < alturas.Length; i++)
{
    for (var j = i + 1; j < alturas.Length; j++)
    {
        var largura = j - i;
        var altura = Math.Min(alturas[i], alturas[j]);
        var area = largura * altura;
        ...
    }
}
```

- O laço externo (`i`) percorre cada parede como possível lado esquerdo.
- O laço interno (`j`) percorre, a partir de `i + 1`, cada parede à direita como possível par.
- Para cada par `(i, j)`:
  - **Largura** = `j - i` (distância entre os índices).
  - **Altura** = `min(alturas[i], alturas[j])`, já que a água transborda pelo lado mais baixo.
  - **Área** = `largura x altura`.
- Se essa área for maior que a maior já vista, ela vira a nova candidata, junto com os índices `i` e `j` que a produziram.

No final, o método retorna uma tupla `(maiorArea, indiceEsquerdo, indiceDireito)` com o melhor resultado encontrado.

## Passo a passo no console

A cada iteração do par `(i, j)`, o método chama `ConsoleStepPrinter.Step(...)` para imprimir a largura, a altura e a área calculadas naquele passo — útil para acompanhar visualmente como o algoritmo testa cada combinação.

## Complexidade

- **Tempo:** `O(n²)` — para cada `i`, percorre todos os `j` restantes, gerando aproximadamente `n * (n - 1) / 2` combinações.
- **Espaço:** `O(1)` — usa apenas variáveis auxiliares, sem estruturas extras.

## Quando usar

Essa abordagem é útil como ponto de partida para entender o problema e como referência para validar a corretude de soluções mais rápidas (como o [OptimizedResolver](OptimizedResolver.md)), mas não é eficiente para arrays grandes por causa do custo quadrático.
