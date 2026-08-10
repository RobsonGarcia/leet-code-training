# Entendendo Complexidade de Algoritmos

Este documento explica, de forma acessível, o que é "complexidade de um algoritmo", por que isso importa e como reconhecer os padrões mais comuns. A ideia é servir tanto para quem já programa quanto para quem está começando agora.

## 1. O que é complexidade, na prática

Quando resolvemos um problema, quase sempre existe mais de uma forma de chegar na resposta. Complexidade é a forma de responder, sem precisar rodar o código: **"o quanto esse algoritmo vai ficar mais lento (ou vai gastar mais memória) conforme a entrada cresce?"**

Não é sobre quantos segundos um programa leva — isso depende do computador, da linguagem, do dia. É sobre a **taxa de crescimento**: se eu dobrar o tamanho da entrada, o trabalho dobra? Quadruplica? Mal muda?

Analogia: imagine procurar um nome em uma lista telefônica.
- Se a lista **não está organizada**, você pode precisar olhar nome por nome até achar (ou concluir que não existe). Dobrar o tamanho da lista dobra o trabalho no pior caso.
- Se a lista **está em ordem alfabética**, você pode abrir no meio, decidir para qual lado ir, e repetir. Dobrar o tamanho da lista quase não aumenta o trabalho.

Os dois métodos resolvem o mesmo problema, mas escalam de formas completamente diferentes. É exatamente isso que a complexidade descreve.

## 2. Tempo x Espaço

Existem duas complexidades que normalmente analisamos juntas:

- **Complexidade de tempo**: quantas "operações" o algoritmo executa em função do tamanho da entrada (`n`).
- **Complexidade de espaço**: quanta memória extra o algoritmo precisa alocar em função do tamanho da entrada (`n`), além dos dados de entrada em si.

É comum existir um trade-off entre as duas: às vezes é possível deixar um algoritmo mais rápido gastando mais memória (ou vice-versa).

## 3. Notação Big O — a "letra grande O"

A forma padrão de expressar complexidade é a **notação Big O**, escrita como `O(alguma expressão de n)`. Ela descreve o **crescimento no pior caso**, ignorando constantes e detalhes de implementação. Por exemplo:

- `O(n)` — se `n` dobra, o trabalho dobra.
- `O(n²)` — se `n` dobra, o trabalho quadruplica.
- `O(log n)` — se `n` dobra, o trabalho aumenta muito pouco (mais uma "etapa").

Por que ignoramos constantes? Porque `O(2n)` e `O(n)` crescem da mesma forma conforme `n` fica muito grande — o "2" não muda o comportamento assintótico (para valores gigantes de `n`), só desloca a curva. O que importa é o formato da curva, não o ponto exato onde ela está.

## 4. As complexidades mais comuns (da melhor para a pior)

| Notação | Nome | Intuição | Exemplo típico |
|---|---|---|---|
| `O(1)` | Constante | Não depende do tamanho da entrada | Acessar um item de um array pelo índice |
| `O(log n)` | Logarítmica | Descarta metade das opções a cada passo | Busca binária em lista ordenada |
| `O(n)` | Linear | Olha cada elemento uma vez | Percorrer um array procurando o maior valor |
| `O(n log n)` | Log-linear | Um pouco mais que linear | Algoritmos de ordenação eficientes (Merge Sort, Quick Sort) |
| `O(n²)` | Quadrática | Compara cada elemento com todos os outros | Dois loops aninhados (força bruta) |
| `O(2ⁿ)` | Exponencial | Dobra a cada elemento adicional | Testar todos os subconjuntos possíveis |
| `O(n!)` | Fatorial | Testa todas as ordens possíveis | Testar todas as permutações |

Visualmente, para uma entrada de tamanho 10, o número aproximado de operações seria algo como:

```
O(1)        ->  1
O(log n)    ->  ~3
O(n)        ->  10
O(n log n)  ->  ~33
O(n²)       ->  100
O(2ⁿ)       ->  1024
O(n!)       ->  3.628.800
```

Repare como as últimas explodem rapidamente. É por isso que, para entradas grandes, a diferença entre um algoritmo `O(n²)` e um `O(n)` pode significar a diferença entre rodar em milissegundos ou travar o programa.

