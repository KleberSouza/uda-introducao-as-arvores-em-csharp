// ================================================================
//  ArvoreBinaria.cs — Árvore Binária de Pesquisa (BST)
//  Projeto 1 — Árvore Binária de Pesquisa (BST)
//  UDA: Introdução às Árvores em C# — PUC Minas
//
//  PROPRIEDADE FUNDAMENTAL DA BST:
//  Para qualquer nó N:
//    - Todos os valores na subárvore ESQUERDA de N  <  N.Valor
//    - Todos os valores na subárvore DIREITA  de N  >  N.Valor
//
//  Essa propriedade se aplica recursivamente a todos os nós.
//  Ela é o que torna a busca O(log n) possível.
// ================================================================

namespace Projeto1_BST;

/// <summary>
/// Implementação de uma Árvore Binária de Pesquisa (BST — Binary Search Tree).
///
/// Operações suportadas:
///   - Inserir(valor)         — O(h)
///   - Pesquisar(valor)       — O(h)
///   - Remover(valor)         — O(h)
///   - Percursos              — O(n)
///
/// Onde h = altura da árvore. Em uma árvore balanceada h = O(log n).
/// No pior caso (árvore degenerada) h = O(n).
/// </summary>
public class ArvoreBinaria<T> where T : IComparable<T>
{
    // A raiz é o único ponto de entrada para toda a árvore.
    // Se _raiz é null, a árvore está vazia.
    private No<T>? _raiz;

    // ─────────────────────────────────────────────────────────────
    //  PROPRIEDADES
    // ─────────────────────────────────────────────────────────────

    /// <summary>Verdadeiro se a árvore não contém nenhum nó.</summary>
    public bool EstaVazia => _raiz is null;

    /// <summary>
    /// Altura da árvore = comprimento do caminho mais longo da raiz até uma folha.
    /// Convenções: árvore vazia → -1 | folha isolada → 0.
    /// </summary>
    public int Altura => CalcularAltura(_raiz);

    /// <summary>Número total de nós na árvore.</summary>
    public int Tamanho => ContarNos(_raiz);

    // ─────────────────────────────────────────────────────────────
    //  INSERÇÃO
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Insere um valor na BST mantendo a propriedade de ordenação.
    ///
    /// Algoritmo:
    ///   1. Navega pela árvore como na pesquisa.
    ///   2. Quando chega em null: esse é o lugar do novo nó.
    ///   3. O novo nó é SEMPRE inserido como folha.
    ///
    /// Valores duplicados são ignorados (BST não armazena duplicatas).
    /// Complexidade: O(h) onde h é a altura da árvore.
    /// </summary>
    public void Inserir(T valor)
    {
        _raiz = InserirRecursivo(_raiz, valor);
    }

    private No<T> InserirRecursivo(No<T>? no, T valor)
    {
        // Caso base: chegou a uma posição vazia — insere o novo nó aqui
        if (no is null)
            return new No<T>(valor);

        int cmp = valor.CompareTo(no.Valor);

        if (cmp < 0)
            // Valor menor → pertence à subárvore ESQUERDA
            no.Esquerdo = InserirRecursivo(no.Esquerdo, valor);
        else if (cmp > 0)
            // Valor maior → pertence à subárvore DIREITA
            no.Direito = InserirRecursivo(no.Direito, valor);
        // cmp == 0: duplicata → ignora silenciosamente

        // Retorna o próprio nó (sem modificação) para reconstruir o caminho de volta
        return no;
    }

    /// <summary>Insere múltiplos valores de uma vez — conveniência para demos.</summary>
    public void InserirVarios(params T[] valores)
    {
        foreach (T v in valores)
            Inserir(v);
    }

    // ─────────────────────────────────────────────────────────────
    //  PESQUISA
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Pesquisa recursiva: retorna o nó com o valor buscado, ou null se não existe.
    ///
    /// A cada passo, a propriedade da BST nos diz exatamente para onde ir:
    ///   - valor &lt; nó.Valor → vai para a esquerda
    ///   - valor &gt; nó.Valor → vai para a direita
    ///   - valor == nó.Valor → encontrado!
    ///
    /// Complexidade: O(h).
    /// </summary>
    public No<T>? PesquisarRecursivo(T valor)
        => PesquisarRecursivo(_raiz, valor);

    private No<T>? PesquisarRecursivo(No<T>? no, T valor)
    {
        if (no is null) return null;           // Caso base: não encontrado

        int cmp = valor.CompareTo(no.Valor);

        if (cmp == 0) return no;                                // Encontrado!
        if (cmp  < 0) return PesquisarRecursivo(no.Esquerdo, valor);
        return PesquisarRecursivo(no.Direito, valor);
    }

