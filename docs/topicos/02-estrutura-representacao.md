[← Tópico 1](01-conceitos-medidas.md) | [← Voltar ao início](../../README.md)

# Tópico 2 — Árvores Binárias de Pesquisa: Estrutura e Representação em C#

---

## 🎯 Objetivo de Aprendizagem

Ao final deste tópico, você será capaz de **compreender a estrutura e a representação de árvores binárias em C#**, reconhecendo como as relações hierárquicas entre os nós são modeladas por meio de classes e referências.

---

## 1. Do modelo mental ao código

O modelo mental de um nó é simples: uma **caixa** que guarda um valor e duas **setas** — uma apontando para o filho esquerdo, outra para o filho direito. Quando não há filho, a seta aponta para `null`.

```
    Modelo mental:                Representação em memória:

    ┌────────────┐                Nó [50]
    │   Valor    │ ─── 50         ├── Esquerdo ──→ Nó [30]
    │  Esquerdo  │ ──→ [30]       │                 ├── Esquerdo ──→ Nó [20]
    │   Direito  │ ──→ [70]       │                 └── Direito  ──→ Nó [40]
    └────────────┘                └── Direito  ──→ Nó [70]
                                                    └── Direito  ──→ Nó [80]
```

A hierarquia **existe apenas nas referências** — não em arrays, não em índices. Cada `No` é um objeto independente na memória, e a estrutura da árvore é definida pelas conexões entre eles.

---

## 2. A classe `No<T>` — modelando um nó

```csharp
// ┌──────────────────────────────────────────────────────────────────┐
// │  Arquivo: No.cs                                                  │
// │  Representa um único nó de uma árvore binária.                   │
// │                                                                  │
// │  Por que genérico?                                               │
// │  A mesma implementação serve para ArvoreBinaria<int>,            │
// │  ArvoreBinaria<string>, ArvoreBinaria<Produto> — sem duplicar   │
// │  código. A restrição IComparable<T> garante que podemos         │
// │  comparar valores entre si.                                      │
// └──────────────────────────────────────────────────────────────────┘

namespace ArvoreBinariaBST;

public class No<T> where T : IComparable<T>  // ← T deve ser comparável
{
    // ── O valor armazenado neste nó (a "chave" para comparações) ──
    public T Valor { get; set; }

    // ── Referência para o filho ESQUERDO (null = sem filho) ──
    public No<T>? Esquerdo { get; set; }

    // ── Referência para o filho DIREITO (null = sem filho) ──
    public No<T>? Direito  { get; set; }

    // ── Construtor: todo nó nasce como folha (sem filhos) ──
    public No(T valor)
    {
        Valor    = valor;
        Esquerdo = null;  // sem filho esquerdo inicialmente
        Direito  = null;  // sem filho direito inicialmente
    }

    // ── Propriedades auxiliares ──
    public bool EhFolha         => Esquerdo is null && Direito is null;
    public bool TemFilhoEsquerdo => Esquerdo is not null;
    public bool TemFilhoDireito  => Direito  is not null;
    public int  NumeroDeFilhos   => (TemFilhoEsquerdo ? 1 : 0) + (TemFilhoDireito ? 1 : 0);

    public override string ToString() => $"[{Valor}]";
}
```

### Entendendo `IComparable<T>`

A restrição `where T : IComparable<T>` é o que permite comparar valores na BST. O método `CompareTo` retorna:

```csharp
int resultado = a.CompareTo(b);
// resultado < 0  →  a < b   (vai para a esquerda)
// resultado == 0 →  a == b  (duplicata — ignorar)
// resultado > 0  →  a > b   (vai para a direita)
```

Tipos que já implementam `IComparable<T>`: `int`, `double`, `string`, `DateTime`, e qualquer tipo que você implementar.

---

## 3. Construindo uma árvore manualmente

Antes de implementar inserção automática, veja como montar uma árvore "na mão" — isso solidifica o entendimento das referências:

```csharp
// ── Cria os nós individualmente ──
No<int> raiz = new(50);
raiz.Esquerdo = new(30);
raiz.Direito  = new(70);
raiz.Esquerdo.Esquerdo = new(20);
raiz.Esquerdo.Direito  = new(40);
raiz.Direito.Direito   = new(80);

// ── A estrutura que acabamos de criar ──
//          [50]
//         /    \
//      [30]    [70]
//      /  \      \
//    [20] [40]  [80]

// ── Acessando valores via referências encadeadas ──
Console.WriteLine(raiz.Valor);                       // 50
Console.WriteLine(raiz.Esquerdo.Valor);              // 30
Console.WriteLine(raiz.Esquerdo.Direito.Valor);      // 40
Console.WriteLine(raiz.Esquerdo.EhFolha);            // False  (tem filhos)
Console.WriteLine(raiz.Esquerdo.Direito.EhFolha);    // True   (40 é folha)
Console.WriteLine(raiz.Esquerdo.NumeroDeFilhos);      // 2
```