## 5. Como estimar a complexidade lendo o código

Um jeito prático (não é regra absoluta, mas ajuda bastante) de estimar a complexidade de tempo é observar os loops:

- **Um loop simples percorrendo `n` elementos** → geralmente `O(n)`.
- **Um loop dentro de outro loop, ambos percorrendo `n`** → geralmente `O(n²)`.
- **Um loop que corta a entrada pela metade a cada iteração** (em vez de andar de 1 em 1) → geralmente `O(log n)`.
- **Chamadas recursivas que se dividem em duas a cada passo** → costuma indicar `O(2ⁿ)`, a menos que existam otimizações (ex.: memoização).
- **Estruturas de dados auxiliares** (listas, dicionários, matrizes) que crescem junto com a entrada → contam para a complexidade de **espaço**.

Regra de ouro: conte quantas vezes, no pior caso, a parte "mais interna" do código é executada em função de `n`.

## 6. Exemplo real deste repositório

O desafio [`01-maior-area-armazenar-agua-array-inteiro`](01-maior-area-armazenar-agua-array-inteiro/readme.md) tem duas soluções que ilustram bem esse conceito:

- **[`BruteForceSolver`](01-maior-area-armazenar-agua-array-inteiro/BruteForceSolver.cs)**: dois loops aninhados, testando todo par `(i, j)` possível. Isso é `O(n²)` de tempo e `O(1)` de espaço extra (não guarda nenhuma estrutura proporcional ao tamanho da entrada).
- **[`OptimizedSolver`](01-maior-area-armazenar-agua-array-inteiro/OptimizedSolver.cs)**: técnica de dois ponteiros, um único loop que percorre o array uma vez. Isso é `O(n)` de tempo e `O(1)` de espaço extra.

Rodando o programa, dá pra ver isso acontecendo na prática: com um array de 9 elementos, a força bruta faz 36 passos (`9 × 8 / 2`, todas as combinações), enquanto a versão otimizada faz apenas 8 passos — e ambas chegam exatamente ao mesmo resultado. Se o array tivesse 900 elementos em vez de 9, a força bruta faria algo em torno de 400 mil passos, enquanto a otimizada faria apenas 900. Essa é a diferença entre `O(n²)` e `O(n)` na prática.

## 7. Melhor caso, caso médio e pior caso

Um mesmo algoritmo pode se comportar de formas diferentes dependendo da entrada:

- **Melhor caso**: a entrada mais favorável possível (ex.: o elemento buscado já é o primeiro).
- **Caso médio**: o comportamento esperado "no geral", considerando entradas típicas.
- **Pior caso**: a entrada mais desfavorável possível (ex.: o elemento buscado não existe e é preciso olhar tudo).

A notação Big O, por convenção, quase sempre descreve o **pior caso** — é a garantia mais segura de "o quão lento isso pode ficar".

## 8. Por que isso importa na prática (inclusive fora de entrevistas)

- **Fazer o código funcionar é o primeiro passo — fazer o código escalar é o segundo.** Um algoritmo `O(n²)` pode ser perfeitamente aceitável para 100 itens e completamente inviável para 1 milhão.
- Processos seletivos técnicos costumam avaliar não só se a solução funciona, mas se você consegue **explicar a complexidade** e discutir alternativas mais eficientes — por isso vale sempre comparar uma solução "força bruta" com uma versão otimizada, como fizemos no desafio 01.
- Complexidade também ajuda a decidir **trade-offs conscientes**: às vezes um algoritmo mais simples (e um pouco menos eficiente) é a escolha certa, se a entrada é pequena e a legibilidade do código importa mais.

## 9. Resumo rápido

- Complexidade descreve **como o custo cresce**, não quanto tempo leva em segundos.
- Big O foca no **pior caso** e ignora constantes — o que importa é o formato da curva de crescimento.
- Para estimar, olhe os **loops** (tempo) e as **estruturas de dados extras** que o algoritmo cria (espaço).
- Da melhor para a pior, as complexidades mais comuns seguem, em geral: `O(1) < O(log n) < O(n) < O(n log n) < O(n²) < O(2ⁿ) < O(n!)`.
