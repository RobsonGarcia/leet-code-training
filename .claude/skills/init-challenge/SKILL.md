---
name: init-challenge
description: Cria a estrutura padrão de um novo desafio de LeetCode neste repositório (pasta, readme, InitialResolver/OptimizedResolver esqueletos, Runner.cs) e registra o desafio no menu do projeto Runner. Não resolve o problema — só monta o esqueleto para o usuário treinar.
---

# init-challenge

Cria um novo desafio seguindo exatamente o padrão já usado pelos desafios existentes (veja `001-maior-area-armazenar-agua-array-inteiro/` como referência). **Nunca implemente a solução do problema** — todos os arquivos de código devem ficar como esqueleto (`throw new NotImplementedException(...)` ou comentários `TODO`), pois o objetivo do repositório é o usuário treinar resolvendo por conta própria.

## Entrada

`args` deve conter o título do desafio (e, se possível, uma descrição curta do problema). Se `args` vier vazio ou não tiver informação suficiente para nomear a pasta/projeto, pergunte ao usuário:
1. Título do desafio (ex.: "Duas Somas").
2. Um resumo de 1-2 frases do problema, se ele já souber (pode ficar em branco/placeholder se ele só quiser montar o esqueleto agora e descrever depois).

## Passo a passo

### 1. Determinar o número do desafio

Liste as pastas na raiz do repositório que seguem o padrão `NNN-*` (3 dígitos), pegue o maior número existente e some 1. Formate sempre com 3 dígitos (`001`, `002`, ... `010`, ...).

### 2. Derivar nomes

A partir do título, derive (seguindo o mesmo critério já usado por `001-maior-area-armazenar-agua-array-inteiro` → namespace `MaiorAreaArmazenarAgua`):
- **Slug da pasta**: kebab-case, minúsculo, sem acentos (ex.: "Duas Somas" → `duas-somas`).
- **Nome do projeto/namespace**: PascalCase, sem espaços/acentos (ex.: "Duas Somas" → `DuasSomas`).
- **Nome da pasta final**: `NNN-slug-do-desafio` (ex.: `002-duas-somas`).

### 3. Criar a pasta e os arquivos

Crie `NNN-slug-do-desafio/` com os seguintes arquivos. Use sempre `{Nome}` para o namespace/nome do projeto PascalCase e `{Título}` para o título legível do desafio.

**`readme.md`** — mesma estrutura usada pelos outros desafios, com placeholders:
```markdown
# {Título}

## Descrição

TODO: descrever o problema (o que é dado como entrada, o que precisa ser encontrado/calculado).

## Exemplo

TODO: dar um exemplo de entrada e a saída esperada.

## Entrada e Saída

- **Entrada:** TODO
- **Saída:** TODO
```

**`{Nome}.csproj`** — projeto de biblioteca (sem `OutputType`, só é executado via o projeto raiz `Runner`), igual ao padrão dos outros desafios:
```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\Utils\LeetCode.Utils.csproj" />
  </ItemGroup>

</Project>
```

**`InitialResolver.cs`** — esqueleto da primeira solução (pode ser força bruta ou a primeira ideia que vier à cabeça). Ajuste o tipo de retorno (`bool`, `int`, uma tupla, etc.) de acordo com o que o problema pede — mas mantenha o parâmetro de entrada `int[] entrada`, que é o que o `Runner.cs` vai passar a cada caso de teste:
```csharp
using LeetCode.Utils;

namespace {Nome};

public static class InitialResolver
{
    // TODO: ajustar o tipo de retorno de acordo com o problema (ex.: bool, int, tupla).
    public static object Resolver(int[] entrada)
    {
        ConsoleStepPrinter.Section("Inicial (primeira ideia)");

        throw new NotImplementedException("Implemente a primeira solução aqui.");
    }
}
```

**`InitialResolver.md`** — doc esqueleto:
```markdown
# InitialResolver

## Ideia geral

TODO: descrever a ideia geral da primeira solução (pode ser força bruta ou a primeira abordagem que vier à cabeça).

## Como funciona

TODO: explicar o passo a passo do algoritmo.

## Complexidade

- **Tempo:** TODO
- **Espaço:** TODO
```

