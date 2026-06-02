[← Voltar ao início](../../README.md)

# Tópico 1 — Introdução às Árvores: Conceitos, Medidas e Propriedades

---

## 🎯 Objetivo de Aprendizagem

Ao final deste tópico, você será capaz de **compreender o conceito, as propriedades e as medidas das árvores**, reconhecendo sua importância como estruturas de dados hierárquicas e sua diferença em relação às estruturas lineares.

---

## 1. Por que precisamos de árvores?

Estruturas lineares — arrays, listas, pilhas, filas — organizam elementos em **sequência**. Para encontrar um elemento, percorre-se a sequência do início ao fim. Para inserir em ordem, desloca-se tudo. Esse modelo funciona para coleções pequenas, mas degrada rapidamente com o crescimento dos dados.

| Estrutura | Busca | Inserção ordenada | Adequada para grandes volumes? |
|-----------|:-----:|:-----------------:|:------------------------------:|
| Array desordenado | O(n) | O(1) | ❌ busca cara |
| Array ordenado | O(log n) | **O(n)** — desloca | ❌ inserção cara |
| Lista encadeada | O(n) | O(n) — percorre | ❌ ambas lentas |
| **BST balanceada** | **O(log n)** | **O(log n)** | **✅** |

> Para **1 milhão de elementos**: O(n) = 1.000.000 operações · O(log n) ≈ 20 operações.
> Essa diferença determina se um sistema responde em microssegundos ou para de funcionar.

---

## 2. O que é uma árvore?

Uma **árvore** é uma estrutura de dados **não-linear** que organiza elementos de forma **hierárquica** — com relações de pai e filho, formando níveis. Diferentemente das estruturas lineares, uma árvore permite ramificações a partir de cada elemento.

### Definição formal (ZIVIANI, 2010)

Uma árvore T é um conjunto finito de nós tal que:
1. Existe um nó especial chamado **raiz**
2. Os demais nós são particionados em subconjuntos disjuntos T₁, T₂, ..., Tₘ, onde cada um também é uma árvore — as **subárvores** da raiz

> 💡 **A definição é recursiva:** uma árvore é composta por subárvores. Esta propriedade será a base de todos os algoritmos que implementaremos nos próximos tópicos.

### Árvores no cotidiano

```
Sistema de arquivos           Organograma               DOM HTML
──────────────────            ──────────────            ────────────
C:\                               [CEO]                   <html>
├── Usuários\                     /   \                   ├── <head>
│   ├── Ana\                  [CTO]   [CFO]               │   └── <title>
│   │   ├── Documentos\       /   \       \               └── <body>
│   │   └── Downloads\     [Dev] [Infra] [Cont]               ├── <h1>
│   └── Carlos\                                               └── <p>
└── Windows\
```

Em todos os casos há uma hierarquia clara: cada elemento tem exatamente **um pai** (exceto a raiz) e pode ter **zero ou mais filhos**.

---

## 3. Vocabulário essencial

Uma árvore é formada por dois elementos primitivos que vêm da **teoria dos grafos**:

- **Vértice** (ou **nó**): cada elemento armazenado na estrutura
- **Aresta**: a ligação entre dois nós — representa a relação pai–filho

```
  ┌─────┐
  │  A  │  ← vértice (nó)
  └──┬──┘
     │  ← aresta (ligação entre A e B)
  ┌──┴──┐
  │  B  │  ← vértice (nó)
  └─────┘
```

Cada aresta sempre conecta **exatamente um pai a um filho**. Numa árvore com **n nós**, há sempre exatamente **n − 1 arestas** (cada nó, exceto a raiz, tem exatamente uma aresta vindo de seu pai).

Considere a árvore a seguir para fixar todos os termos:

```
                          ┌─────┐
                          │  A  │  ← Raiz
                          └──┬──┘
              ┌──────────────┴─────────────┐  ← arestas
           ┌──┴──┐                      ┌──┴──┐
           │  B  │                      │  C  │  ← Nível 1
           └──┬──┘                      └──┬──┘
        ┌─────┴─────┐                      └─────┐  ← arestas
     ┌──┴──┐     ┌──┴──┐                   ┌──┴──┐
     │  D  │     │  E  │                   │  F  │  ← Nível 2 (E, F são folhas)
     └──┬──┘     └─────┘                   └─────┘
        │  ← aresta
     ┌──┴──┐
     │  G  │  ← Nível 3 (folha)
     └─────┘
```

| Termo | Definição | Exemplo |
|-------|-----------|---------|
| **Vértice / Nó** | Cada elemento da árvore | A, B, C, D, E, F, G |
| **Aresta** | Ligação entre um pai e um filho | A─B, A─C, B─D, B─E, C─F, D─G |
| **Raiz** | Nó sem pai e sem aresta de entrada — único na árvore | A |
| **Folha** | Nó sem filhos | E, F, G |
| **Nó interno** | Nó com pelo menos um filho | A, B, C, D |
| **Pai** | Nó que aponta para o nó abaixo | B é pai de D e E |
| **Filho** | Nó apontado pelo nó acima | D e E são filhos de B |
| **Irmãos** | Nós com o mesmo pai | D e E são irmãos |
| **Ancestral** | Qualquer nó no caminho da raiz até N | Ancestrais de G: D, B, A |
| **Descendente** | Qualquer nó abaixo de N | Descendentes de B: D, E, G |
| **Subárvore** | Um nó e todos os seus descendentes | Subárvore de B = {B, D, E, G} |

---

## 4. Medidas de uma árvore

### 4.1 Grau de um nó e da árvore

O **grau de um nó** é o número de filhos diretos.

```
Grau(A) = 2   Grau(B) = 2   Grau(C) = 1
Grau(D) = 1   Grau(E) = 0   Grau(F) = 0   Grau(G) = 0
```

O **grau da árvore** é o maior grau entre todos os nós. Se o grau máximo for **2**, temos uma **árvore binária**.

### 4.2 Profundidade — de cima para baixo

A **profundidade** de um nó é o número de arestas no caminho da **raiz** até ele.

```
Profundidade(A) = 0  ← raiz: sempre 0
Profundidade(B) = 1
Profundidade(D) = 2
Profundidade(G) = 3
```

### 4.3 Altura — de baixo para cima

A **altura** de um nó é o número de arestas no caminho mais longo do nó até uma **folha descendente**.

```
Altura(G) = 0  ← folha: sem descendentes
Altura(D) = 1  ← D → G  (1 aresta)
Altura(B) = 2  ← B → D → G  (2 arestas, caminho mais longo)
Altura(A) = 3  ← A → B → D → G  (3 arestas) ← ALTURA DA ÁRVORE
```

> ⭐ **Altura da árvore = altura da raiz.** Essa é a medida mais importante — ela determina o custo de todas as operações em BSTs.

### 4.4 Tabela completa — árvore exemplo

```
Nó │ Grau │ Profundidade │ Altura │ É folha?
───┼──────┼──────────────┼────────┼─────────
 A │  2   │      0       │   3    │   Não
 B │  2   │      1       │   2    │   Não
 C │  1   │      1       │   1    │   Não
 D │  1   │      2       │   1    │   Não
 E │  0   │      2       │   0    │   Sim ✓
 F │  0   │      2       │   0    │   Sim ✓
 G │  0   │      3       │   0    │   Sim ✓
```

---

## 5. Árvore binária

Uma **árvore binária** é aquela em que cada nó tem **no máximo dois filhos** — chamados de **filho esquerdo** e **filho direito**.

```
Árvore binária válida:          NÃO é binária (grau 3):

       [A]                              [A]
      /   \                           / | \
    [B]   [C]    ← grau máx = 2    [B][C][D]  ← grau = 3
    /       \
  [D]       [E]
```

A árvore binária é a base para **BSTs, AVL, Red-Black Trees e Heaps**. Nos próximos tópicos, trabalharemos exclusivamente com árvores binárias.

---

## ✏️ Fixando o Conteúdo

### Questões Objetivas