    /// <summary>
    /// Pesquisa iterativa: equivalente à recursiva, porém sem usar a pilha de recursão.
    /// Preferida em produção por ser mais eficiente em memória.
    /// </summary>
    public No<T>? PesquisarIterativo(T valor)
    {
        No<T>? atual = _raiz;

        while (atual is not null)
        {
            int cmp = valor.CompareTo(atual.Valor);

            if (cmp == 0) return atual;                         // Encontrado!
            atual = cmp < 0 ? atual.Esquerdo : atual.Direito;  // Desce pelo caminho correto
        }

        return null; // Esgotou os caminhos: não encontrado
    }

    /// <summary>Verifica se um valor existe na BST. Retorna true/false.</summary>
    public bool Contem(T valor) => PesquisarIterativo(valor) is not null;

    // ─────────────────────────────────────────────────────────────
    //  MÍNIMO E MÁXIMO
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Retorna o nó com o menor valor.
    /// Na BST, é sempre o nó mais à ESQUERDA (sem filho esquerdo).
    /// </summary>
    public No<T>? Minimo()
    {
        if (_raiz is null) return null;
        return EncontrarMinimo(_raiz);
    }

    // Método interno reutilizado também pela remoção (Caso 3)
    private No<T> EncontrarMinimo(No<T> no)
    {
        while (no.Esquerdo is not null)
            no = no.Esquerdo;
        return no;
    }

    /// <summary>
    /// Retorna o nó com o maior valor.
    /// Na BST, é sempre o nó mais à DIREITA (sem filho direito).
    /// </summary>
    public No<T>? Maximo()
    {
        if (_raiz is null) return null;
        No<T> no = _raiz;
        while (no.Direito is not null)
            no = no.Direito;
        return no;
    }

    // ─────────────────────────────────────────────────────────────
    //  REMOÇÃO
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Remove um valor da BST mantendo a propriedade de ordenação.
    ///
    /// Há três casos distintos:
    ///
    ///   CASO 1: Nó SEM filhos (folha)
    ///     → Simplesmente remove o nó (retorna null para o pai).
    ///
    ///   CASO 2: Nó com UM filho
    ///     → O filho único "sobe" e ocupa o lugar do nó removido.
    ///
    ///   CASO 3: Nó com DOIS filhos
    ///     → Encontra o SUCESSOR in-order (menor valor da subárvore direita),
    ///       copia esse valor para o nó atual, e remove o sucessor original.
    ///       O sucessor sempre tem no máximo um filho (o direito), então
    ///       sua remoção recai no Caso 1 ou 2.
    ///
    /// Complexidade: O(h).
    /// </summary>
    public void Remover(T valor)
    {
        _raiz = RemoverRecursivo(_raiz, valor);
    }

    private No<T>? RemoverRecursivo(No<T>? no, T valor)
    {
        if (no is null) return null; // Valor não encontrado — sem alteração

        int cmp = valor.CompareTo(no.Valor);

        if (cmp < 0)
            // Valor está na subárvore esquerda
            no.Esquerdo = RemoverRecursivo(no.Esquerdo, valor);
        else if (cmp > 0)
            // Valor está na subárvore direita
            no.Direito = RemoverRecursivo(no.Direito, valor);
        else
        {
            // Encontrou o nó a ser removido — aplica o caso correto:

            // CASO 1 + CASO 2a: sem filho esquerdo
            // (se Direito também for null → Caso 1, retorna null)
            if (no.Esquerdo is null)
                return no.Direito;

            // CASO 2b: sem filho direito
            if (no.Direito is null)
                return no.Esquerdo;

            // CASO 3: tem dois filhos
            // Encontra o sucessor in-order = menor nó da subárvore direita
            No<T> sucessor = EncontrarMinimo(no.Direito);

            // Substitui o valor do nó atual pelo valor do sucessor
            no.Valor = sucessor.Valor;

            // Remove o sucessor original da subárvore direita
            // (o sucessor tem no máximo um filho direito → Caso 1 ou 2)
            no.Direito = RemoverRecursivo(no.Direito, sucessor.Valor);
        }

        return no; // Retorna o nó atualizado para reconstruir o caminho
    }

    // ─────────────────────────────────────────────────────────────
    //  PERCURSOS (TRAVERSALS)
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Pré-ordem: Raiz → Esquerda → Direita.
    ///
    /// A raiz é visitada ANTES dos filhos.
    /// Usos: copiar/serializar a árvore, expressões prefixas.
    /// Para a árvore [50,30,70,20,40,80]: → 50, 30, 20, 40, 70, 80
    /// </summary>
    public List<T> PreOrdem()
    {
        var resultado = new List<T>();
        PreOrdemInterno(_raiz, resultado);
        return resultado;
    }

