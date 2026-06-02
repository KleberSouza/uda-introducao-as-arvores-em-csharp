# Introdução às Árvores em C#

> **Unidade Digital de Aprendizagem (UDA)** · PUC Minas

---

## Apresentação

Esta UDA apresenta as **Árvores Binárias de Pesquisa** (ABP), do inglês *Binary Search Tree* (BST), e as Árvores AVL, estruturas hierárquicas fundamentais para a organização eficiente de dados. Essas estruturas permitem realizar operações de busca, inserção e remoção de elementos de forma rápida, sendo que as árvores AVL utilizam mecanismos de balanceamento que garantem desempenho logarítmico **O(log n)** mesmo em grandes volumes de dados.

Ao longo de seis tópicos, você parte dos conceitos básicos de estruturas hierárquicas até a implementação completa em C#, com análise de complexidade e aplicação prática em um sistema real.

---

## Motivação

Imagine que você precisa implementar o mecanismo de busca de um dicionário digital com **200.000 palavras**. O usuário digita e espera resposta em menos de 1 milissegundo.

| Abordagem | Busca (200k palavras) | Inserção dinâmica | Viável? |
|-----------|:--------------------:|:-----------------:|:-------:|
| Lista linear | 200.000 comparações | O(1) | ❌ Lento demais |
| Array ordenado | ~17 comparações | O(n) — desloca tudo | ❌ Inserção inviável |
| **Árvore Binária de Pesquisa** | **~17 comparações** | **~17 comparações** | **✅** |

> *Árvores de pesquisa suportam as operações de busca, inserção e remoção de forma eficiente — a diferença entre 17 e 200.000 comparações determina se um sistema responde em microssegundos ou paralisa.*  

---

## ≣ Tópicos de Aprendizagem

| # | Tópico | O que você vai aprender |
|---|--------|------------------------|
| 1 | [**Introdução às árvores: conceitos, medidas e propriedades**](docs/topicos/01-conceitos-medidas.md) | O que é uma árvore. Nó, raiz, folha, pai, filho. Altura, profundidade, grau. Por que árvores superam listas. |
| 2 | [**Árvores Binárias de Pesquisa: estrutura e representação em C#**](docs/topicos/02-estrutura-representacao.md) | Modelar nós com classes. Genéricos `No<T>`. Referências como hierarquia. A classe `ArvoreBinaria<T>`. |
| 3 | [**Inserção e pesquisa em árvores binárias de pesquisa**](docs/topicos/03-principio-organizacao.md) | Propriedade de ordenação da BST. Algoritmo de inserção (novo nó sempre como folha). Pesquisa recursiva e iterativa. Mínimo e Máximo. |
| 4 | [**Remoção de nós em árvores binárias de pesquisa**](docs/topicos/04-operacoes-fundamentais.md) | Os três casos de remoção: nó folha, nó com um filho e nó com dois filhos. Sucessor in-order. Rastreamentos visuais de cada caso. |
| 5 | [**Algoritmos de percurso: pre-order, in-order e post-order**](docs/topicos/05-algoritmos-percurso.md) | Pré-ordem, em-ordem, pós-ordem. 
| 6 | [**Complexidade de Árvores Binárias de Pesquisa e balanceamento AVL**](docs/topicos/06-complexidade-balanceamento.md) | O problema do desbalanceamento. Fator de balanceamento. As quatro rotações AVL. ABP vs. AVL. |

---

## Aplicação Prática

> **[Dicionário Digital com BST →](docs/aplicacao-pratica.md)**
>
> Implemente um dicionário digital usando uma Árvore Binária de Pesquisa: adicionar palavras, buscar em O(log n), remover e listar em ordem alfabética — sem custo extra de ordenação.
>
> *Tente implementar antes de consultar a resolução.*

---

## Aplicação Prática — Resolução

> **[Ver resolução comentada →](docs/aplicacao-pratica-resolucao.md)**
>
> Resolução completa com código C# comentado e respostas às questões de reflexão.

---

## Projetos de Código

Execute os projetos para ver os algoritmos em ação:

```bash
# Projeto 1 — BST completa com demonstração visual
cd projetos/Projeto1-BST && dotnet run

# Projeto 2 — AVL com rotações e comparação BST × AVL
cd projetos/Projeto2-AVL && dotnet run

# Projeto 3 — Dicionário Digital (aplicação prática)
cd projetos/Projeto3-Dicionario && dotnet run
```

**Pré-requisito:** [.NET 8 SDK](https://dotnet.microsoft.com/download)

---

## Material de Apoio

| Recurso | O que oferece |
|---------|--------------|
| [VisuAlgo — BST](https://visualgo.net/en/bst) | Animações interativas de inserção, remoção, busca e percursos passo a passo |
| [USFCA — AVL Tree](https://www.cs.usfca.edu/~galles/visualization/AVLtree.html) | Demonstra rotações AVL em tempo real conforme você insere valores |
| [Algorithms — Princeton](https://algs4.cs.princeton.edu/32bst/) | Capítulo completo sobre BST com código e análise |
| [Genéricos em C#](https://learn.microsoft.com/pt-br/dotnet/csharp/fundamentals/types/generics) | Documentação oficial sobre `where T : IComparable<T>` |

---

## Referências

- CORMEN, T. H.; LEISERSON, C. E.; RIVEST, R. L.; STEIN, C. **Algoritmos: teoria e prática**. 3. ed. Rio de Janeiro: Elsevier, 2012.
- ZIVIANI, N. **Projeto de algoritmos com implementações em Pascal e C**. 3. ed. São Paulo: Cengage, 2010.
- SEDGEWICK, R.; WAYNE, K. **Algorithms**. 4. ed. Upper Saddle River: Addison-Wesley, 2011.
- ADELSON-VELSKY, G. M.; LANDIS, E. M. An algorithm for the organization of information. *Soviet Mathematics Doklady*, v. 3, p. 1259–1263, 1962.
- WEISS, Mark Allen. Data Structures and Algorithm Analysis in C++. 4. ed. Boston: Pearson, 2014.
- GOODRICH, Michael T.; TAMASSIA, Roberto; GOLDWASSER, Michael H. Data Structures and Algorithms in Java. 6. ed. Hoboken: Wiley, 2014.

---

*PUC Minas · Unidade Digital de Aprendizagem · 2026*
