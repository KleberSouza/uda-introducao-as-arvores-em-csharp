[← Tópico 2](02-estrutura-representacao.md) | [← Voltar ao início](../../README.md)

# Tópico 3 — Inserção e Pesquisa em Árvores Binárias de Pesquisa

---

## 🎯 Objetivo de Aprendizagem

Ao final deste tópico, você será capaz de **compreender e implementar os algoritmos de inserção e pesquisa em BSTs**, entendendo como a propriedade de ordenação guia cada operação e por que elas são executadas em O(log n).

---

## 1. A propriedade de ordenação — o que orienta tudo

Antes de inserir ou pesquisar, é preciso entender a regra que define uma BST (CORMEN et al., 2012, p. 287):

> **Para qualquer nó N:**
> - Todos os valores na **subárvore esquerda** são **menores** que `N.Valor`
> - Todos os valores na **subárvore direita** são **maiores** que `N.Valor`
>
> A regra se aplica **recursivamente** a todos os nós — não apenas ao pai imediato.

```
✅ BST válida:              ❌ BST inválida:

        [50]                        [50]
       /    \                      /    \
    [30]    [70]                [30]    [70]
    /  \      \                 /  \      \
  [20] [40]  [80]            [20] [60]   [80]
                                     ↑
                          60 está à esquerda de 50,
                          mas 60 > 50 — VIOLAÇÃO!
```

Essa propriedade é o que torna a pesquisa eficiente: a cada comparação, **metade dos candidatos é descartada**.

---

## 2. Pesquisa (Search)

### Algoritmo

```
1. Começa na raiz
2. Se o nó atual é null → elemento NÃO existe
3. Se valor == nó.Valor → ENCONTRADO!
4. Se valor  < nó.Valor → vai para a ESQUERDA  (descarta toda a subárvore direita)
5. Se valor  > nó.Valor → vai para a DIREITA   (descarta toda a subárvore esquerda)
```

### Rastreamento — buscar 40 em [50, 30, 70, 20, 40, 80]

```
         [50]
        /    \
     [30]    [70]
     /  \      \
   [20] [40]  [80]

Busca por 40:
┌──────────────────────────────────────────────────────┐
│  Passo 1: nó=[50]   40 < 50 → ESQUERDA              │
│           ╔═ descarta [70] e [80] de uma só vez ═╗  │
└──────────────────────────────────────────────────────┘
┌──────────────────────────────────────────────────────┐
│  Passo 2: nó=[30]   40 > 30 → DIREITA               │
│           ╔═ descarta [20] ═╗                        │
└──────────────────────────────────────────────────────┘
┌──────────────────────────────────────────────────────┐
│  Passo 3: nó=[40]   40 == 40 → ENCONTRADO! ✅        │
└──────────────────────────────────────────────────────┘

3 comparações para 6 nós.
Em uma árvore balanceada com n nós: no máximo ⌊log₂(n)⌋ + 1 comparações.

Busca por 99 (não existe):
  [50] → direita → [70] → direita → [80] → direita → null
  NÃO ENCONTRADO ❌  (3 comparações, nunca chegou até todos)
```

### Implementação em C#

```csharp
// ┌─────────────────────────────────────────────────────────────────┐
// │  PESQUISA RECURSIVA — elegante, espelha a definição matemática  │
// │  Complexidade: O(h) onde h = altura da árvore                   │
// └─────────────────────────────────────────────────────────────────┘
public No<T>? PesquisarRecursivo(T valor)
    => PesquisarRecursivo(_raiz, valor);

private No<T>? PesquisarRecursivo(No<T>? no, T valor)
{
    if (no is null) return null;                                       // não encontrado

    int cmp = valor.CompareTo(no.Valor);

    if (cmp == 0) return no;                                           // encontrado!
    if (cmp  < 0) return PesquisarRecursivo(no.Esquerdo, valor);      // vai à esquerda
    return         PesquisarRecursivo(no.Direito,  valor);             // vai à direita
}

// ┌─────────────────────────────────────────────────────────────────┐
// │  PESQUISA ITERATIVA — preferida em produção                     │
// │  Não usa a pilha de recursão → sem risco de StackOverflow       │
// └─────────────────────────────────────────────────────────────────┘
public No<T>? PesquisarIterativo(T valor)
{
    No<T>? atual = _raiz;

    while (atual is not null)
    {
        int cmp = valor.CompareTo(atual.Valor);

        if (cmp == 0) return atual;                           // encontrado!
        atual = cmp < 0 ? atual.Esquerdo : atual.Direito;   // desce pelo caminho certo
    }

    return null;   // esgotou os caminhos: não encontrado
}

// Método de conveniência: retorna true/false
public bool Contem(T valor) => PesquisarIterativo(valor) is not null;
```

