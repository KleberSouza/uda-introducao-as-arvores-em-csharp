[← Tópico 4](04-operacoes-fundamentais.md) | [← Voltar ao início](../../README.md)

# Tópico 5 — Algoritmos de Percurso: Pre-order, In-order e Post-order

---

## 🎯 Objetivo de Aprendizagem

Ao final deste tópico, você será capaz de **compreender os métodos de percurso de árvores binárias**, reconhecendo a sequência de visitação e sua implementação recursiva em C#.

---

## 1. O que é um percurso?

Um **percurso** (*traversal*) é uma estratégia para visitar todos os nós de uma árvore **exatamente uma vez**, em uma **ordem bem definida**. A ordem de visitação determina para que finalidade o percurso é útil.

Há quatro percursos clássicos:

| Percurso | Estratégia | Implementação |
|----------|-----------|--------------|
| **Pré-ordem** | Raiz → Esquerda → Direita | Recursiva |
| **Em-ordem** | Esquerda → Raiz → Direita | Recursiva |
| **Pós-ordem** | Esquerda → Direita → Raiz | Recursiva |
| **Em largura** | Nível por nível | Iterativa com fila |

**Árvore de referência** para todos os exemplos:

```
        [50]
       /    \
    [30]    [70]
    /  \      \
  [20] [40]  [80]
```

> 💡 **Estratégia de implementação:** cada percurso recebe uma `List<int>` e a preenche recursivamente. Ao final, a lista contém os valores na ordem visitada.

---

## 2. Pré-ordem — Raiz → Esquerda → Direita

O nó é visitado **antes** dos seus filhos. A raiz é sempre o **primeiro** elemento.

```
Trace visual:
  Visit [50] → adiciona 50
    Visit [30] → adiciona 30
      Visit [20] → adiciona 20  (folha)
      Visit [40] → adiciona 40  (folha)
    Visit [70] → adiciona 70
      Visit [80] → adiciona 80  (folha)

Resultado: [ 50, 30, 20, 40, 70, 80 ]
```

**Quando usar:** copiar ou gravar a estrutura da árvore em arquivo — como a raiz vem primeiro, ao reler a sequência e inserir em ordem, a árvore é reconstruída com a mesma estrutura.

```csharp
// ┌──────────────────────────────────────────────────────────────┐
// │  Pré-ordem: Raiz → Esquerda → Direita                        │
// │  Retorna uma List<T> com os valores na ordem visitada.       │
// └──────────────────────────────────────────────────────────────┘

public List<T> PreOrdem()
{
    var resultado = new List<T>();    // lista que vai acumulando os valores
    PreOrdemInterno(_raiz, resultado);
    return resultado;
}

private void PreOrdemInterno(No<T>? no, List<T> resultado)
{
    if (no is null) return;           // caso base: nó vazio, nada a fazer

    resultado.Add(no.Valor);          // 1. Visita a RAIZ  → adiciona na lista
    PreOrdemInterno(no.Esquerdo, resultado);  // 2. Percorre a ESQUERDA
    PreOrdemInterno(no.Direito,  resultado);  // 3. Percorre a DIREITA
}
```

---

## 3. Em-ordem — Esquerda → Raiz → Direita

O nó é visitado **entre** seus filhos.

```
Trace visual:
  Desce à esquerda de 50 → chega em [20] (folha) → adiciona 20
  Sobe → adiciona 30
  Vai à direita de 30 → [40] (folha) → adiciona 40
  Sobe → adiciona 50
  Vai à direita de 50 → [70] (sem filho esquerdo) → adiciona 70
  Vai à direita de 70 → [80] (folha) → adiciona 80

Resultado: [ 20, 30, 40, 50, 70, 80 ]  ← ORDEM CRESCENTE!
```

> ⭐ **Propriedade fundamental:** o percurso em-ordem de **qualquer BST válida** sempre retorna os valores em **ordem crescente**. Isso é consequência direta da propriedade de ordenação da BST.

