[← Tópico 3](03-principio-organizacao.md) | [← Voltar ao início](../../README.md)

# Tópico 4 — Remoção de Nós em Árvores Binárias de Pesquisa

---

## 🎯 Objetivo de Aprendizagem

Ao final deste tópico, você será capaz de **analisar e implementar o algoritmo de remoção em BSTs**, compreendendo os três casos distintos e como o sucessor in-order preserva a propriedade de ordenação.

---

## 1. Por que a remoção é mais complexa?

Nas operações de **pesquisa** e **inserção**, o algoritmo sempre desce — nunca precisa reorganizar a árvore. Na **remoção**, ao retirar um nó, é preciso garantir que:

1. A **propriedade BST seja mantida** (todos à esquerda < nó < todos à direita)
2. A **estrutura hierárquica** permaneça válida (sem quebrar as conexões)

Para isso, há **três casos distintos**, cada um com sua estratégia.

---

## 2. Caso 1 — Remover um nó folha (sem filhos)

O caso mais simples: basta remover o nó e atualizar o pai para apontar para `null`.

```
Remover 40 (nó folha):

Antes:                    Depois:
        [50]                      [50]
       /    \                    /    \
    [30]    [70]              [30]    [70]
    /  \      \               /         \
  [20] [40]  [80]           [20]        [80]
       ↑
   Folha — sem filhos: remove diretamente
```

---

## 3. Caso 2 — Remover um nó com um único filho

O nó tem apenas um filho (esquerdo **ou** direito). Solução: o único filho **sobe** e ocupa o lugar do nó removido.

```
Remover 70 (tem apenas um filho: 80):

Antes:                    Depois:
        [50]                      [50]
       /    \                    /    \
    [30]    [70]              [30]    [80]  ← [80] subiu
    /  \      \               /  \
  [20] [40]  [80]           [20] [40]
              ↑
    Um filho (direito): [80] sobe para o lugar de [70]
```

Funciona tanto para filho esquerdo quanto direito.

---

## 4. Caso 3 — Remover um nó com dois filhos (o mais complexo)

Não podemos simplesmente remover o nó — dois filhos ficariam sem pai. A estratégia clássica usa o **sucessor in-order** (CORMEN et al., 2012, p. 296):

> **Sucessor in-order** = o **menor valor** na **subárvore direita** do nó a ser removido.

### Por que o sucessor in-order?

O sucessor in-order é o único valor que pode substituir o nó removido mantendo a propriedade BST:
- É **maior que todos** os valores da subárvore esquerda ✅
- É **menor que todos** os outros valores da subárvore direita ✅
- Sempre tem **no máximo um filho** (o filho direito) → sua própria remoção é Caso 1 ou 2

### Algoritmo — três passos

```
1. Encontrar o sucessor in-order
   = mínimo da subárvore direita do nó a remover

2. Copiar o valor do sucessor para o nó a remover
   (o nó em si permanece na mesma posição)

3. Remover o sucessor original
   (que tem no máximo 1 filho → Caso 1 ou 2)
```

### Rastreamento — remover 30 da árvore [50, 30, 70, 20, 40, 80]

```
Árvore:
        [50]
       /    \
    [30]    [70]
    /  \      \
  [20] [40]  [80]

Passo 1: Encontrar o sucessor de 30
         = mínimo da subárvore direita de 30
         = mínimo de {40}
         = 40

Passo 2: Copiar 40 para onde estava 30
        [50]
       /    \
    [40]    [70]   ← 30 foi substituído por 40
    /  \      \
  [20] [40]  [80]  ← [40] original ainda aqui — será removido

Passo 3: Remover o [40] original (folha → Caso 1)
        [50]
       /    \
    [40]    [70]   ← resultado final ✅
    /          \
  [20]        [80]
```

### Rastreamento — remover 50 (a raiz) com dois filhos

```
Árvore:            Passo 1: sucessor de 50
        [50]               = mínimo de {70, 80}
       /    \              = 70
    [30]    [70]
    /  \      \
  [20] [40]  [80]

Passo 2: copiar 70 para raiz    Passo 3: remover [70] original (Caso 2: 1 filho)
        [70]                            [70]
       /    \                          /    \
    [30]    [70]   →               [30]    [80]  ✅
    /  \      \                    /  \
  [20] [40]  [80]               [20] [40]
```

---

## 5. Implementação completa em C#