---

## 3. Mínimo e Máximo

A propriedade BST nos diz onde esses valores sempre estão:

```
Mínimo = nó mais à ESQUERDA (sem filho esquerdo)
Máximo = nó mais à DIREITA  (sem filho direito)

        [50]
       /    \
    [30]    [70]
    /  \      \
  [20] [40]  [80]
  ↑               ↑
Mínimo = 20    Máximo = 80
```

```csharp
// ── Mínimo: desce sempre à esquerda até não poder mais ──
public No<T>? Minimo()
{
    if (_raiz is null) return null;
    No<T> no = _raiz;
    while (no.Esquerdo is not null) no = no.Esquerdo;
    return no;   // O(h) — percorre apenas a borda esquerda
}

// ── Máximo: desce sempre à direita até não poder mais ──
public No<T>? Maximo()
{
    if (_raiz is null) return null;
    No<T> no = _raiz;
    while (no.Direito is not null) no = no.Direito;
    return no;   // O(h)
}
```

---

## 4. Inserção (Insert)

### Algoritmo

A inserção segue a mesma lógica da pesquisa — navega pela árvore até encontrar a posição correta, que é sempre um nó `null`, e insere o novo nó como **folha**.

```
1. Navega como na pesquisa
2. Quando chegar em null: esse é o lugar do novo nó
3. O novo nó é SEMPRE inserido como FOLHA
```

### Rastreamento — inserir 35 na árvore [50, 30, 70, 20, 40, 80]

```
Árvore antes:              Navegação:
        [50]               35 < 50 → esquerda
       /    \              35 > 30 → direita
    [30]    [70]           35 < 40 → esquerda
    /  \      \            40.Esquerdo == null → INSERIR AQUI!
  [20] [40]  [80]

Árvore depois:
        [50]
       /    \
    [30]    [70]
    /  \      \
  [20] [40]  [80]
       /
     [35]  ← novo nó, sempre como FOLHA
```

### Implementação em C#

```csharp
// ┌─────────────────────────────────────────────────────────────────┐
// │  Inserção recursiva — O(h)                                      │
// │                                                                 │
// │  Padrão "retornar o nó": a função retorna o próprio nó          │
// │  após processá-lo, permitindo reconectar o filho sem usar 'ref' │
// └─────────────────────────────────────────────────────────────────┘
public void Inserir(T valor)
{
    _raiz = InserirRecursivo(_raiz, valor);   // reconecta a raiz
}

private No<T> InserirRecursivo(No<T>? no, T valor)
{
    // CASO BASE: posição vazia encontrada — cria e retorna o novo nó folha
    if (no is null)
        return new No<T>(valor);

    int cmp = valor.CompareTo(no.Valor);

    if (cmp < 0)
        no.Esquerdo = InserirRecursivo(no.Esquerdo, valor);   // vai à esquerda
    else if (cmp > 0)
        no.Direito  = InserirRecursivo(no.Direito,  valor);   // vai à direita
    // cmp == 0: duplicata — ignora silenciosamente

    return no;   // retorna o nó sem modificação (reconstrói o caminho de volta)
}

// Conveniência: inserir múltiplos valores de uma vez
public void InserirVarios(params T[] valores)
{
    foreach (T v in valores) Inserir(v);
}
```

---

## 5. O impacto da ordem de inserção

Esta é a propriedade mais importante — e frequentemente subestimada.

```csharp
// Os mesmos 6 valores, ordens de inserção diferentes:

// Sequência 1: [50, 30, 70, 20, 40, 80] → árvore BALANCEADA
//
//         [50]          ← altura = 2
//        /    \           busca em até 3 comparações
//     [30]    [70]
//     /  \      \
//   [20] [40]  [80]

// Sequência 2: [20, 30, 40, 50, 70, 80] → ordem crescente → DEGENERAÇÃO!
//
//  [20]               ← altura = 5
//     \                 busca em até 6 comparações = O(n)!
//    [30]
//       \
//      [40]             ← equivalente a uma lista ligada
//         \
//        [50]
//           \
//          [70]
//             \
//            [80]
```

> ⚠️ **Os mesmos 6 elementos** produzem altura 2 ou 5, dependendo apenas da ordem de inserção. Esse é o problema do desbalanceamento progressivo — resolvido pelo **algoritmo AVL** (Tópico 6).

---

## ✏️ Fixando o Conteúdo