**Quando usar:** listar os elementos em ordem crescente; converter BST em array ordenado.

```csharp
// ┌──────────────────────────────────────────────────────────────┐
// │  Em-ordem: Esquerda → Raiz → Direita                         │
// │  Em uma BST, sempre retorna em ORDEM CRESCENTE.              │
// └──────────────────────────────────────────────────────────────┘

public List<T> EmOrdem()
{
    var resultado = new List<T>();
    EmOrdemInterno(_raiz, resultado);
    return resultado;
}

private void EmOrdemInterno(No<T>? no, List<T> resultado)
{
    if (no is null) return;

    EmOrdemInterno(no.Esquerdo, resultado);  // 1. Percorre a ESQUERDA
    resultado.Add(no.Valor);                 // 2. Visita a RAIZ  → adiciona na lista
    EmOrdemInterno(no.Direito,  resultado);  // 3. Percorre a DIREITA
}
```

---

## 4. Pós-ordem — Esquerda → Direita → Raiz

O nó é visitado **depois** dos seus filhos. A raiz é sempre o **último** elemento.

```
Trace visual:
  Desce até [20] (folha) → adiciona 20
  Volta → [40] (folha) → adiciona 40
  Sobe → adiciona 30  (depois de ambos os filhos)
  Desce à direita → [80] (folha) → adiciona 80
  Sobe → adiciona 70
  Sobe → adiciona 50  (por último — é a raiz!)

Resultado: [ 20, 40, 30, 80, 70, 50 ]
```

**Quando usar:** calcular altura ou tamanho da árvore — o nó só pode ser processado depois de saber o resultado dos seus filhos.

```csharp
// ┌──────────────────────────────────────────────────────────────┐
// │  Pós-ordem: Esquerda → Direita → Raiz                        │
// │  A raiz é sempre o último elemento visitado.                 │
// └──────────────────────────────────────────────────────────────┘

public List<T> PosOrdem()
{
    var resultado = new List<T>();
    PosOrdemInterno(_raiz, resultado);
    return resultado;
}

private void PosOrdemInterno(No<T>? no, List<T> resultado)
{
    if (no is null) return;

    PosOrdemInterno(no.Esquerdo, resultado);  // 1. Percorre a ESQUERDA
    PosOrdemInterno(no.Direito,  resultado);  // 2. Percorre a DIREITA
    resultado.Add(no.Valor);                  // 3. Visita a RAIZ  → adiciona por último
}
```

---

## 5. Em largura (BFS) — Nível por nível

Visita os nós **nível por nível**, da esquerda para a direita. Usa uma **fila** (*Queue*) — não é recursivo.

```
Trace visual:
  Fila: [50]
  Retira 50 → adiciona 50 · Enfileira: [30, 70]
  Fila: [30, 70]
  Retira 30 → adiciona 30 · Enfileira: [70, 20, 40]
  Retira 70 → adiciona 70 · Enfileira: [20, 40, 80]
  Retira 20 → adiciona 20  (sem filhos)
  Retira 40 → adiciona 40  (sem filhos)
  Retira 80 → adiciona 80  (sem filhos)

Resultado: [ 50, 30, 70, 20, 40, 80 ]
            ↑        ↑           ↑
          nível 0  nível 1    nível 2
```

> 💡 **Por que fila?** A fila garante a ordem FIFO — o que entra primeiro sai primeiro. Enfileiramos a raiz, depois seus filhos, depois os filhos dos filhos. Isso processa naturalmente nível por nível.