    private void PreOrdemInterno(No<T>? no, List<T> resultado)
    {
        if (no is null) return;
        resultado.Add(no.Valor);                    // 1. Visita raiz
        PreOrdemInterno(no.Esquerdo, resultado);    // 2. Percorre esquerda
        PreOrdemInterno(no.Direito,  resultado);    // 3. Percorre direita
    }

    /// <summary>
    /// Em-ordem: Esquerda → Raiz → Direita.
    /// Em uma BST, sempre retorna os valores em ORDEM CRESCENTE.
    /// </summary>
    public List<T> EmOrdem()
    {
        var resultado = new List<T>();
        EmOrdemInterno(_raiz, resultado);
        return resultado;
    }

    private void EmOrdemInterno(No<T>? no, List<T> resultado)
    {
        if (no is null) return;
        EmOrdemInterno(no.Esquerdo, resultado);     // 1. Percorre esquerda
        resultado.Add(no.Valor);                    // 2. Visita raiz
        EmOrdemInterno(no.Direito,  resultado);     // 3. Percorre direita
    }

    /// <summary>
    /// Pós-ordem: Esquerda → Direita → Raiz.
    /// A raiz é sempre o último elemento visitado.
    /// </summary>
    public List<T> PosOrdem()
    {
        var resultado = new List<T>();
        PosOrdemInterno(_raiz, resultado);
        return resultado;
    }

    private void PosOrdemInterno(No<T>? no, List<T> resultado)
    {
        if (no is null) return;
        PosOrdemInterno(no.Esquerdo, resultado);    // 1. Percorre esquerda
        PosOrdemInterno(no.Direito,  resultado);    // 2. Percorre direita
        resultado.Add(no.Valor);                    // 3. Visita raiz
    }

    /// <summary>
    /// Em largura (BFS): visita nível por nível usando uma fila (Queue).
    /// Não é recursivo.
    /// </summary>
    public List<T> EmLargura()
    {
        var resultado = new List<T>();
        if (_raiz is null) return resultado;

        Queue<No<T>> fila = new();
        fila.Enqueue(_raiz);

        while (fila.Count > 0)
        {
            No<T> atual = fila.Dequeue();           // retira o próximo da fila
            resultado.Add(atual.Valor);              // visita o nó

            if (atual.Esquerdo is not null) fila.Enqueue(atual.Esquerdo);
            if (atual.Direito  is not null) fila.Enqueue(atual.Direito);
        }

        return resultado;
    }

    // ─────────────────────────────────────────────────────────────
    //  EXIBIÇÃO VISUAL
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Exibe a árvore como um diagrama de árvore no console.
    /// O filho direito aparece acima do filho esquerdo.
    /// </summary>
    public void ExibirVisual()
    {
        if (_raiz is null) { Console.WriteLine("  (árvore vazia)"); return; }
        ExibirVisualInterno(_raiz, "", true);
    }

    private void ExibirVisualInterno(No<T>? no, string prefixo, bool ehUltimo)
    {
        if (no is null) return;

        Console.Write(prefixo);
        Console.Write(ehUltimo ? "└── " : "├── ");
        Console.WriteLine(no.Valor);

        string novoPrefixo = prefixo + (ehUltimo ? "    " : "│   ");

        if (no.Direito is not null || no.Esquerdo is not null)
        {
            ExibirVisualInterno(no.Direito,  novoPrefixo, no.Esquerdo is null);
            ExibirVisualInterno(no.Esquerdo, novoPrefixo, true);
        }
    }

    /// <summary>Imprime todos os nós agrupados por nível.</summary>
    public void ImprimirPorNivel()
    {
        if (_raiz is null) { Console.WriteLine("  (árvore vazia)"); return; }

        Queue<(No<T> no, int nivel)> fila = new();
        fila.Enqueue((_raiz, 0));
        int nivelAtual = -1;

        while (fila.Count > 0)
        {
            var (no, nivel) = fila.Dequeue();

            if (nivel != nivelAtual)
            {
                if (nivelAtual >= 0) Console.WriteLine();
                Console.Write($"  Nível {nivel}: ");
                nivelAtual = nivel;
            }

            Console.Write($"{no.Valor}  ");

            if (no.Esquerdo is not null) fila.Enqueue((no.Esquerdo, nivel + 1));
            if (no.Direito  is not null) fila.Enqueue((no.Direito,  nivel + 1));
        }
        Console.WriteLine("\n");
    }

    // ─────────────────────────────────────────────────────────────
    //  HELPERS PRIVADOS
    // ─────────────────────────────────────────────────────────────

    private int CalcularAltura(No<T>? no)
    {
        if (no is null) return -1;
        return 1 + Math.Max(CalcularAltura(no.Esquerdo), CalcularAltura(no.Direito));
    }

    private int ContarNos(No<T>? no)
        => no is null ? 0 : 1 + ContarNos(no.Esquerdo) + ContarNos(no.Direito);
}
