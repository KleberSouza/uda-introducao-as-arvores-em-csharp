// ================================================================
//  No.cs — Nó de uma árvore binária
//  Projeto 3 — Dicionário Digital com BST
//  UDA: Introdução às Árvores em C# — PUC Minas
// ================================================================

namespace Projeto3_Dicionario;

/// <summary>
/// Representa um nó de uma árvore binária genérica.
/// Usado internamente pela ArvoreAVL&lt;T&gt;.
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