```csharp
// ┌──────────────────────────────────────────────────────────────┐
// │  Em largura: nível por nível, usando uma fila (Queue)        │
// │  NÃO é recursivo.                                            │
// └──────────────────────────────────────────────────────────────┘

public List<T> EmLargura()
{
    var resultado = new List<T>();

    if (_raiz is null) return resultado;   // árvore vazia

    var fila = new Queue<No<T>>();
    fila.Enqueue(_raiz);                   // começa com a raiz na fila

    while (fila.Count > 0)
    {
        No<T> atual = fila.Dequeue();      // retira o próximo da fila
        resultado.Add(atual.Valor);        // visita o nó

        // Enfileira os filhos — serão visitados nas próximas rodadas
        if (atual.Esquerdo is not null) fila.Enqueue(atual.Esquerdo);
        if (atual.Direito  is not null) fila.Enqueue(atual.Direito);
    }

    return resultado;
}
```

---

## 6. Comparando os quatro percursos

```csharp
var bst = new ArvoreBinaria<int>();
bst.InserirVarios(50, 30, 70, 20, 40, 80);

List<int> preOrdem  = bst.PreOrdem();
List<int> emOrdem   = bst.EmOrdem();
List<int> posOrdem  = bst.PosOrdem();
List<int> emLargura = bst.EmLargura();

Console.WriteLine("Pré-ordem:  " + string.Join(", ", preOrdem));
// Pré-ordem:  50, 30, 20, 40, 70, 80

Console.WriteLine("Em-ordem:   " + string.Join(", ", emOrdem));
// Em-ordem:   20, 30, 40, 50, 70, 80  ← CRESCENTE!

Console.WriteLine("Pós-ordem:  " + string.Join(", ", posOrdem));
// Pós-ordem:  20, 40, 30, 80, 70, 50

Console.WriteLine("Em largura: " + string.Join(", ", emLargura));
// Em largura: 50, 30, 70, 20, 40, 80
```

### Tabela de escolha

| Situação | Percurso ideal | Por quê |
|----------|---------------|---------|
| Listar em ordem crescente | **Em-ordem** | Propriedade BST garante crescente |
| Salvar e reconstruir a árvore | **Pré-ordem** | Raiz vem primeiro — ao reler, a estrutura é recriada |
| Calcular altura ou tamanho | **Pós-ordem** | Filhos processados antes do pai |
| Imprimir nível por nível | **Em largura** | Queue garante visita nível a nível |

---

## 7. Aplicação — BST como lista ordenada automática

```csharp
// Insere linguagens fora de ordem alfabética
var linguagens = new ArvoreBinaria<string>();
linguagens.InserirVarios("python", "csharp", "java", "rust", "go", "kotlin");

// Em-ordem retorna em ordem ALFABÉTICA — sem nenhuma ordenação adicional!
List<string> ordenadas = linguagens.EmOrdem();

Console.WriteLine(string.Join(", ", ordenadas));
// csharp, go, java, kotlin, python, rust
```

---

## ✏️ Fixando o Conteúdo

### Questões Objetivas

**Questão 1.** Para a árvore abaixo, qual é a saída do percurso pré-ordem?

```
      [8]
     /   \
   [4]   [12]
   / \
  [2] [6]
```

- a) 2, 4, 6, 8, 12
- b) 8, 4, 2, 6, 12
- c) 2, 6, 4, 12, 8
- d) 8, 12, 4, 6, 2

<details>
<summary>🔍 Ver resposta</summary>

**Resposta: b) 8, 4, 2, 6, 12**

Pré-ordem: Raiz → Esquerda → Direita

```
Visita [8]  → 8
  Esquerda → [4]
    Esquerda → [2] (folha) → 2
    Direita  → [6] (folha) → 6
  Direita  → [12] (folha) → 12
```

Resultado: **8, 4, 2, 6, 12**

</details>

---

**Questão 2.** Para a mesma árvore da questão anterior, qual é a saída do percurso em-ordem?

- a) 8, 4, 2, 6, 12
- b) 2, 6, 4, 12, 8
- c) 2, 4, 6, 8, 12
- d) 8, 4, 12, 2, 6

<details>
<summary>🔍 Ver resposta</summary>

**Resposta: c) 2, 4, 6, 8, 12**

Em-ordem: Esquerda → Raiz → Direita

