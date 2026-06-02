[← Voltar ao início](../README.md)

# Aplicação Prática — Dicionário Digital com BST

---

## Contexto

Na motivação desta UDA vimos o problema: um dicionário com 200.000 palavras em que o usuário precisa de resposta em menos de 1 milissegundo.

Agora você vai implementar esse dicionário — do zero — usando uma **Árvore Binária de Pesquisa**.

O exemplo é simples: palavras entram, são buscadas e saem. Mas ele demonstra exatamente por que a BST é a estrutura certa para esse problema.

---

## O que você vai implementar

```
┌────────────────────────────────────────────┐
│           DICIONÁRIO DIGITAL               │
├────────────────────────────────────────────┤
│  + Adicionar palavra                       │
│  ? Buscar palavra   → existe / não existe  │
│  - Remover palavra                         │
│  ≡ Listar todas    → ordem alfabética      │
└────────────────────────────────────────────┘
```

**Requisitos:**

1. **Inserir** uma palavra → O(log n)
2. **Buscar** uma palavra → O(log n), responde `true` ou `false`
3. **Remover** uma palavra → O(log n)
4. **Listar tudo** em ordem alfabética → O(n), sem custo extra de ordenação
5. **Contar** quantas palavras o dicionário contém

---

## Ponto de partida

Use a classe `ArvoreBinaria<string>` que você implementou nos tópicos anteriores. A BST de strings funciona diretamente — a comparação de strings em C# usa ordem lexicográfica (alfabética).

```csharp
// Estrutura mínima esperada
public class Dicionario
{
    private ArvoreBinaria<string> _arvore = new();

    public void Adicionar(string palavra)   { /* TODO */ }
    public bool Buscar(string palavra)      { /* TODO */ }
    public bool Remover(string palavra)     { /* TODO */ }
    public IEnumerable<string> Listar()     { /* TODO */ }
    public int  Total                       { /* TODO */ }
}
```

---

## Casos de teste — seu programa deve produzir esta saída

```csharp
var dic = new Dicionario();

// Inserindo palavras fora de ordem alfabética
dic.Adicionar("programação");
dic.Adicionar("algoritmo");
dic.Adicionar("recursão");
dic.Adicionar("estrutura");
dic.Adicionar("dados");
dic.Adicionar("árvore");
dic.Adicionar("nó");

Console.WriteLine($"Total: {dic.Total} palavras");
// → Total: 7 palavras

// Busca
Console.WriteLine(dic.Buscar("algoritmo"));   // → True
Console.WriteLine(dic.Buscar("grafo"));       // → False

// Listar em ordem alfabética — sem nenhuma etapa de ordenação!
foreach (string p in dic.Listar())
    Console.Write(p + "  ");
// → algoritmo  árvore  dados  estrutura  nó  programação  recursão

// Remover
dic.Remover("dados");
Console.WriteLine($"\nApós remover 'dados': {dic.Total} palavras");
// → Após remover 'dados': 6 palavras

// Listar novamente
foreach (string p in dic.Listar())
    Console.Write(p + "  ");
// → algoritmo  árvore  estrutura  nó  programação  recursão
```

---

## Questões para refletir antes de ver a resolução

1. Por que `Listar()` retorna as palavras em **ordem alfabética** sem nenhuma etapa de ordenação separada?

2. Se você inserisse as mesmas 7 palavras em **ordem alfabética** (de "algoritmo" a "recursão"), a BST ainda funcionaria corretamente? O desempenho seria o mesmo?

3. Qual operação da `ArvoreBinaria<string>` corresponde a cada método do `Dicionario`?

---

> ⚠️ **Tente implementar antes de consultar a [resolução](aplicacao-pratica-resolucao.md).**

---

[← Voltar ao início](../README.md) | [Ver resolução →](aplicacao-pratica-resolucao.md)
