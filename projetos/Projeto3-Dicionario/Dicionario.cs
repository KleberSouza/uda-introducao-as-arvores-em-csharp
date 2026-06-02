// ================================================================
//  Dicionario.cs — Dicionário Digital com BST
//  Projeto 3 — Dicionário Digital com BST
//  UDA: Introdução às Árvores em C# — PUC Minas
//
//  Esta classe é um wrapper da ArvoreAVL<string> que expõe
//  uma interface com nomes de domínio (palavras de um dicionário).
//
//  Por que AVL e não BST simples?
//  Palavras podem chegar em qualquer ordem — inclusive em ordem
//  alfabética (A→Z). Uma BST simples degeneraria nesses casos.
//  A AVL garante O(log n) independente da ordem de chegada.
// ================================================================

namespace Projeto3_Dicionario;

public class Dicionario
{
    // AVL usada internamente para garantir O(log n) sempre
    private readonly ArvoreAVL<string> _arvore = new();
    private int _total = 0;

    /// <summary>Total de palavras no dicionário.</summary>
    public int Total => _total;

    /// <summary>
    /// Adiciona uma palavra ao dicionário.
    /// Normaliza para minúsculas para comparação consistente.
    /// Complexidade: O(log n)
    /// </summary>
    public void Adicionar(string palavra)
    {
        string p = palavra.Trim().ToLower();
        if (string.IsNullOrEmpty(p)) return;

        if (!_arvore.Contem(p))
        {
            _arvore.Inserir(p);
            _total++;
        }
    }

    /// <summary>
    /// Verifica se uma palavra existe no dicionário.
    /// Complexidade: O(log n)
    /// </summary>
    public bool Buscar(string palavra)
        => _arvore.Contem(palavra.Trim().ToLower());

    /// <summary>
    /// Remove uma palavra do dicionário.
    /// Retorna true se a palavra existia e foi removida.
    /// Complexidade: O(log n)
    /// </summary>
    public bool Remover(string palavra)
    {
        string p = palavra.Trim().ToLower();
        if (!_arvore.Contem(p)) return false;
        _arvore.Remover(p);
        _total--;
        return true;
    }

    /// <summary>
    /// Lista todas as palavras em ORDEM ALFABÉTICA.
    /// Usa o percurso em-ordem da BST/AVL — sem custo extra de ordenação!
    /// Complexidade: O(n)
    /// </summary>
    public IEnumerable<string> Listar()
        => _arvore.EmOrdem();

    /// <summary>
    /// Exibe a estrutura interna da AVL para fins didáticos.
    /// Mostra como as palavras estão organizadas na árvore.
    /// </summary>
    public void ExibirEstrutura()
        => _arvore.ExibirVisual();
}
