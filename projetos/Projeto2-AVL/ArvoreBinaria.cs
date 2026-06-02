// ================================================================
//  ArvoreBinaria.cs — BST simples (sem balanceamento)
//  Projeto 2 — Árvore AVL (Auto-Balanceada)
//  UDA: Introdução às Árvores em C# — PUC Minas
//
//  Esta é a mesma BST do Projeto 1, incluída aqui para
//  comparação direta com a ArvoreAVL no Program.cs.
//
//  O problema que a AVL resolve:
//  Quando os dados são inseridos em ordem crescente/decrescente,
//  a BST degenera em uma lista ligada (altura = n-1),
//  e as operações voltam a ser O(n).
// ================================================================

namespace Projeto2_AVL;

/// <summary>
/// BST simples, sem balanceamento automático.
/// Use esta classe para demonstrar o problema do desbalanceamento.
/// Compare com ArvoreAVL, que garante O(log n) sempre.
/// </summary>
public class ArvoreBinaria<T> where T : IComparable<T>
{
    private No<T>? _raiz;

    public bool EstaVazia => _raiz is null;
    public int   Altura   => CalcularAltura(_raiz);
    public int   Tamanho  => ContarNos(_raiz);

    // ─── Inserção ──────────────────────────────────────────────

    public void Inserir(T valor)
    {
        _raiz = InserirRecursivo(_raiz, valor);
    }

    private No<T> InserirRecursivo(No<T>? no, T valor)
    {
        if (no is null) return new No<T>(valor);

        int cmp = valor.CompareTo(no.Valor);
        if      (cmp < 0) no.Esquerdo = InserirRecursivo(no.Esquerdo, valor);
        else if (cmp > 0) no.Direito  = InserirRecursivo(no.Direito,  valor);

        return no;
    }

    public void InserirVarios(params T[] valores)
    {
        foreach (T v in valores) Inserir(v);
    }

    // ─── Pesquisa ──────────────────────────────────────────────

    public bool Contem(T valor)
    {
        No<T>? atual = _raiz;
        while (atual is not null)
        {
            int cmp = valor.CompareTo(atual.Valor);
            if (cmp == 0) return true;
            atual = cmp < 0 ? atual.Esquerdo : atual.Direito;
        }
        return false;
    }

    // ─── Percurso em-ordem ─────────────────────────────────────

    public List<T> EmOrdem()
    {
        var resultado = new List<T>();
        EmOrdemInterno(_raiz, resultado);
        return resultado;
    }

    private void EmOrdemInterno(No<T>? no, List<T> resultado)
    {
        if (no is null) return;
        EmOrdemInterno(no.Esquerdo, resultado);
        resultado.Add(no.Valor);
        EmOrdemInterno(no.Direito,  resultado);
    }

    // ─── Exibição visual ───────────────────────────────────────

    public void ExibirVisual()
    {
        if (_raiz is null) { Console.WriteLine("  (árvore vazia)"); return; }
        ExibirVisualInterno(_raiz, "", true);
    }

    private void ExibirVisualInterno(No<T>? no, string prefixo, bool ehUltimo)
    {
        if (no is null) return;
        Console.Write(prefixo + (ehUltimo ? "└── " : "├── "));
        Console.WriteLine(no.Valor);
        string p = prefixo + (ehUltimo ? "    " : "│   ");
        if (no.Direito is not null || no.Esquerdo is not null)
        {
            ExibirVisualInterno(no.Direito,  p, no.Esquerdo is null);
            ExibirVisualInterno(no.Esquerdo, p, true);
        }
    }

    // ─── Helpers ───────────────────────────────────────────────

    private int CalcularAltura(No<T>? no)
    {
        if (no is null) return -1;
        return 1 + Math.Max(CalcularAltura(no.Esquerdo), CalcularAltura(no.Direito));
    }

    private int ContarNos(No<T>? no)
        => no is null ? 0 : 1 + ContarNos(no.Esquerdo) + ContarNos(no.Direito);
}