**Questão 1.** Na árvore do exemplo (seção 3), qual é a altura da árvore?

- a) 2
- b) 3
- c) 4
- d) 7

<details>
<summary>🔍 Ver resposta</summary>

**Resposta: b) 3**

A altura da árvore é a altura da raiz (A). O caminho mais longo da raiz até uma folha é A → B → D → G, que tem 3 arestas. Portanto, a altura = **3**.

</details>

---

**Questão 2.** Em qualquer árvore com n nós, quantas arestas existem?

- a) n
- b) n + 1
- c) n − 1
- d) Depende da estrutura

<details>
<summary>🔍 Ver resposta</summary>

**Resposta: c) n − 1**

Cada nó (exceto a raiz) tem exatamente **uma** aresta chegando de seu pai. A raiz não tem pai. Portanto: n nós, n − 1 arestas. Isso vale para **qualquer** árvore, independente da estrutura.

</details>

---

**Questão 3.** Qual das afirmações é VERDADEIRA?

- a) A raiz tem altura 0
- b) As folhas têm profundidade 0
- c) A altura é medida de baixo para cima; a profundidade, de cima para baixo
- d) Altura e profundidade de um nó são sempre iguais

<details>
<summary>🔍 Ver resposta</summary>

**Resposta: c)**

- **Profundidade:** de cima para baixo (raiz → nó). A raiz tem profundidade 0.
- **Altura:** de baixo para cima (nó → folha mais distante). As folhas têm altura 0.
- A raiz tem profundidade 0 e altura igual à altura da árvore (NÃO 0).
- Folhas têm altura 0 e profundidade variável.

</details>

---

### Questões Discursivas

**Questão 4.** Para a árvore abaixo, calcule altura e profundidade de cada nó:

```
           [50]
          /    \
       [30]    [70]
       /  \      \
     [20] [40]  [80]
     /
   [10]
```

<details>
<summary>💡 Ver resposta</summary>

| Nó | Profundidade | Altura |
|----|:------------:|:------:|
| 50 | 0 | 3 |
| 30 | 1 | 2 |
| 70 | 1 | 1 |
| 20 | 2 | 1 |
| 40 | 2 | 0 *(folha)* |
| 80 | 2 | 0 *(folha)* |
| 10 | 3 | 0 *(folha)* |

**Altura da árvore = 3** — caminho mais longo: 50 → 30 → 20 → 10.

</details>

---

**Questão 5.** Por que a altura de uma árvore balanceada com n nós é O(log n)? Mostre com exemplos numéricos.

<details>
<summary>💡 Ver resposta sugerida</summary>

Em uma árvore binária balanceada de altura h, o número máximo de nós é: 2⁰ + 2¹ + ... + 2ʰ = 2^(h+1) − 1.

Logo, se a árvore tem n nós: **h ≥ ⌊log₂(n)⌋**.

| n | Altura mínima |
|---|:-------------:|
| 7 | 2 |
| 15 | 3 |
| 1.023 | 9 |
| 1.048.575 | 19 |

Para 1 milhão de elementos, uma BST balanceada tem altura ≈ 19 — enquanto uma lista encadeada teria altura ≈ 999.999. Essa é a vantagem da hierarquia.

</details>

---

## 📚 Material de Apoio

- [VisuAlgo — Binary Search Tree](https://visualgo.net/en/bst) — visualize a estrutura de árvores interativamente
- [MIT OpenCourseWare — Lecture 5: BSTs](https://ocw.mit.edu/courses/6-006-introduction-to-algorithms-fall-2011/video_galleries/lecture-videos/) — aula completa sobre BSTs

---

## Referências

- CORMEN, T. H. et al. *Algoritmos: teoria e prática*. 3. ed. Elsevier, 2012. Cap. 10 e 12.
- ZIVIANI, N. *Projeto de algoritmos*. 3. ed. Cengage, 2010. Cap. 5.

---

[← Voltar ao início](../../README.md) | [→ Tópico 2: Árvores Binárias de Pesquisa — Estrutura e Representação em C#](02-estrutura-representacao.md)
