[← Tópico 5](05-algoritmos-percurso.md) | [← Voltar ao início](../../README.md)

# Tópico 6 — Complexidade de Árvores Binárias de Pesquisa e Balanceamento AVL

---

## 🎯 Objetivo de Aprendizagem

Ao final deste tópico, você será capaz de **compreender a análise de complexidade das operações em árvores** e reconhecer como o **balanceamento AVL** preserva a eficiência das BSTs por meio de ajustes estruturais.

---

## 1. Complexidade das operações em BST

A eficiência de todas as operações em uma BST depende diretamente da **altura** h da árvore:

| Operação | Melhor caso | Caso médio | Pior caso | Quando ocorre o pior caso |
|----------|:-----------:|:----------:|:---------:|--------------------------|
| Pesquisa | O(1) | O(log n) | **O(n)** | Árvore degenerada |
| Inserção | O(1) | O(log n) | **O(n)** | Árvore degenerada |
| Remoção | O(1) | O(log n) | **O(n)** | Árvore degenerada |
| Em-ordem | O(n) | O(n) | O(n) | — (sempre visita todos) |

### O problema do desbalanceamento progressivo

Inserindo [10, 20, 30, 40, 50, 60, 70] em **ordem crescente**:

```
Após inserir 10:    Após inserir 20:    Após inserir 30:   ...   Após 70:

   [10]               [10]               [10]               [10]
                         \                  \                  \
                         [20]               [20]               [20]
                                               \                  \
                                               [30]               [30]
                                                                      \
                                                                      [40]
                                                                         \
                                                                         [50]
                                                                            \
                                                                            [60]
                                                                               \
                                                                               [70]
Altura: 0         Altura: 1          Altura: 2         ...  Altura: 6 = n−1 = O(n)!
```

A árvore virou uma **lista ligada**. Toda a eficiência O(log n) foi perdida.

---

## 2. O fator de balanceamento AVL

O **algoritmo AVL** (Adelson-Velsky e Landis, 1962) mantém a árvore automaticamente balanceada por meio de uma propriedade chamada **fator de balanceamento (FB)**:

```
FB(nó) = altura(subárvore esquerda) − altura(subárvore direita)
```

**Invariante AVL:** `|FB| ≤ 1` para **todos** os nós.

```csharp
// Cálculo do fator de balanceamento
private int FatorBalanceamento(No<T>? no)
    => no is null ? 0 : CalcularAltura(no.Esquerdo) - CalcularAltura(no.Direito);
```

```
Exemplos:
  FB = +2 → subárvore esquerda 2 níveis mais alta → DESEQUILÍBRIO → rotação necessária
  FB = +1 → esquerda 1 nível mais alta → OK ✅
  FB =  0 → alturas iguais → OK ✅
  FB = -1 → direita 1 nível mais alta → OK ✅
  FB = -2 → subárvore direita 2 níveis mais alta → DESEQUILÍBRIO → rotação necessária
```

---

## 3. As quatro rotações AVL

Quando o balanceamento é violado, a AVL aplica uma **rotação** para restaurá-lo. Há quatro tipos, correspondendo a quatro padrões de desequilíbrio:

### 3.1 Rotação Simples à Direita — caso Left-Left (LL)

FB(z) = +2 e FB(filho esquerdo) ≥ 0:

```
ANTES:          DEPOIS (rotação direita em z):

    z FB=+2           y
   /                 / \
  y FB=+1    →      x   z
  /
 x
```

```csharp
private No<T> RotacaoDireita(No<T> z)
{
    No<T>  y  = z.Esquerdo!;  // y é o filho esquerdo de z
    No<T>? t2 = y.Direito;    // subárvore do meio (pode ser null)

    y.Direito  = z;    // z desce: torna-se filho direito de y
    z.Esquerdo = t2;   // t2 migra para a esquerda de z

    return y;          // y é agora a nova raiz desta subárvore
}
```

### 3.2 Rotação Simples à Esquerda — caso Right-Right (RR)

FB(z) = −2 e FB(filho direito) ≤ 0:

```
ANTES:      DEPOIS (rotação esquerda em z):

z FB=-2           y
   \             / \
   y FB=-1  →   z   x
      \
       x
```

```csharp
private No<T> RotacaoEsquerda(No<T> z)
{
    No<T>  y  = z.Direito!;
    No<T>? t2 = y.Esquerdo;

    y.Esquerdo = z;
    z.Direito  = t2;

    return y;
}
```

### 3.3 Rotação Dupla Esquerda-Direita — caso Left-Right (LR)

FB(z) = +2 e FB(filho esquerdo) < 0 → duas rotações:

```
ANTES:             PASSO 1 (rot. esq. em y):    PASSO 2 (rot. dir. em z):

    z FB=+2              z FB=+2                      x
   /                    /                            / \
  y FB=-1      →       x              →             y   z
     \                /
      x              y
```

