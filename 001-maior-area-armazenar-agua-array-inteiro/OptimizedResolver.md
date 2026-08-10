# OptimizedResolver

## Ideia geral

Essa solução usa a técnica de **dois ponteiros** para resolver o problema em uma única passagem pelo array, evitando testar todas as combinações de pares como faz o [InitialResolver](InitialResolver.md).

A intuição central é: começar com a **maior largura possível** (os dois extremos do array) e, a cada passo, mover apenas o ponteiro do lado com **menor altura** — pois é ele quem limita (por transbordamento) a área do recipiente atual, e mantê-lo parado só geraria áreas menores ou iguais nas próximas iterações.

## Como funciona

```csharp
var esquerda = 0;
var direita = alturas.Length - 1;

while (esquerda < direita)
{
    var largura = direita - esquerda;
    var altura = Math.Min(alturas[esquerda], alturas[direita]);
    var area = largura * altura;

    if (area > maiorArea) { ... atualiza melhor resultado ... }

    if (alturas[esquerda] < alturas[direita])
        esquerda++;
    else
        direita--;
}
```

- `esquerda` começa no início do array e `direita` no final — a maior largura possível.
- A cada iteração:
  - **Largura** = `direita - esquerda`.
  - **Altura** = `min(alturas[esquerda], alturas[direita])`.
  - **Área** = `largura x altura`, comparada com a melhor área já encontrada.
- Em seguida, o ponteiro do lado **mais baixo** avança em direção ao outro:
  - Se `alturas[esquerda] < alturas[direita]`, avança `esquerda`.
  - Caso contrário, recua `direita`.
- O laço continua até que `esquerda` e `direita` se encontrem.

### Por que mover sempre o lado menor funciona?

A largura só diminui a cada passo (o intervalo entre os ponteiros encolhe). Então, para que uma área futura seja maior que a atual, a altura precisa aumentar o suficiente para compensar a perda de largura. Isso só é possível encontrando uma parede **mais alta** que a mais baixa das duas atuais — e essa parede só pode estar do lado que foi movido. Mover o lado mais alto, ao contrário, nunca poderia gerar uma área melhor, pois a altura continuaria limitada pelo mesmo lado mais baixo (que não mudou) e a largura só diminuiria.

## Passo a passo no console

A cada iteração, `ConsoleStepPrinter.PrintArray(...)` imprime o array destacando as posições de `esquerda` (verde) e `direita` (vermelho), e `ConsoleStepPrinter.Step(...)` mostra a largura, altura e área calculadas — permitindo visualizar como os ponteiros convergem.

## Complexidade

- **Tempo:** `O(n)` — cada ponteiro percorre o array no máximo uma vez, totalizando até `n - 1` iterações.
- **Espaço:** `O(1)` — usa apenas variáveis auxiliares, sem estruturas extras.

## Vantagem sobre a solução inicial

Enquanto o [InitialResolver](InitialResolver.md) testa `O(n²)` combinações, essa versão chega ao mesmo resultado em `O(n)`, tornando-se a abordagem indicada para arrays grandes.
