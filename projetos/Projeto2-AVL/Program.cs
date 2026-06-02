// ================================================================
//  Program.cs — Demonstração Didática da AVL
//  Projeto 2 — Árvore AVL (Auto-Balanceada)
//  UDA: Introdução às Árvores em C# — PUC Minas
//
//  Execute com: dotnet run
//
//  O que você vai ver:
//    1. O problema: BST degenerando com dados em ordem crescente
//    2. A solução: AVL mantendo O(log n) com os mesmos dados
//    3. As quatro rotações AVL com exemplos mínimos
//    4. Comparação direta BST × AVL com dados aleatórios
//    5. Remoção com rebalanceamento automático
// ================================================================

using Projeto2_AVL;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Titulo("PROJETO 2  —  ARVORE AVL  (AUTO-BALANCEADA)");
Console.WriteLine("Vamos ver como a AVL resolve o problema do desbalanceamento");
Console.WriteLine("progressivo que afeta a BST simples.\n");

// ════════════════════════════════════════════════════════════════
//  SECAO 1 — O PROBLEMA: BST COM ENTRADA ORDENADA
// ════════════════════════════════════════════════════════════════
Secao("1. O PROBLEMA — BST com entrada em ordem crescente");

int[] dadosOrdenados = { 10, 20, 30, 40, 50, 60, 70 };

Console.Write("  Inserindo em ordem crescente: ");
Console.WriteLine(string.Join(", ", dadosOrdenados));
Console.WriteLine();

var bst = new ArvoreBinaria<int>();
foreach (int d in dadosOrdenados) bst.Inserir(d);

bst.ExibirVisual();
Console.WriteLine();
Console.WriteLine($"  Tamanho: {bst.Tamanho} nos  |  Altura: {bst.Altura}");
Console.WriteLine();
Console.WriteLine("  Analise:");
Console.WriteLine($"    - Altura ideal (log2(7)): ~2");
Console.WriteLine($"    - Altura real:             {bst.Altura}  <-- degeneracao!");
Console.WriteLine("    - Busca: O(n) em vez de O(log n)");
Console.WriteLine("    - Com 1 milhao de elementos: 1.000.000 comparacoes vs. 20");

// ════════════════════════════════════════════════════════════════
//  SECAO 2 — A SOLUCAO: AVL COM OS MESMOS DADOS
// ════════════════════════════════════════════════════════════════
Secao("2. A SOLUCAO — AVL com os mesmos dados");

Console.Write("  Inserindo os MESMOS valores na AVL: ");
Console.WriteLine(string.Join(", ", dadosOrdenados));
Console.WriteLine();

var avl = new ArvoreAVL<int>();
foreach (int d in dadosOrdenados) avl.Inserir(d);

avl.ExibirVisual();
Console.WriteLine();
Console.WriteLine($"  Tamanho: {avl.Tamanho} nos  |  Altura: {avl.Altura}");
Console.WriteLine();
Console.WriteLine("  Resultado:");
Console.WriteLine($"    - A AVL aplicou rotacoes automaticamente durante a insercao.");
Console.WriteLine($"    - Altura final: {avl.Altura}  (vs. {bst.Altura} na BST — {bst.Altura - avl.Altura}x menor!)");
Console.WriteLine($"    - Busca garantida em O(log n) para qualquer ordem de entrada.");
Console.WriteLine();

Console.WriteLine("  Verificacao — em-ordem de ambas (devem ser identicas):");
Console.Write("    BST: ");
Console.WriteLine(string.Join(", ", bst.EmOrdem()));
Console.Write("    AVL: ");
Console.WriteLine(string.Join(", ", avl.EmOrdem()));
Console.WriteLine("    Mesmos valores, mesma ordenacao — estrutura interna diferente.");

// ════════════════════════════════════════════════════════════════
//  SECAO 3 — AS QUATRO ROTACOES
// ════════════════════════════════════════════════════════════════
Secao("3. AS QUATRO ROTACOES AVL");

Console.WriteLine("  Cada tipo de desequilibrio exige uma rotacao diferente.");
Console.WriteLine("  FB = Fator de Balanceamento = altura(esq) - altura(dir)");
Console.WriteLine("  Invariante AVL: |FB| <= 1 para todos os nos.\n");

// ─── Caso LL ───
Console.WriteLine("  [Caso LL] FB = +2, filho esq com FB >= 0");
Console.WriteLine("  Solucao: ROTACAO SIMPLES a DIREITA");
Console.WriteLine("  Inserindo 30, 20, 10 (piora lado esquerdo a cada insercao):");
var avlLL = new ArvoreAVL<int>();
avlLL.InserirVarios(30, 20, 10);
avlLL.ExibirVisual();
Console.WriteLine("  O [20] subiu; [30] desceu para a direita de [20].\n");

// ─── Caso RR ───
Console.WriteLine("  [Caso RR] FB = -2, filho dir com FB <= 0");
Console.WriteLine("  Solucao: ROTACAO SIMPLES a ESQUERDA");
Console.WriteLine("  Inserindo 10, 20, 30 (piora lado direito a cada insercao):");
var avlRR = new ArvoreAVL<int>();
avlRR.InserirVarios(10, 20, 30);
avlRR.ExibirVisual();
Console.WriteLine("  O [20] subiu; [10] desceu para a esquerda de [20].\n");