```csharp
// ┌─────────────────────────────────────────────────────────────────┐
// │  Remoção recursiva — O(h)                                       │
// │  Os três casos são tratados dentro da mesma função recursiva    │
// └─────────────────────────────────────────────────────────────────┘
public void Remover(T valor)
{
    _raiz = RemoverRecursivo(_raiz, valor);
}

private No<T>? RemoverRecursivo(No<T>? no, T valor)
{
    // ── Valor não existe na árvore ─────────────────────────────────
    if (no is null) return null;

    int cmp = valor.CompareTo(no.Valor);

    if (cmp < 0)
        no.Esquerdo = RemoverRecursivo(no.Esquerdo, valor);   // busca à esquerda
    else if (cmp > 0)
        no.Direito  = RemoverRecursivo(no.Direito,  valor);   // busca à direita
    else
    {
        // ── Encontrou o nó — aplica o caso correto ─────────────────

        // CASO 1 + 2a: sem filho esquerdo
        //   Se Direito também é null → Caso 1 (folha): retorna null
        //   Se Direito existe → Caso 2a: filho direito sobe
        if (no.Esquerdo is null) return no.Direito;

        // CASO 2b: sem filho direito → filho esquerdo sobe
        if (no.Direito  is null) return no.Esquerdo;

        // CASO 3: dois filhos
        // ── Encontra o sucessor in-order (mínimo da subárvore direita) ──
        No<T> sucessor = EncontrarMinimo(no.Direito);

        // ── Copia o valor do sucessor para o nó atual ──
        no.Valor = sucessor.Valor;

        // ── Remove o sucessor original da subárvore direita ──
        // O sucessor tem no máximo 1 filho → recai no Caso 1 ou 2
        no.Direito = RemoverRecursivo(no.Direito, sucessor.Valor);
    }

    return no;   // retorna o nó atualizado para reconstituir o caminho
}

// ── Auxiliar: encontra o nó com o menor valor ──
private No<T> EncontrarMinimo(No<T> no)
{
    while (no.Esquerdo is not null) no = no.Esquerdo;
    return no;
}
```

---

## 6. Demonstração dos três casos

```csharp
var bst = new ArvoreBinaria<int>();
bst.InserirVarios(50, 30, 70, 20, 40, 80, 35);

Console.WriteLine("── Árvore inicial ──");
bst.ExibirVisual();
// └── 50
//     ├── 70
//     │   └── 80
//     └── 30
//         ├── 40
//         │   └── 35
//         └── 20

// ─── Caso 1: remover nó folha ─────────────────────────────────────
bst.Remover(35);
Console.WriteLine("\n── Após remover 35 (folha — Caso 1) ──");
bst.ExibirVisual();
// └── 50
//     ├── 70  │   └── 80
//     └── 30
//         ├── 40
//         └── 20

// ─── Caso 2: remover nó com um filho ──────────────────────────────
bst.Remover(70);
Console.WriteLine("\n── Após remover 70 (um filho: 80 — Caso 2) ──");
bst.ExibirVisual();
// └── 50
//     ├── 80    ← [80] subiu
//     └── 30
//         ├── 40
//         └── 20

// ─── Caso 3: remover nó com dois filhos ───────────────────────────
bst.Remover(30);
Console.WriteLine("\n── Após remover 30 (dois filhos — Caso 3) ──");
bst.ExibirVisual();
// └── 50
//     ├── 80
//     └── 40   ← sucessor in-order de 30 = min({40}) = 40
//         └── 20

Console.WriteLine($"\nEstado final: {bst.Tamanho} nós | altura {bst.Altura}");
```

---

## ✏️ Fixando o Conteúdo

### Questões Objetivas

**Questão 1.** Ao remover um nó com dois filhos, qual nó é escolhido como substituto?

- a) O filho esquerdo diretamente
- b) O filho direito diretamente
- c) O menor valor da subárvore direita (sucessor in-order)
- d) O maior valor da subárvore esquerda (predecessor in-order)

<details>
<summary>🔍 Ver resposta</summary>

**Resposta: c)**

O sucessor in-order (mínimo da subárvore direita) é o único candidato que satisfaz simultaneamente:
- Ser maior que todos os valores à esquerda do nó removido ✅
- Ser menor que todos os demais valores à direita ✅
- Ter no máximo 1 filho (o direito) → fácil de remover ✅

A alternativa (d) — o predecessor in-order — também funcionaria corretamente, mas a maioria das implementações usa o sucessor.

</details>

---

**Questão 2.** Na remoção do Caso 3, o sucessor in-order pode ter no máximo:

- a) Zero filhos
- b) Um filho (o filho direito)
- c) Dois filhos
- d) Qualquer número de filhos

<details>
<summary>🔍 Ver resposta</summary>

**Resposta: b) Um filho (o filho direito)**

