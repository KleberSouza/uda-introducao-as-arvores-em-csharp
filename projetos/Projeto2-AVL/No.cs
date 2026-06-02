// ================================================================
//  No.cs — Nó de uma árvore binária
//  Projeto 2 — Árvore AVL (Auto-Balanceada)
//  UDA: Introdução às Árvores em C# — PUC Minas
// ================================================================

namespace Projeto2_AVL;

/// <summary>
/// Representa um nó de uma árvore binária genérica.
///
/// Este mesmo nó é usado tanto pela BST simples (ArvoreBinaria)
/// quanto pela AVL (ArvoreAVL). A diferença entre as duas está
/// na lógica de inserção e remoção — o nó em si é idêntico.
/// </summary>
public class No<T> where T : IComparable<T>
{
    public T Valor { get; set; }
    public No<T>? Esquerdo { get; set; }
    public No<T>? Direito  { get; set; }

    public No(T valor)
    {
        Valor    = valor;
        Esquerdo = null;
        Direito  = null;
    }

    public bool EhFolha => Esquerdo is null && Direito is null;

    public override string ToString() => $"[{Valor}]";
}