// ─── Caso LR ───
Console.WriteLine("  [Caso LR] FB = +2, filho esq com FB < 0");
Console.WriteLine("  Solucao: ROTACAO DUPLA (esquerda no filho, depois direita no no)");
Console.WriteLine("  Inserindo 30, 10, 20:");
var avlLR = new ArvoreAVL<int>();
avlLR.InserirVarios(30, 10, 20);
avlLR.ExibirVisual();
Console.WriteLine("  O [20] subiu para a raiz como resultado das duas rotacoes.\n");

// ─── Caso RL ───
Console.WriteLine("  [Caso RL] FB = -2, filho dir com FB > 0");
Console.WriteLine("  Solucao: ROTACAO DUPLA (direita no filho, depois esquerda no no)");
Console.WriteLine("  Inserindo 10, 30, 20:");
var avlRL = new ArvoreAVL<int>();
avlRL.InserirVarios(10, 30, 20);
avlRL.ExibirVisual();
Console.WriteLine("  O [20] subiu para a raiz.\n");

// ════════════════════════════════════════════════════════════════
//  SECAO 4 — COMPARACAO COM DADOS ALEATORIOS
// ════════════════════════════════════════════════════════════════
Secao("4. COMPARACAO — mesmos dados, ordem aleatoria");

int[] dadosMistos = { 50, 30, 70, 20, 40, 60, 80 };

Console.Write("  Inserindo: ");
Console.WriteLine(string.Join(", ", dadosMistos));
Console.WriteLine();

var bst2 = new ArvoreBinaria<int>();
var avl2 = new ArvoreAVL<int>();
bst2.InserirVarios(dadosMistos);
avl2.InserirVarios(dadosMistos);

Console.WriteLine($"  BST (sem balanceamento) — altura: {bst2.Altura}");
bst2.ExibirVisual();
Console.WriteLine();

Console.WriteLine($"  AVL (com balanceamento) — altura: {avl2.Altura}  (FB de cada no em parenteses)");
avl2.ExibirVisual();
Console.WriteLine();
Console.WriteLine("  Com dados aleatorios as alturas costumam ser similares.");
Console.WriteLine("  A diferenca critica aparece com dados ordenados ou quase-ordenados.");

// ════════════════════════════════════════════════════════════════
//  SECAO 5 — REMOCAO COM REBALANCEAMENTO
// ════════════════════════════════════════════════════════════════
Secao("5. REMOCAO COM REBALANCEAMENTO AUTOMATICO");

Console.WriteLine("  Apos cada remocao, a AVL verifica e corrige o balanceamento.\n");

var avlR = new ArvoreAVL<int>();
avlR.InserirVarios(10, 20, 30, 40, 50, 60, 70); // dados que causariam degeneracao numa BST

Console.WriteLine("  Arvore AVL inicial (mesmos dados da Secao 1):");
avlR.ExibirVisual();
Console.WriteLine($"  Altura: {avlR.Altura}\n");

foreach (int v in new[] { 60, 20, 40 })
{
    Console.WriteLine($"  Removendo {v}...");
    avlR.Remover(v);
    avlR.ExibirVisual();
    Console.WriteLine($"  Altura apos remocao: {avlR.Altura}  |  Nos restantes: {avlR.Tamanho}\n");
}

// ════════════════════════════════════════════════════════════════
//  RESUMO COMPARATIVO
// ════════════════════════════════════════════════════════════════
Linha();
Console.WriteLine("  RESUMO COMPARATIVO: BST vs. AVL");
Console.WriteLine();
Console.WriteLine("  Caracteristica            BST              AVL");
Console.WriteLine("  ─────────────────────────────────────────────────────");
Console.WriteLine("  Busca (caso medio)        O(log n)         O(log n)");
Console.WriteLine("  Busca (pior caso)         O(n) (!)         O(log n) garantido");
Console.WriteLine("  Insercao (caso medio)     O(log n)         O(log n)");
Console.WriteLine("  Insercao (pior caso)      O(n) (!)         O(log n) garantido");
Console.WriteLine("  Overhead por operacao     nenhum           ate 2 rotacoes");
Console.WriteLine("  Complexidade de impl.     baixa            media");
Console.WriteLine("  Indicada quando           dados aleatorios dados potenc. ordenados");
Console.WriteLine();
Console.WriteLine("  Use a AVL quando voce nao controla a ordem de insercao.");
Linha();
Console.WriteLine("  Proximo passo: Projeto 3 — Uso pratico da AVL.");
Linha();

// ════════════════════════════════════════════════════════════════
//  FUNCOES AUXILIARES
// ════════════════════════════════════════════════════════════════

static void Titulo(string texto)
{
    int w = texto.Length + 4;
    Console.WriteLine(new string('=', w));
    Console.WriteLine($"  {texto}");
    Console.WriteLine(new string('=', w));
    Console.WriteLine();
}

static void Secao(string titulo)
{
    Console.WriteLine();
    Console.WriteLine(new string('-', 60));
    Console.WriteLine($"  {titulo}");
    Console.WriteLine(new string('-', 60));
    Console.WriteLine();
}

static void Linha() => Console.WriteLine(new string('-', 60));