O sucessor in-order é definido como o **mínimo** da subárvore direita. Como é o menor dessa subárvore, não pode ter filho esquerdo (se tivesse, esse filho seria menor que ele — mas então ele não seria o mínimo). Portanto, o sucessor pode ter **apenas** um filho direito ou nenhum filho.

Isso é crucial: garante que a remoção do sucessor recai sempre no **Caso 1 ou 2**, nunca no Caso 3 — evitando recursão infinita.

</details>

---

**Questão 3.** Após remover o nó [30] da BST abaixo, qual fica na sua posição?

```
        [50]
       /    \
    [30]    [70]
    /  \
  [20] [40]
       /
     [35]
```

- a) [20] — filho esquerdo
- b) [35] — neto esquerdo
- c) [35] — sucessor in-order (mínimo de {40, 35})
- d) [40] — filho direito

<details>
<summary>🔍 Ver resposta</summary>

**Resposta: c) [35]**

O sucessor in-order de [30] = mínimo da subárvore direita de [30] = mínimo de {40, 35}.

O menor de {40, 35} é **35**. Portanto, 35 copia seu valor para onde estava 30, e o nó original do 35 é removido (era folha — Caso 1).

```
Resultado:
        [50]
       /    \
    [35]    [70]   ← 35 substituiu 30
    /  \
  [20] [40]
```

</details>

---

### Questões Discursivas

**Questão 4.** Trace manualmente a remoção de cada nó abaixo, em sequência, sobre a BST [50, 30, 70, 20, 40, 60, 80]. Após cada remoção, desenhe a árvore resultante e indique qual caso foi aplicado.

Sequência de remoções: **20**, **60**, **30**, **50**

<details>
<summary>💡 Ver resposta</summary>

```
BST inicial:
          [50]
         /    \
      [30]    [70]
      /  \    /  \
    [20][40][60][80]

Remover 20 (folha → Caso 1):
          [50]
         /    \
      [30]    [70]
         \    /  \
        [40][60][80]

Remover 60 (folha → Caso 1):
          [50]
         /    \
      [30]    [70]
         \       \
        [40]    [80]

Remover 30 (um filho: [40] → Caso 2):
          [50]
         /    \
      [40]    [70]
                 \
                [80]

Remover 50 (dois filhos: [40] e [70] → Caso 3):
  Sucessor in-order de 50 = mínimo de {70, 80} = 70
  50 vira 70; remove o [70] original (Caso 2: tem filho [80])
  
          [70]
         /    \
      [40]    [80]
```

</details>

---

**Questão 5.** Implemente o método `RemoverMinimo()` que remove o menor elemento da BST **sem** chamar `Remover(Minimo().Valor)`. O método deve ser mais eficiente — percorrendo apenas o caminho mais à esquerda.

<details>
<summary>💡 Ver resposta sugerida</summary>

```csharp
public void RemoverMinimo()
{
    if (_raiz is null) return;   // árvore vazia — nada a fazer

    // Caso especial: a raiz é o mínimo (não tem filho esquerdo)
    if (_raiz.Esquerdo is null)
    {
        _raiz = _raiz.Direito;   // filho direito (ou null) sobe para a raiz
        return;
    }

    // Percorre até o pai do nó mais à esquerda
    No<T> pai = _raiz;
    No<T> atual = _raiz.Esquerdo;

    while (atual.Esquerdo is not null)
    {
        pai   = atual;
        atual = atual.Esquerdo;
    }

    // 'atual' é o mínimo — pode ter filho direito (Caso 2) ou não (Caso 1)
    pai.Esquerdo = atual.Direito;   // conecta pai ao filho direito do mínimo
}

// Complexidade: O(h) — percorre apenas a borda esquerda
// Vantagem: não precisa pesquisar o valor mínimo separadamente
```

</details>

---

## 📚 Material de Apoio

- [VisuAlgo — BST Delete](https://visualgo.net/en/bst) — animate os três casos de remoção passo a passo
- [Princeton — BST Delete, seção 3.2](https://algs4.cs.princeton.edu/32bst/) — análise e animação do algoritmo de remoção

---

## Referências

- CORMEN, T. H. et al. *Algoritmos: teoria e prática*. 3. ed. Elsevier, 2012. p. 295–298.
- ZIVIANI, N. *Projeto de algoritmos*. 3. ed. Cengage, 2010. p. 229–233.

---

[← Tópico 3](03-principio-organizacao.md) | [→ Tópico 5: Algoritmos de Percurso — Pre-order, In-order e Post-order](05-algoritmos-percurso.md)
