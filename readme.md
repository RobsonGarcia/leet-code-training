# LeetCode Practice

Repositório de exercícios resolvidos do LeetCode para treinamento de processos seletivos técnicos. As soluções são implementadas em **.NET (C#)**.

## Estrutura

- Cada desafio fica em sua própria pasta, numerada com 3 dígitos e nomeada de forma descritiva (ex.: `001-maior-area-armazenar-agua-array-inteiro`).
- Cada pasta contém:
  - `readme.md`: descrição do problema.
  - `InitialResolver.cs`/`.md`: primeira solução (ideia inicial, geralmente força bruta) com explicação.
  - `OptimizedResolver.cs`/`.md`: solução otimizada com explicação.
  - `Runner.cs`: classe de biblioteca (`Runner.Run()`) chamada pelo projeto raiz — o desafio não roda mais sozinho.
  - Um `.csproj` de biblioteca, sem `Program.cs` próprio.
- `Runner/`: projeto executável central (`dotnet run --project Runner`) com o menu que lista e roda os desafios.
- `Utils/`: biblioteca compartilhada (`LeetCode.Utils`) com helpers de console usados pelos desafios para exibir passo a passo da execução e resultados de forma legível ([ConsoleStepPrinter.cs](Utils/ConsoleStepPrinter.cs)).
- `LeetCode.sln`: solução agrupando todos os projetos.
- [`complexidade-algoritmos.md`](complexidade-algoritmos.md): guia sobre como entender e estimar complexidade de tempo/espaço dos algoritmos.

## Como rodar um desafio

```bash
dotnet run --project Runner            # abre o menu com todos os desafios
dotnet run --project Runner -- 001     # roda direto o desafio 001, sem passar pelo menu
```

## Como criar um novo desafio

Use a skill `/init-challenge` para gerar a estrutura padrão (pasta, readme, `InitialResolver`/`OptimizedResolver` esqueletos, `Runner.cs` e o registro no menu) sem resolver o problema — a resolução fica por conta de quem está treinando.

## Índice de desafios

| # | Desafio | Descrição |
|---|---------|-----------|
| 001 | [Maior Área para Armazenar Água](001-maior-area-armazenar-agua-array-inteiro/readme.md) | Dado um array de alturas, encontrar o par de índices que forma o recipiente com maior área de água, considerando o transbordamento (altura limitada pelo menor dos dois elementos). |

## Material de apoio

| Documento | Descrição |
|---|---|
| [Entendendo Complexidade de Algoritmos](complexidade-algoritmos.md) | Guia sobre o que é complexidade de tempo/espaço, notação Big O, como estimar complexidade lendo código, e um exemplo prático comparando força bruta x solução otimizada. |