### Questões Objetivas

**Questão 1.** Ao inserir um novo elemento em uma BST, ele é sempre inserido:

- a) Na raiz da árvore
- b) Como nó folha, na posição que mantém a propriedade de ordenação
- c) No nível imediatamente abaixo da raiz
- d) Em uma posição aleatória, e depois reordenado

<details>
<summary>🔍 Ver resposta</summary>

**Resposta: b)**

A inserção sempre navega pela árvore (como uma pesquisa) até encontrar um nó `null` — essa é a posição correta. O novo nó é então criado nessa posição, sempre como **folha** (sem filhos). Isso garante que a propriedade BST é mantida sem necessidade de reorganização.

</details>

---

**Questão 2.** Inserindo os valores [50, 30, 70, 20, 40, 80, 35] nessa ordem, quantas comparações são necessárias para pesquisar o valor 35?

- a) 2
- b) 3
- c) 4
- d) 7

<details>
<summary>🔍 Ver resposta</summary>

**Resposta: c) 4**

```
Árvore após inserir [50,30,70,20,40,80,35]:
        [50]
       /    \
    [30]    [70]
    /  \      \
  [20] [40]  [80]
       /
     [35]

Busca por 35:
  [50]: 35 < 50 → esquerda    (1ª comparação)
  [30]: 35 > 30 → direita     (2ª comparação)
  [40]: 35 < 40 → esquerda    (3ª comparação)
  [35]: 35 == 35 → ENCONTRADO (4ª comparação)
```

</details>

---

**Questão 3.** Inserindo [1, 2, 3, 4, 5, 6, 7] em ordem crescente, qual é a altura da BST resultante?

- a) 2
- b) 3
- c) 5
- d) 6

<details>
<summary>🔍 Ver resposta</summary>

**Resposta: d) 6**

Inserção em ordem crescente faz cada novo elemento ir sempre para a direita: a árvore tem altura n−1 = 6, estruturalmente idêntica a uma lista ligada. A busca degenera para O(n).

</details>

---

### Questões Discursivas

**Questão 4.** Trace a inserção dos valores [45, 25, 65, 15, 35] em uma BST vazia, desenhando a árvore após **cada inserção**. Calcule a altura final.

<details>
<summary>💡 Ver resposta</summary>

```
Inserir 45:      Inserir 25:      Inserir 65:
   [45]             [45]             [45]
                   /               /    \
                 [25]            [25]   [65]

Inserir 15:             Inserir 35:
      [45]                    [45]
     /    \                  /    \
   [25]   [65]             [25]   [65]
   /                       /  \
 [15]                    [15] [35]

Altura final = 2
(caminho mais longo: 45 → 25 → 15 ou 45 → 25 → 35)
```

</details>

---

**Questão 5.** Para a BST resultante da questão anterior, trace a pesquisa pelos valores **35**, **50** e **20**. Para cada busca, indique o caminho percorrido e o número de comparações.

<details>
<summary>💡 Ver resposta</summary>

```
BST:     [45]
        /    \
      [25]   [65]
      /  \
    [15] [35]

Busca por 35:
  [45]: 35 < 45 → esquerda    (1)
  [25]: 35 > 25 → direita     (2)
  [35]: 35 == 35 → ENCONTRADO (3)
  → 3 comparações ✅

Busca por 50:
  [45]: 50 > 45 → direita     (1)
  [65]: 50 < 65 → esquerda    (2)
  null → NÃO ENCONTRADO       (2 comparações + 1 chegada ao null)
  → 2 comparações ❌

Busca por 20:
  [45]: 20 < 45 → esquerda    (1)
  [25]: 20 < 25 → esquerda    (2)
  [15]: 20 > 15 → direita     (3)
  null → NÃO ENCONTRADO
  → 3 comparações ❌
```

</details>

---

## 📚 Material de Apoio

- [VisuAlgo — BST Insert/Search](https://visualgo.net/en/bst) — observe inserção e pesquisa animadas passo a passo
- [Princeton — BST, seção 3.2](https://algs4.cs.princeton.edu/32bst/) — análise de custo de inserção e pesquisa

---

## Referências

- CORMEN, T. H. et al. *Algoritmos: teoria e prática*. 3. ed. Elsevier, 2012. p. 287–295.
- ZIVIANI, N. *Projeto de algoritmos*. 3. ed. Cengage, 2010. p. 221–229.

---

[← Tópico 2](02-estrutura-representacao.md) | [→ Tópico 4: Remoção de Nós em Árvores Binárias de Pesquisa](04-operacoes-fundamentais.md)
