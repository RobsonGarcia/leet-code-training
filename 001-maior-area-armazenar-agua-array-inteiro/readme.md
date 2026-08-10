# Maior Área para Armazenar Água

## Descrição

Dado um array de números inteiros não negativos, onde cada posição representa a altura de um reservatório (caixa d'água) naquele ponto, encontre a combinação de dois reservatórios que forma a maior área possível de armazenamento de água entre eles.

Cada elemento do array pode ser imaginado como uma parede vertical. Ao escolher duas dessas paredes (dois índices do array), formamos um recipiente. O objetivo é encontrar o par de paredes que maximiza a área de água armazenada entre elas.

## Regras de cálculo da área

A área é sempre calculada como:

```
área = largura x altura
```

### Altura (limitador por transbordamento)

Como a água transborda pelo lado mais baixo, a altura do reservatório formado por duas paredes é sempre limitada pela **menor** das duas alturas.

Ou seja, dado um elemento `x` e um elemento `y`, onde `x > y`:

```
altura = min(x, y) = y
```

Não importa o quão alta seja a parede maior — a água nunca pode ultrapassar a altura da parede menor, pois nesse ponto ela transborda.

### Largura

A largura do reservatório é a distância entre os índices das duas paredes escolhidas:

```
largura = maior_índice - menor_índice
```

## Objetivo

Dado o array de alturas, determinar o par de índices `(i, j)` que produz a **maior área possível**, considerando as regras acima.

## Exemplo

Array: `[1, 8, 6, 2, 5, 4, 8, 3, 7]`

- Índices `1` (altura 8) e `8` (altura 7)
- Altura considerada: `min(8, 7) = 7`
- Largura: `8 - 1 = 7`
- Área: `7 x 7 = 49`

Esse é o maior valor de área possível para esse array.

## Entrada e Saída

- **Entrada:** um array de inteiros não negativos representando as alturas dos reservatórios.
- **Saída:** um único inteiro representando a maior área de água que pode ser armazenada.