```csharp
// Caso LR: rotação esquerda no filho, depois rotação direita no nó
if (fb > 1 && FatorBalanceamento(no.Esquerdo) < 0)
{
    no.Esquerdo = RotacaoEsquerda(no.Esquerdo!);  // 1ª rotação: esquerda no filho y
    return RotacaoDireita(no);                     // 2ª rotação: direita no nó z
}
```

### 3.4 Rotação Dupla Direita-Esquerda — caso Right-Left (RL)

FB(z) = −2 e FB(filho direito) > 0 → simétrico ao LR:

```csharp
// Caso RL: rotação direita no filho, depois rotação esquerda no nó
if (fb < -1 && FatorBalanceamento(no.Direito) > 0)
{
    no.Direito = RotacaoDireita(no.Direito!);  // 1ª rotação: direita no filho
    return RotacaoEsquerda(no);                 // 2ª rotação: esquerda no nó z
}
```

---

## 4. Inserção AVL — BST + rebalanceamento

```csharp
// ┌──────────────────────────────────────────────────────────────────┐
// │  A inserção AVL = inserção BST + chamada a Balancear()          │
// │  ao subir pela recursão (em cada nó do caminho de volta).       │
// └──────────────────────────────────────────────────────────────────┘
private No<T> InserirAVL(No<T>? no, T valor)
{
    // ── PASSO 1: inserção normal de BST ────────────────────────────
    if (no is null) return new No<T>(valor);

    int cmp = valor.CompareTo(no.Valor);
    if      (cmp < 0) no.Esquerdo = InserirAVL(no.Esquerdo, valor);
    else if (cmp > 0) no.Direito  = InserirAVL(no.Direito,  valor);
    else              return no;   // duplicata

    // ── PASSO 2: verifica e corrige o balanceamento ────────────────
    return Balancear(no);          // ← a mágica acontece aqui!
}

private No<T> Balancear(No<T> no)
{
    int fb = FatorBalanceamento(no);

    if (fb  >  1 && FatorBalanceamento(no.Esquerdo) >= 0) return RotacaoDireita(no);   // LL
    if (fb  < -1 && FatorBalanceamento(no.Direito)  <= 0) return RotacaoEsquerda(no);  // RR
    if (fb  >  1 && FatorBalanceamento(no.Esquerdo)  < 0)                              // LR
    {
        no.Esquerdo = RotacaoEsquerda(no.Esquerdo!);
        return RotacaoDireita(no);
    }
    if (fb  < -1 && FatorBalanceamento(no.Direito)   > 0)                              // RL
    {
        no.Direito = RotacaoDireita(no.Direito!);
        return RotacaoEsquerda(no);
    }

    return no;   // já balanceado
}
```

---

## 5. BST vs. AVL — comparação concreta

Inserindo **[10, 20, 30, 40, 50, 60, 70]** em ordem crescente:

```
BST simples:              AVL (auto-balanceada):
  [10]                           [40]
     \                          /    \
    [20]                     [20]    [60]
       \                     /  \    /  \
       [30]               [10] [30][50] [70]
          \
          [40]
             \
             [50]
                \
                [60]
                   \
                   [70]

Altura: 6                  Altura: 2
Busca pior caso: 7 comp.   Busca pior caso: 3 comp.
```

```csharp
// Demonstração: mesmos dados, estruturas radicalmente diferentes
int[] dados = { 10, 20, 30, 40, 50, 60, 70 };

var bst = new ArvoreBinaria<int>();  foreach (int d in dados) bst.Inserir(d);
var avl = new ArvoreAVL<int>();      foreach (int d in dados) avl.Inserir(d);

Console.WriteLine($"BST altura: {bst.Altura}");   // 6
Console.WriteLine($"AVL altura: {avl.Altura}");   // 2

// Ambas têm a mesma sequência em-ordem:
// BST: 10, 20, 30, 40, 50, 60, 70
// AVL: 10, 20, 30, 40, 50, 60, 70
```

---

## 6. Tabela comparativa final

| Característica | BST | AVL |
|----------------|-----|-----|
| Pesquisa — caso médio | O(log n) | O(log n) |
| Pesquisa — **pior caso** | **O(n)** | **O(log n) garantido** |
| Inserção — pior caso | O(n) | O(log n) garantido |
| Overhead por operação | Nenhum | ≤ 2 rotações |
| Complexidade de implementação | Baixa | Média |
| Indicada quando | Dados aleatórios | Dados potencialmente ordenados |

---

## ✏️ Fixando o Conteúdo

### Questões Objetivas

**Questão 1.** Qual é o fator de balanceamento de um nó folha?

- a) -1
- b) 0
- c) 1
- d) Depende da posição na árvore

<details>
<summary>🔍 Ver resposta</summary>