**`OptimizedResolver.cs`** — esqueleto da versão otimizada (mesmo tipo de retorno escolhido para `InitialResolver`, mesmo parâmetro `int[] entrada`):
```csharp
using LeetCode.Utils;

namespace {Nome};

public static class OptimizedResolver
{
    // TODO: ajustar o tipo de retorno de acordo com o problema (mesmo tipo do InitialResolver).
    public static object Resolver(int[] entrada)
    {
        ConsoleStepPrinter.Section("Otimizado");

        throw new NotImplementedException("Implemente a solução otimizada aqui.");
    }
}
```

**`OptimizedResolver.md`** — doc esqueleto:
```markdown
# OptimizedResolver

## Ideia geral

TODO: descrever a ideia geral da solução otimizada.

## Como funciona

TODO: explicar o passo a passo do algoritmo.

## Complexidade

- **Tempo:** TODO
- **Espaço:** TODO

## Vantagem sobre a solução inicial

TODO: explicar por que essa versão é melhor que a `InitialResolver`.
```

**`Runner.cs`** — ponto de entrada do desafio, chamado pelo projeto raiz `Runner`. Deve conter **vários casos de teste** (`int[]`), não só um: gere de 4 a 6 arrays reais cobrindo situações distintas do problema (a partir da descrição/título recebidos) — por exemplo: caso trivial/mínimo, caso típico do enunciado, caso de borda (tamanho mínimo válido, valores repetidos, etc.), caso que deveria dar um resultado "negativo" (`false`/inválido) e um caso maior. Não é preciso saber a resposta certa de cada caso (o problema ainda não foi resolvido) — só escolher entradas que exercitem partes diferentes da lógica:
```csharp
using LeetCode.Utils;

namespace {Nome};

public static class Runner
{
    // TODO: revisar/completar os casos de teste — cobrir caso trivial, caso típico,
    // casos de borda e um caso que deveria ser "inválido"/negativo, se fizer sentido pro problema.
    private static readonly int[][] CasosDeTeste =
    [
        [/* caso 1 */],
        [/* caso 2 */],
        [/* caso 3 */],
    ];

    public static void Run()
    {
        ConsoleStepPrinter.Title("{Título}");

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
```

### 4. Registrar o projeto na solution e no Runner raiz

A partir da raiz do repositório, rode (não edite o `.sln` nem o `.csproj` manualmente — use os comandos `dotnet`, que geram os GUIDs corretamente):
```bash
dotnet sln LeetCode.sln add NNN-slug-do-desafio/{Nome}.csproj
dotnet add Runner/Runner.csproj reference NNN-slug-do-desafio/{Nome}.csproj
```

### 5. Adicionar o desafio ao índice do `Runner/Program.cs`

Edite `Runner/Program.cs`:
- Adicione uma nova linha na lista `desafios`, com o próximo número, o título e a referência ao `Run` do novo desafio:
  ```csharp
  new(NNN_sem_zeros_a_esquerda, "{Título}", {Nome}.Runner.Run),
  ```
  (o namespace já resolve sem precisar de `using` extra, pois `Program.cs` referencia os tipos totalmente qualificados, como já é feito para `MaiorAreaArmazenarAgua.Runner.Run`).

### 6. Validar

Rode `dotnet build` na raiz para confirmar que a solução compila (os `NotImplementedException` são esperados e não impedem o build — só estouram se o desafio for executado antes de implementado).

## O que NÃO fazer

- Não implemente a lógica de resolução do problema em `InitialResolver.cs`/`OptimizedResolver.cs` — deixe os `throw new NotImplementedException(...)`. Gerar os *casos de teste* (as entradas) é diferente de resolver: é permitido e esperado; o que não vale é calcular/anotar qual seria a saída correta de cada caso.
- Não preencha as seções `TODO` dos `.md` com conteúdo real — isso é trabalho do usuário depois que ele resolver o problema.
- Não edite `LeetCode.sln` ou os `.csproj` manualmente quando um comando `dotnet` equivalente existir.
