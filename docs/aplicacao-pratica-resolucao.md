[← Voltar ao início](../README.md) | [← Enunciado](aplicacao-pratica.md)

# Aplicação Prática — Resolução

> ⚠️ **Você tentou implementar antes de chegar aqui?**
> Se não tentou, volte ao [enunciado](aplicacao-pratica.md). O aprendizado vem do processo.

---

## Resolução

A implementação é direta: o `Dicionario` é apenas um _wrapper_ da `ArvoreBinaria<string>`, expondo uma interface com nomes que fazem sentido para o domínio de um dicionário.

```csharp
// ┌──────────────────────────────────────────────────────────────────┐
// │  Dicionario.cs                                                   │
// │  Dicionário digital implementado sobre uma BST de strings.       │
// └──────────────────────────────────────────────────────────────────┘

public class Dicionario
{
    private readonly ArvoreBinaria<string> _arvore = new();
    private int _total = 0;

    public int Total => _total;

    // ── Adicionar ──────────────────────────────────────────────────
    // BST.Inserir() já mantém a propriedade de ordenação.
    // Complexidade: O(log n) para uma árvore balanceada.
    public void Adicionar(string palavra)
    {
        string p = palavra.Trim().ToLower();   // normaliza para comparação justa
        if (!_arvore.Contem(p))
        {
            _arvore.Inserir(p);
            _total++;
        }
    }

    // ── Buscar ─────────────────────────────────────────────────────
    // A BST descarta metade dos candidatos a cada comparação: O(log n).
    public bool Buscar(string palavra)
        => _arvore.Contem(palavra.Trim().ToLower());

    // ── Remover ────────────────────────────────────────────────────
    // Aplica um dos três casos de remoção da BST: O(log n).
    public bool Remover(string palavra)
    {
        string p = palavra.Trim().ToLower();
        if (!_arvore.Contem(p)) return false;
        _arvore.Remover(p);
        _total--;
        return true;
    }

    // ── Listar ─────────────────────────────────────────────────────
    // Percurso EM-ORDEM: Esquerda → Raiz → Direita.
    // Numa BST de strings, esse percurso retorna as palavras em
    // ordem ALFABÉTICA — sem nenhum passo de ordenação adicional!
    public IEnumerable<string> Listar()
        => _arvore.EmOrdem();
}
```

---

## Programa completo

```csharp
using System;
using System.Collections.Generic;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var dic = new Dicionario();

// ── Inserindo palavras fora de ordem alfabética ────────────────────
string[] palavras = {
    "programação", "algoritmo", "recursão",
    "estrutura", "dados", "árvore", "nó"
};

foreach (string p in palavras)
    dic.Adicionar(p);

Console.WriteLine($"Total: {dic.Total} palavras\n");

// ── Estrutura interna da BST ───────────────────────────────────────
// (opcional — para visualizar como as palavras foram organizadas)
Console.WriteLine("Estrutura interna da BST:");
// dic.ExibirVisual();   ← descomente para ver a árvore

// ── Busca ──────────────────────────────────────────────────────────
Console.WriteLine("Busca:");
Console.WriteLine($"  'algoritmo' → {dic.Buscar("algoritmo")}");  // True
Console.WriteLine($"  'grafo'     → {dic.Buscar("grafo")}");      // False

// ── Listar em ordem alfabética ─────────────────────────────────────
Console.WriteLine("\nTodas as palavras (ordem alfabética):");
Console.WriteLine("  " + string.Join("  ", dic.Listar()));
// algoritmo  árvore  dados  estrutura  nó  programação  recursão

// ── Remover ────────────────────────────────────────────────────────
dic.Remover("dados");
Console.WriteLine($"\nApós remover 'dados': {dic.Total} palavras");
Console.WriteLine("  " + string.Join("  ", dic.Listar()));
// algoritmo  árvore  estrutura  nó  programação  recursão
```

**Saída:**

```
Total: 7 palavras

Busca:
  'algoritmo' → True
  'grafo'     → False

Todas as palavras (ordem alfabética):
  algoritmo  árvore  dados  estrutura  nó  programação  recursão

Após remover 'dados': 6 palavras
  algoritmo  árvore  estrutura  nó  programação  recursão
```

---

## Respostas às questões de reflexão

<details>
<summary>1. Por que Listar() retorna em ordem alfabética sem custo de ordenação?</summary>

O percurso **em-ordem** de uma BST visita os nós em ordem crescente pela propriedade de ordenação: todo nó à esquerda é menor, toda nó à direita é maior.

Para strings em C#, "menor" = lexicograficamente anterior = ordem alfabética.

A BST organiza as palavras na estrutura conforme são inseridas — o percurso em-ordem aproveita essa organização para entregar os resultados já ordenados, sem nenhum algoritmo de sorting adicional.

</details>

<details>
<summary>2. O que acontece se as palavras forem inseridas em ordem alfabética?</summary>

A BST funciona **corretamente** — os resultados de busca, remoção e listagem são os mesmos.

Porém, o **desempenho degrada**: como cada nova palavra é sempre maior que a anterior, ela sempre vai para a direita do último nó inserido. A árvore vira uma lista ligada com altura n−1.

```
Inserindo em ordem: algoritmo → árvore → dados → estrutura → ...

[algoritmo]
    \
  [árvore]
       \
     [dados]
          \
        [estrutura]
             \
           ...   ← altura = n−1, busca em O(n)
```

Esse é o problema do **desbalanceamento progressivo** — resolvido pela **Árvore AVL** (Tópico 6), que reequilibra a árvore automaticamente após cada inserção.

</details>

<details>
<summary>3. Qual operação da BST corresponde a cada método do Dicionario?</summary>

| Método do `Dicionario` | Método da BST | Complexidade |
|------------------------|--------------|:------------:|
| `Adicionar(p)` | `Inserir(p)` | O(log n) |
| `Buscar(p)` | `Contem(p)` / `PesquisarIterativo(p)` | O(log n) |
| `Remover(p)` | `Remover(p)` | O(log n) |
| `Listar()` | `EmOrdem()` | O(n) |

O `Dicionario` é um **wrapper** da BST — ele traduz operações do domínio (palavras de um dicionário) para as operações da estrutura de dados.

</details>

---

## Ponto de partida para ir além

Com esse dicionário funcionando, você já tem o núcleo de vários sistemas reais. Para ir além:

- **Busca por prefixo** ("todas as palavras que começam com 'est'"): percorra o em-ordem com um filtro `StartsWith`
- **Dicionário persistente**: serialize o em-ordem em um arquivo; ao recarregar, insira a sequência já ordenada em uma **AVL** (não em BST simples!)
- **Case-insensitive melhorado**: passe um `Comparer` customizado à BST para tratar acentos (ex: "arvore" == "árvore")

---

[← Voltar ao início](../README.md) | [← Enunciado](aplicacao-pratica.md)
