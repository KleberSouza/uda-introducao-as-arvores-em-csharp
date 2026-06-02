// ================================================================
//  No.cs — Nó de uma árvore binária
//  Projeto 1 — Árvore Binária de Pesquisa (BST)
//  UDA: Introdução às Árvores em C# — PUC Minas
// ================================================================

namespace Projeto1_BST;

/// <summary>
/// Representa um nó de uma árvore binária genérica.
///
/// Modelo mental: cada nó é uma "caixa" que armazena:
///   - Um valor (Valor)
///   - Uma seta para o filho esquerdo (Esquerdo)
///   - Uma seta para o filho direito (Direito)
///
/// Quando não há filho, a seta aponta para null.
///
/// O tipo genérico T permite criar árvores de qualquer tipo
/// comparável: int, string, double, etc.
/// A restrição "where T : IComparable(T)" garante que podemos
/// comparar os valores entre si usando CompareTo().
/// </summary>
/// <typeparam name="T">Tipo do valor armazenado. Deve implementar IComparable&lt;T&gt;.</typeparam>
public class No<T> where T : IComparable<T>
{
    /// <summary>O valor armazenado neste nó (a "chave" para comparações).</summary>
    public T Valor { get; set; }

    /// <summary>Referência para o filho esquerdo. null = sem filho esquerdo.</summary>
    public No<T>? Esquerdo { get; set; }

    /// <summary>Referência para o filho direito. null = sem filho direito.</summary>
    public No<T>? Direito { get; set; }

    /// <summary>Cria um nó folha (sem filhos) com o valor informado.</summary>
    public No(T valor)
    {
        Valor    = valor;
        Esquerdo = null;
        Direito  = null;
    }

    /// <summary>Verdadeiro se o nó não tem filhos (é uma folha da árvore).</summary>
    public bool EhFolha => Esquerdo is null && Direito is null;

    /// <summary>Número de filhos diretos deste nó (0, 1 ou 2).</summary>
    public int NumeroDeFilhos =>
        (Esquerdo is not null ? 1 : 0) + (Direito is not null ? 1 : 0);

    public override string ToString() => $"[{Valor}]";
}