```
Esquerda de 8 → [4]
  Esquerda de 4 → [2] (folha) → 2
  Raiz [4] → 4
  Direita de 4 → [6] (folha) → 6
Raiz [8] → 8
Direita de 8 → [12] (folha) → 12
```

Resultado: **2, 4, 6, 8, 12** ← ordem crescente ✅

</details>

---

**Questão 3.** Qual percurso usa uma **fila** (*Queue*) na implementação?

- a) Pré-ordem
- b) Em-ordem
- c) Pós-ordem
- d) Em largura (BFS)

<details>
<summary>🔍 Ver resposta</summary>

**Resposta: d) Em largura (BFS)**

Os percursos pré, em e pós-ordem são implementados com **recursão** — usam a pilha de chamadas do programa implicitamente. O percurso em largura usa uma **fila** explicitamente, para garantir que os nós são visitados nível por nível (o primeiro a entrar na fila é o primeiro a sair).

</details>

---

### Questões Discursivas

**Questão 4.** Para a árvore abaixo, trace manualmente os percursos pré-ordem, em-ordem e pós-ordem. Liste a sequência de valores em cada caso.

```
        [10]
       /    \
     [5]    [15]
     / \    /
   [3] [7][12]
```

<details>
<summary>💡 Ver resposta</summary>

```
Pré-ordem  (Raiz → Esq → Dir): 10, 5, 3, 7, 15, 12
Em-ordem   (Esq → Raiz → Dir): 3, 5, 7, 10, 12, 15  ← crescente ✅
Pós-ordem  (Esq → Dir → Raiz): 3, 7, 5, 12, 15, 10
```

**Traçando o em-ordem passo a passo:**
```
→ desce à esquerda de 10 → [5]
  → desce à esquerda de 5 → [3] (folha) → adiciona 3
  → sobe → adiciona 5
  → direita de 5 → [7] (folha) → adiciona 7
→ sobe → adiciona 10
→ direita de 10 → [15]
  → esquerda de 15 → [12] (folha) → adiciona 12
  → sobe → adiciona 15
```

</details>

---

**Questão 5.** Por que o percurso **pré-ordem** permite reconstruir a BST original, mas o **em-ordem** sozinho não permite?

<details>
<summary>💡 Ver resposta sugerida</summary>

**Pré-ordem permite reconstruir** porque o **primeiro elemento é sempre a raiz**. Ao reler a sequência e inserir os valores em ordem (com as mesmas regras da BST), a árvore é recriada com a mesma estrutura.

**Em-ordem não permite** porque a sequência em-ordem de qualquer BST com os mesmos elementos é sempre a mesma — em ordem crescente — independente de qual é a raiz. Com a sequência `[3, 5, 7, 10, 12, 15]` não há como saber se a raiz é 10, 5 ou qualquer outro valor.

**Exemplo:** os três formatos abaixo produzem o mesmo em-ordem `[3, 5, 7, 10]`:
```
  [5]          [7]          [3]
  / \          / \             \
[3] [7]     [5] [10]           [5]
      \      /                    \
      [10] [3]                    [7]
                                     \
                                     [10]
```
Todos têm em-ordem: 3, 5, 7, 10 — mas são árvores completamente diferentes.

</details>

---

## 📚 Material de Apoio

- [VisuAlgo — BST Traversals](https://visualgo.net/en/bst) — visualize cada percurso animado passo a passo
- [Algorithms — Princeton, seção 3.2](https://algs4.cs.princeton.edu/32bst/) — animação dos percursos em-ordem e pré-ordem

---

## Referências

- CORMEN, T. H. et al. *Algoritmos: teoria e prática*. 3. ed. Elsevier, 2012. p. 287–295.
- ZIVIANI, N. *Projeto de algoritmos*. 3. ed. Cengage, 2010. Cap. 5.

---

[← Tópico 4](04-operacoes-fundamentais.md) | [→ Tópico 6: Complexidade de Árvores Binárias de Pesquisa e Balanceamento AVL](06-complexidade-balanceamento.md)
