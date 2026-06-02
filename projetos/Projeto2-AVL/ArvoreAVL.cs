// ================================================================
//  ArvoreAVL.cs — Árvore AVL (Auto-Balanceada)
//  Projeto 2 — Árvore AVL
//  UDA: Introdução às Árvores em C# — PUC Minas
//
//  A AVL (Adelson-Velsky e Landis, 1962) é uma BST com uma
//  regra extra: após cada inserção ou remoção, a árvore verifica
//  o "fator de balanceamento" de cada nó e aplica rotações para
//  manter a altura em O(log n) — sempre.
//
//  FATOR DE BALANCEAMENTO (FB):
//    FB(nó) = altura(subárvore esquerda) - altura(subárvore direita)
//
//  Invariante AVL: |FB| <= 1 para todos os nós.
//  Se algum nó violar isso após uma operação, uma rotação é aplicada.
// ================================================================

namespace Projeto2_AVL;

/// <summary>
/// Árvore Binária de Pesquisa com auto-balanceamento AVL.
/// Garante O(log n) para inserção, remoção e busca,
/// independentemente da ordem de inserção dos elementos.
/// </summary>
public class ArvoreAVL<T> where T : IComparable<T>
{
    private No<T>? _raiz;

    public bool EstaVazia => _raiz is null;
    public int   Tamanho  => ContarNos(_raiz);
    public int   Altura   => CalcularAltura(_raiz);

    // ─────────────────────────────────────────────────────────────
    //  AUXILIARES: ALTURA E FATOR DE BALANCEAMENTO
    // ─────────────────────────────────────────────────────────────

    private int CalcularAltura(No<T>? no)
    {
        if (no is null) return -1;
        return 1 + Math.Max(CalcularAltura(no.Esquerdo), CalcularAltura(no.Direito));
    }

    /// <summary>
    /// FB = altura(esquerda) - altura(direita).
    /// FB > 0: subárvore esquerda mais alta ("pesada à esquerda").
    /// FB &lt; 0: subárvore direita mais alta ("pesada à direita").
    /// |FB| &lt;= 1: nó balanceado (invariante AVL satisfeita).
    /// </summary>
    private int FatorBalanceamento(No<T>? no)
        => no is null ? 0 : CalcularAltura(no.Esquerdo) - CalcularAltura(no.Direito);

    private int ContarNos(No<T>? no)
        => no is null ? 0 : 1 + ContarNos(no.Esquerdo) + ContarNos(no.Direito);

    // ─────────────────────────────────────────────────────────────
    //  AS QUATRO ROTAÇÕES
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Rotação Simples à DIREITA — corrige o caso Left-Left (LL).
    /// Ocorre quando FB(z) = +2 e FB(filho esquerdo) >= 0.
    ///
    /// Antes:       Depois:
    ///     z            y
    ///    /            / \
    ///   y     →      x   z
    ///  /
    /// x
    ///
    /// O filho esquerdo (y) sobe; z desce para a direita de y.
    /// A subárvore do meio (T2) migra para a esquerda de z.
    /// </summary>
    private No<T> RotacaoDireita(No<T> z)
    {
        No<T>  y  = z.Esquerdo!; // y é o filho esquerdo de z
        No<T>? t2 = y.Direito;   // subárvore do meio de y (pode ser null)

        y.Direito  = z;   // z desce para ser filho direito de y
        z.Esquerdo = t2;  // subárvore do meio passa para a esquerda de z

        return y;         // y é a nova raiz desta subárvore
    }

    /// <summary>
    /// Rotação Simples à ESQUERDA — corrige o caso Right-Right (RR).
    /// Ocorre quando FB(z) = -2 e FB(filho direito) &lt;= 0.
    ///
    /// Antes:    Depois:
    /// z              y
    ///  \            / \
    ///   y    →     z   x
    ///    \
    ///     x
    ///
    /// O filho direito (y) sobe; z desce para a esquerda de y.
    /// </summary>
    private No<T> RotacaoEsquerda(No<T> z)
    {
        No<T>  y  = z.Direito!;  // y é o filho direito de z
        No<T>? t2 = y.Esquerdo;  // subárvore do meio de y

        y.Esquerdo = z;   // z desce para ser filho esquerdo de y
        z.Direito  = t2;  // subárvore do meio passa para a direita de z

        return y;         // y é a nova raiz desta subárvore
    }

