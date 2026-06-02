// ================================================================
//  ArvoreAVL.cs — Árvore AVL (Auto-Balanceada)
//  Projeto 3 — Dicionário Digital com BST
//  UDA: Introdução às Árvores em C# — PUC Minas
//
//  Mesma implementação do Projeto 2, usada internamente
//  pelo Dicionario.cs deste projeto.
// ================================================================

namespace Projeto3_Dicionario;

/// <summary>
/// Árvore Binária de Pesquisa com auto-balanceamento AVL.
/// Garante O(log n) para inserção, remoção e busca.
/// </summary>
public class ArvoreAVL<T> where T : IComparable<T>
{
    private No<T>? _raiz;

    public bool EstaVazia => _raiz is null;
    public int   Tamanho  => ContarNos(_raiz);
    public int   Altura   => CalcularAltura(_raiz);

    // ─── Auxiliares ────────────────────────────────────────────

    private int CalcularAltura(No<T>? no)
    {
        if (no is null) return -1;
        return 1 + Math.Max(CalcularAltura(no.Esquerdo), CalcularAltura(no.Direito));
    }

    private int FatorBalanceamento(No<T>? no)
        => no is null ? 0 : CalcularAltura(no.Esquerdo) - CalcularAltura(no.Direito);

    private int ContarNos(No<T>? no)
        => no is null ? 0 : 1 + ContarNos(no.Esquerdo) + ContarNos(no.Direito);

    // ─── Rotações ──────────────────────────────────────────────

    private No<T> RotacaoDireita(No<T> z)
    {
        No<T>  y  = z.Esquerdo!;
        No<T>? t2 = y.Direito;
        y.Direito  = z;
        z.Esquerdo = t2;
        return y;
    }

    private No<T> RotacaoEsquerda(No<T> z)
    {
        No<T>  y  = z.Direito!;
        No<T>? t2 = y.Esquerdo;
        y.Esquerdo = z;
        z.Direito  = t2;
        return y;
    }

    // ─── Balanceamento ─────────────────────────────────────────

    private No<T> Balancear(No<T> no)
    {
        int fb = FatorBalanceamento(no);

        if (fb > 1 && FatorBalanceamento(no.Esquerdo) >= 0)
            return RotacaoDireita(no);

        if (fb < -1 && FatorBalanceamento(no.Direito) <= 0)
            return RotacaoEsquerda(no);

        if (fb > 1 && FatorBalanceamento(no.Esquerdo) < 0)
        {
            no.Esquerdo = RotacaoEsquerda(no.Esquerdo!);
            return RotacaoDireita(no);
        }

        if (fb < -1 && FatorBalanceamento(no.Direito) > 0)
        {
            no.Direito = RotacaoDireita(no.Direito!);
            return RotacaoEsquerda(no);
        }

        return no;
    }

    // ─── Inserção ──────────────────────────────────────────────

    public void Inserir(T valor) => _raiz = InserirAVL(_raiz, valor);

    public void InserirVarios(params T[] valores)
    {
        foreach (T v in valores) Inserir(v);
    }

    private No<T> InserirAVL(No<T>? no, T valor)
    {
        if (no is null) return new No<T>(valor);

        int cmp = valor.CompareTo(no.Valor);
        if      (cmp < 0) no.Esquerdo = InserirAVL(no.Esquerdo, valor);
        else if (cmp > 0) no.Direito  = InserirAVL(no.Direito,  valor);
        else              return no;

        return Balancear(no);
    }

    // ─── Remoção ───────────────────────────────────────────────

    public void Remover(T valor) => _raiz = RemoverAVL(_raiz, valor);

    private No<T>? RemoverAVL(No<T>? no, T valor)
    {
        if (no is null) return null;

        int cmp = valor.CompareTo(no.Valor);

        if (cmp < 0)
            no.Esquerdo = RemoverAVL(no.Esquerdo, valor);
        else if (cmp > 0)
            no.Direito  = RemoverAVL(no.Direito,  valor);
        else
        {
            if (no.Esquerdo is null) return no.Direito;
            if (no.Direito  is null) return no.Esquerdo;

            No<T> sucessor = EncontrarMinimo(no.Direito);
            no.Valor   = sucessor.Valor;
            no.Direito = RemoverAVL(no.Direito, sucessor.Valor);
        }

        return Balancear(no);
    }

    private No<T> EncontrarMinimo(No<T> no)
    {
        while (no.Esquerdo is not null)
            no = no.Esquerdo;
        return no;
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

    // ─── Percursos ─────────────────────────────────────────────

    /// <summary>Retorna os valores em ORDEM CRESCENTE (propriedade da BST).</summary>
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
        int fb = FatorBalanceamento(no);
        Console.WriteLine($"{no.Valor} (FB={( fb >= 0 ? "+" : "")}{fb})");
        string p = prefixo + (ehUltimo ? "    " : "│   ");
        if (no.Direito is not null || no.Esquerdo is not null)
        {
            ExibirVisualInterno(no.Direito,  p, no.Esquerdo is null);
            ExibirVisualInterno(no.Esquerdo, p, true);
        }
    }
}