---

## 4. A classe `ArvoreBinaria<T>`

A árvore em si é simples: guarda apenas uma referência para a **raiz**. Toda a estrutura vive nas referências encadeadas dos nós.

```csharp
// ┌──────────────────────────────────────────────────────────────────┐
// │  Arquivo: ArvoreBinaria.cs                                       │
// │  Mantém a propriedade BST: para todo nó N,                       │
// │    todos os valores na subárvore esquerda  <  N.Valor            │
// │    todos os valores na subárvore direita   >  N.Valor            │
// └──────────────────────────────────────────────────────────────────┘

public class ArvoreBinaria<T> where T : IComparable<T>
{
    // ── Único ponto de entrada para a estrutura ──
    // Se _raiz == null, a árvore está vazia
    protected No<T>? _raiz;

    public bool EstaVazia => _raiz is null;

    // ── Altura: calculada recursivamente ──
    // Árvore vazia → -1  |  Folha → 0  |  Raiz → altura da árvore
    public int Altura => CalcularAltura(_raiz);

    private int CalcularAltura(No<T>? no)
    {
        if (no is null) return -1;                                   // caso base: vazio
        int altEsq = CalcularAltura(no.Esquerdo);
        int altDir  = CalcularAltura(no.Direito);
        return 1 + Math.Max(altEsq, altDir);   // 1 + maior altura entre os filhos
    }

    // ── Tamanho: conta todos os nós recursivamente ──
    public int Tamanho => ContarNos(_raiz);

    private int ContarNos(No<T>? no)
        => no is null ? 0 : 1 + ContarNos(no.Esquerdo) + ContarNos(no.Direito);
}
```

---

## 5. Exibindo a árvore visualmente no console

Uma função de debug essencial — exibe a estrutura da árvore como diagrama de árvore no console:

```csharp
/// <summary>
/// Exibe a árvore no console, rotacionada 90° anti-horária.
/// O filho DIREITO aparece ACIMA, o filho ESQUERDO abaixo.
/// Exemplo de saída para [50, 30, 70, 20, 40, 80]:
///
///     └── 50
///         ├── 70
///         │   └── 80
///         └── 30
///             ├── 40
///             └── 20
/// </summary>
public void ExibirVisual()
{
    if (_raiz is null) { Console.WriteLine("(árvore vazia)"); return; }
    ExibirVisualInterno(_raiz, prefixo: "", ehUltimo: true);
}

private void ExibirVisualInterno(No<T>? no, string prefixo, bool ehUltimo)
{
    if (no is null) return;

    Console.Write(prefixo);
    Console.Write(ehUltimo ? "└── " : "├── ");  // ← conector visual
    Console.WriteLine(no.Valor);

    string novoPrefixo = prefixo + (ehUltimo ? "    " : "│   ");

    if (no.Direito is not null || no.Esquerdo is not null)
    {
        // Exibe filho direito primeiro (fica visualmente acima)
        ExibirVisualInterno(no.Direito,  novoPrefixo, ehUltimo: no.Esquerdo is null);
        ExibirVisualInterno(no.Esquerdo, novoPrefixo, ehUltimo: true);
    }
}
```

---

## 6. Árvore binária vs. BST

É crucial distinguir os dois conceitos:

| | Árvore Binária | BST |
|---|---|---|
| **Restrição** | Cada nó tem no máximo 2 filhos | Árvore binária **com ordenação** |
| **Busca eficiente?** | Não — sem regra de posição | Sim — O(log n) |
| **Exemplo válido** | [5] com filhos [9] e [2] | [5] com filhos [3] e [7] |

```
Árvore Binária (qualquer):      BST (com ordenação):

      [5]                              [5]
     /   \                            /   \
   [9]   [2]    ← válida como        [3]   [7]   ← válida como BST
   /       \      árvore binária     /       \     esq < raiz < dir
  [1]      [8]                     [1]       [9]
```

---

## ✏️ Fixando o Conteúdo

### Questões Objetivas

**Questão 1.** Por que a classe `No<T>` usa a restrição `where T : IComparable<T>`?

- a) Para garantir que T tenha um construtor sem parâmetros
- b) Para que os valores possam ser comparados entre si com `CompareTo()`
- c) Para que T seja um tipo de referência (classe)
- d) Para evitar duplicatas na árvore