**Resposta: b) 0**

Um nó folha não tem filhos. Portanto:
`FB = altura(esquerda) − altura(direita) = −1 − (−1) = 0`

(Altura de uma subárvore vazia = −1 por convenção.)

</details>

---

**Questão 2.** Após inserir [30, 20, 10] nessa ordem em uma AVL, qual rotação é executada?

- a) Rotação simples à esquerda (RR)
- b) Rotação simples à direita (LL)
- c) Rotação dupla esquerda-direita (LR)
- d) Nenhuma rotação — a árvore está balanceada

<details>
<summary>🔍 Ver resposta</summary>

**Resposta: b) Rotação simples à direita (LL)**

```
Após inserir [30, 20, 10]:
    [30] FB=+2  ← DESEQUILÍBRIO
   /
 [20] FB=+1   ← filho esquerdo pesado à esquerda (FB ≥ 0)
 /
[10]

Caso LL → Rotação simples à DIREITA em [30]:
    [20]
   /    \
 [10]  [30]
```

</details>

---

**Questão 3.** Por que a AVL garante O(log n) no pior caso enquanto a BST não garante?

- a) A AVL usa um algoritmo de pesquisa diferente da BST
- b) A AVL mantém a altura ≤ 1.44 · log₂(n) por meio de rotações após cada operação
- c) A AVL não permite duplicatas
- d) A AVL usa um array internamente, não referências

<details>
<summary>🔍 Ver resposta</summary>

**Resposta: b)**

A AVL mantém o invariante `|FB| ≤ 1` para todos os nós. Pode-se demonstrar matematicamente que uma AVL com n nós tem altura no máximo **1.44 · log₂(n+2)**, garantindo O(log n) para todas as operações.

A BST não tem esse invariante — a altura pode chegar a n−1 com dados ordenados, tornando todas as operações O(n).

</details>

---

### Questões Discursivas

**Questão 4.** Trace a inserção de [5, 10, 15] em uma AVL vazia. Mostre o estado da árvore após cada inserção e identifique quando e qual rotação é executada.

<details>
<summary>💡 Ver resposta</summary>

```
Inserir 5:
  [5] FB=0  ← balanceada ✅

Inserir 10:
  [5]  FB=-1  ← balanceada ✅
     \
    [10]

Inserir 15:
  [5]  FB=-2  ← DESEQUILÍBRIO! (subárvore direita 2 níveis mais alta)
     \
    [10] FB=-1  ← filho direito pesado à direita (FB ≤ 0)
       \
       [15]

Caso RR → Rotação simples à ESQUERDA em [5]:
  [10]
  /   \
[5]  [15]
FB=0  FB=0  FB=0 ← todos balanceados ✅
```

Resultado: uma árvore balanceada de altura 1.

</details>

---

**Questão 5.** Explique, com suas palavras, por que a AVL pode executar rotações "em cascata" (em mais de um nó) após uma remoção, mas garante no máximo O(log n) rotações no total.

<details>
<summary>💡 Ver resposta sugerida</summary>

**Explicação:**

Após uma remoção, o algoritmo sobe pelo caminho de volta à raiz, verificando o fator de balanceamento em cada nó. Se um nó ficar desequilibrado, aplica uma rotação e continua subindo.

No pior caso, cada nível do caminho da raiz até o nó removido pode exigir uma rotação. Como a altura da AVL é O(log n), o caminho tem no máximo O(log n) nós — portanto, no máximo O(log n) rotações.

**Comparação com inserção:** na inserção, basta uma rotação (ou dupla) para restaurar o balanceamento, e a propagação para cima cessa. Na remoção, a propagação pode continuar até a raiz — daí a possibilidade de múltiplas rotações, mas ainda O(log n) no total.

</details>

---

## 📚 Material de Apoio

- [USFCA — AVL Tree Visualization](https://www.cs.usfca.edu/~galles/visualization/AVLtree.html) — veja as rotações acontecendo em tempo real
- [VisuAlgo — AVL](https://visualgo.net/en/bst) — compare BST e AVL com os mesmos dados
- [AVL Tree — Wikipedia](https://en.wikipedia.org/wiki/AVL_tree) — histórico e análise matemática da altura

---

## Referências

- ADELSON-VELSKY, G. M.; LANDIS, E. M. An algorithm for the organization of information. *Soviet Mathematics Doklady*, v. 3, p. 1259–1263, 1962.
- CORMEN, T. H. et al. *Algoritmos: teoria e prática*. 3. ed. Elsevier, 2012. Cap. 12–13.
- ZIVIANI, N. *Projeto de algoritmos*. 3. ed. Cengage, 2010. Cap. 5.

---

[← Tópico 5](05-algoritmos-percurso.md) | [→ Aplicação Prática](../aplicacao-pratica.md) | [← Voltar ao início](../../README.md)