    // ─────────────────────────────────────────────────────────────
    //  BALANCEAMENTO — detecta o caso e aplica a rotação correta
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifica o fator de balanceamento de um nó e aplica a rotação necessária.
    /// Chamado após cada inserção e remoção, subindo pela cadeia de recursão.
    /// </summary>
    private No<T> Balancear(No<T> no)
    {
        int fb = FatorBalanceamento(no);

        // ─── Caso Left-Left (LL): desequilíbrio à esquerda ───
        // FB = +2 e filho esquerdo pesado à esquerda (FB >= 0)
        // Solução: uma rotação simples à direita
        if (fb > 1 && FatorBalanceamento(no.Esquerdo) >= 0)
            return RotacaoDireita(no);

        // ─── Caso Right-Right (RR): desequilíbrio à direita ───
        // FB = -2 e filho direito pesado à direita (FB <= 0)
        // Solução: uma rotação simples à esquerda
        if (fb < -1 && FatorBalanceamento(no.Direito) <= 0)
            return RotacaoEsquerda(no);

        // ─── Caso Left-Right (LR): filho esq. pesado à direita ───
        // FB = +2, mas o filho esquerdo tem FB < 0
        // Solução: duas rotações — primeiro esquerda no filho, depois direita no nó
        if (fb > 1 && FatorBalanceamento(no.Esquerdo) < 0)
        {
            no.Esquerdo = RotacaoEsquerda(no.Esquerdo!); // 1ª: rotação esquerda no filho
            return RotacaoDireita(no);                    // 2ª: rotação direita no nó
        }

        // ─── Caso Right-Left (RL): filho dir. pesado à esquerda ───
        // FB = -2, mas o filho direito tem FB > 0
        // Solução: duas rotações — primeiro direita no filho, depois esquerda no nó
        if (fb < -1 && FatorBalanceamento(no.Direito) > 0)
        {
            no.Direito = RotacaoDireita(no.Direito!); // 1ª: rotação direita no filho
            return RotacaoEsquerda(no);               // 2ª: rotação esquerda no nó
        }

        // Nó já satisfaz a invariante AVL — nenhuma rotação necessária
        return no;
    }

    // ─────────────────────────────────────────────────────────────
    //  INSERÇÃO COM BALANCEAMENTO
    // ─────────────────────────────────────────────────────────────

    public void Inserir(T valor) => _raiz = InserirAVL(_raiz, valor);

    public void InserirVarios(params T[] valores)
    {
        foreach (T v in valores) Inserir(v);
    }

    private No<T> InserirAVL(No<T>? no, T valor)
    {
        // Passo 1: inserção normal de BST
        if (no is null) return new No<T>(valor);

        int cmp = valor.CompareTo(no.Valor);
        if      (cmp < 0) no.Esquerdo = InserirAVL(no.Esquerdo, valor);
        else if (cmp > 0) no.Direito  = InserirAVL(no.Direito,  valor);
        else              return no; // duplicata — ignora

        // Passo 2: ao subir pela recursão, verifica e corrige o balanceamento
        return Balancear(no);
    }

    // ─────────────────────────────────────────────────────────────
    //  REMOÇÃO COM BALANCEAMENTO
    // ─────────────────────────────────────────────────────────────

    public void Remover(T valor) => _raiz = RemoverAVL(_raiz, valor);

    private No<T>? RemoverAVL(No<T>? no, T valor)
    {
        // Passo 1: remoção normal de BST (mesmos três casos)
        if (no is null) return null;

        int cmp = valor.CompareTo(no.Valor);

        if (cmp < 0)
            no.Esquerdo = RemoverAVL(no.Esquerdo, valor);
        else if (cmp > 0)
            no.Direito  = RemoverAVL(no.Direito,  valor);
        else
        {
            if (no.Esquerdo is null) return no.Direito;  // Caso 1/2a
            if (no.Direito  is null) return no.Esquerdo; // Caso 2b

            // Caso 3: dois filhos — usa o sucessor in-order
            No<T> sucessor = EncontrarMinimo(no.Direito);
            no.Valor  = sucessor.Valor;
            no.Direito = RemoverAVL(no.Direito, sucessor.Valor);
        }

        // Passo 2: rebalanceia ao subir pela recursão
        return Balancear(no);
    }

    private No<T> EncontrarMinimo(No<T> no)
    {
        while (no.Esquerdo is not null)
            no = no.Esquerdo;
        return no;
    }

    // ─────────────────────────────────────────────────────────────
    //  PESQUISA (idêntica à BST — o balanceamento não muda a lógica)
    // ─────────────────────────────────────────────────────────────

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

    // ─────────────────────────────────────────────────────────────
    //  PERCURSOS
    // ─────────────────────────────────────────────────────────────

    /// <summary>Em-ordem: retorna valores em ORDEM CRESCENTE (propriedade da BST).</summary>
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

    // ─────────────────────────────────────────────────────────────
    //  EXIBIÇÃO VISUAL (com Fator de Balanceamento)
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Exibe a árvore com o Fator de Balanceamento (FB) de cada nó.
    /// Em uma AVL válida, todo FB deve ser -1, 0 ou +1.
    /// </summary>
    public void ExibirVisual()
    {
        if (_raiz is null) { Console.WriteLine("  (árvore vazia)"); return; }
        ExibirVisualInterno(_raiz, "", true);
    }

    private void ExibirVisualInterno(No<T>? no, string prefixo, bool ehUltimo)
    {
        if (no is null) return;

        Console.Write(prefixo + (ehUltimo ? "└── " : "├── "));

        int    fb    = FatorBalanceamento(no);
        string fbStr = fb >= 0 ? $"+{fb}" : $"{fb}";
        Console.WriteLine($"{no.Valor} (FB={fbStr})");

        string p = prefixo + (ehUltimo ? "    " : "│   ");
        if (no.Direito is not null || no.Esquerdo is not null)
        {
            ExibirVisualInterno(no.Direito,  p, no.Esquerdo is null);
            ExibirVisualInterno(no.Esquerdo, p, true);
        }
    }
}