<details>
<summary>🔍 Ver resposta</summary>

**Resposta: b)**

A BST precisa comparar valores para decidir se um novo elemento vai para a esquerda ou direita. A interface `IComparable<T>` fornece o método `CompareTo()`. Sem essa restrição, o compilador não saberia que T suporta comparação — qualquer tipo poderia ser usado, inclusive tipos sem ordem natural.

</details>

---

**Questão 2.** O código abaixo calcula a altura de uma árvore. Qual é a altura de uma árvore com um único nó (a raiz, sem filhos)?

```csharp
int CalcularAltura(No<int>? no)
{
    if (no is null) return -1;
    return 1 + Math.Max(CalcularAltura(no.Esquerdo), CalcularAltura(no.Direito));
}
```

- a) -1
- b) 0
- c) 1
- d) 2

<details>
<summary>🔍 Ver resposta</summary>

**Resposta: b) 0**

Para o nó raiz sem filhos:
```
CalcularAltura(raiz):
  esq = CalcularAltura(null) = -1
  dir = CalcularAltura(null) = -1
  return 1 + Max(-1, -1) = 1 + (-1) = 0
```

Uma folha tem altura 0. Uma árvore vazia tem altura −1 (convensão).

</details>

---

**Questão 3.** A árvore abaixo é uma BST válida?

```
      [10]
     /    \
   [5]    [15]
          /
        [8]
```

- a) Sim — cada nó respeita a relação com seu pai imediato
- b) Não — o nó [8] viola a propriedade da BST

<details>
<summary>🔍 Ver resposta</summary>

**Resposta: b) Não**

O nó [8] está na subárvore **direita** de [10]. Pela propriedade da BST, **todos** os valores na subárvore direita devem ser **maiores** que [10]. Mas 8 < 10 — **violação!**

Verificar apenas o pai imediato (8 < 15 ✅) não é suficiente. É preciso verificar **todos** os ancestrais.

</details>

---

### Questões Discursivas

**Questão 4.** Escreva o código C# para criar manualmente a árvore:

```
      [100]
      /   \
   [50]  [150]
   /
 [25]
```

Em seguida, acesse e imprima o valor do nó mais à esquerda usando encadeamento de referências.

<details>
<summary>💡 Ver resposta</summary>

```csharp
No<int> raiz = new(100);
raiz.Esquerdo = new(50);
raiz.Direito  = new(150);
raiz.Esquerdo.Esquerdo = new(25);

// Acesso encadeado ao nó mais à esquerda
Console.WriteLine(raiz.Esquerdo.Esquerdo.Valor); // 25

// Verificações
Console.WriteLine(raiz.EhFolha);                        // False
Console.WriteLine(raiz.Esquerdo.EhFolha);               // False
Console.WriteLine(raiz.Esquerdo.Esquerdo.EhFolha);      // True
Console.WriteLine(raiz.Esquerdo.Esquerdo.NumeroDeFilhos); // 0
```

</details>

---

**Questão 5.** Implemente o método `ContarFolhas(No<T>? no)` que conta quantas folhas a árvore possui. Use recursão.

<details>
<summary>💡 Ver resposta sugerida</summary>

```csharp
private int ContarFolhas(No<T>? no)
{
    if (no is null)    return 0;  // árvore vazia: 0 folhas
    if (no.EhFolha)   return 1;  // folha: conta como 1

    // Nó interno: soma as folhas da esquerda e da direita
    return ContarFolhas(no.Esquerdo) + ContarFolhas(no.Direito);
}

// Método público
public int ContarFolhas() => ContarFolhas(_raiz);
```

**Por que funciona?** O algoritmo percorre toda a árvore em pós-ordem (filhos antes do pai). Quando encontra uma folha, conta 1. Para nós internos, soma as folhas de ambas as subárvores. A recursão garante que todas as folhas são contadas exatamente uma vez.

</details>

---

## 📚 Material de Apoio

- [C# — Genéricos e IComparable](https://learn.microsoft.com/pt-br/dotnet/csharp/fundamentals/types/generics) — entenda `where T : IComparable<T>`
- [VisuAlgo — BST](https://visualgo.net/en/bst) — visualize a estrutura de uma BST construída passo a passo

---

## Referências

- CORMEN, T. H. et al. *Algoritmos: teoria e prática*. 3. ed. Elsevier, 2012. Cap. 12.
- DEITEL, P.; DEITEL, H. *C# 6 for Programmers*. 6. ed. Pearson, 2016.

---

[← Tópico 1](01-conceitos-medidas.md) | [→ Tópico 3: Inserção e Pesquisa em Árvores Binárias de Pesquisa](03-principio-organizacao.md)
