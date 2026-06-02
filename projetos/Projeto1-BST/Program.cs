// ================================================================
//  Program.cs — Demonstração Didática da BST
//  Projeto 1 — Árvore Binária de Pesquisa (BST)
//  UDA: Introdução às Árvores em C# — PUC Minas
//
//  Execute com: dotnet run
//
//  O que você vai ver:
//    1. Inserção passo a passo com visualização da árvore
//    2. Pesquisa recursiva e iterativa
//    3. Remoção nos três casos (folha, 1 filho, 2 filhos)
//    4. Os quatro percursos comparados lado a lado
//    5. Impacto da ordem de inserção na altura da árvore
//    6. BST de strings como dicionário ordenado
// ================================================================

using Projeto1_BST;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Titulo("PROJETO 1  —  ARVORE BINARIA DE PESQUISA  (BST)");

// ════════════════════════════════════════════════════════════════
//  SECAO 1 — INSERCAO
// ════════════════════════════════════════════════════════════════
Secao("1. INSERCAO");

Console.WriteLine("Inserindo os valores: 50, 30, 70, 20, 40, 80, 35");
Console.WriteLine();
Console.WriteLine("  Regra da BST:");
Console.WriteLine("    novo valor < no atual  -->  vai para a ESQUERDA");
Console.WriteLine("    novo valor > no atual  -->  vai para a DIREITA");
Console.WriteLine("    O novo no e sempre inserido como FOLHA.\n");

var bst = new ArvoreBinaria<int>();
bst.InserirVarios(50, 30, 70, 20, 40, 80, 35);

Console.WriteLine("Estrutura da arvore (filho direito aparece acima do esquerdo):");
bst.ExibirVisual();
Console.WriteLine();
Console.WriteLine($"  Tamanho (total de nos): {bst.Tamanho}");
Console.WriteLine($"  Altura da arvore:       {bst.Altura}");
Console.WriteLine($"  Minimo (no mais a esq): {bst.Minimo()?.Valor}");
Console.WriteLine($"  Maximo (no mais a dir): {bst.Maximo()?.Valor}");

// ════════════════════════════════════════════════════════════════
//  SECAO 2 — PESQUISA
// ════════════════════════════════════════════════════════════════
Secao("2. PESQUISA");

Console.WriteLine("A cada passo, a propriedade da BST elimina metade dos nos.");
Console.WriteLine("Em uma arvore balanceada: O(log n) comparacoes.\n");

Console.WriteLine("  Rastreamento da busca por 35:");
Console.WriteLine("    Raiz [50]: 35 < 50  -->  vai para a ESQUERDA");
Console.WriteLine("    No   [30]: 35 > 30  -->  vai para a DIREITA");
Console.WriteLine("    No   [40]: 35 < 40  -->  vai para a ESQUERDA");
Console.WriteLine("    No   [35]: 35 == 35 -->  ENCONTRADO! (4 comparacoes)\n");

int[] alvos = { 35, 40, 99 };
foreach (int alvo in alvos)
{
    var noEncontrado = bst.PesquisarIterativo(alvo);
    string resultado = noEncontrado is not null ? "ENCONTRADO" : "nao existe na arvore";
    Console.WriteLine($"  Buscando {alvo,3}: {resultado}");
}

Console.WriteLine();
Console.WriteLine("  Versao recursiva vs. iterativa — mesmo resultado, logica diferente:");
Console.WriteLine($"    Recursivo (35):  {(bst.PesquisarRecursivo(35) is not null ? "encontrado" : "nao encontrado")}");
Console.WriteLine($"    Iterativo (35):  {(bst.PesquisarIterativo(35) is not null ? "encontrado" : "nao encontrado")}");
Console.WriteLine("    A recursiva usa a pilha de chamadas; a iterativa usa um loop while.");

// ════════════════════════════════════════════════════════════════
//  SECAO 3 — REMOCAO (OS TRES CASOS)
// ════════════════════════════════════════════════════════════════
Secao("3. REMOCAO — OS TRES CASOS");

var r = new ArvoreBinaria<int>();
r.InserirVarios(50, 30, 70, 20, 40, 80, 35);

Console.WriteLine("Arvore inicial:");
r.ExibirVisual();
Console.WriteLine();

// Caso 1
Console.WriteLine("  CASO 1: Remover 35 (no FOLHA — sem filhos)");
Console.WriteLine("  Solucao: simplesmente remove o no e atualiza a referencia do pai para null.\n");
r.Remover(35);
r.ExibirVisual();
Console.WriteLine();

// Caso 2
Console.WriteLine("  CASO 2: Remover 70 (no com UM filho — filho direito 80)");
Console.WriteLine("  Solucao: o filho unico sobe e ocupa o lugar do no removido.\n");
r.Remover(70);
r.ExibirVisual();
Console.WriteLine();

// Caso 3
Console.WriteLine("  CASO 3: Remover 30 (no com DOIS filhos — esq:20, dir:40)");
Console.WriteLine("  Solucao: encontra o SUCESSOR IN-ORDER (menor da subarvore direita).");
Console.WriteLine("    --> Sucessor de 30 = minimo de {40} = 40");
Console.WriteLine("    --> Copia 40 para onde estava 30");
Console.WriteLine("    --> Remove o no original do 40 (que era folha -> Caso 1)\n");
r.Remover(30);
r.ExibirVisual();
Console.WriteLine($"\n  Estado final: {r.Tamanho} nos | altura {r.Altura}");

// ════════════════════════════════════════════════════════════════
//  SECAO 4 — PERCURSOS
// ════════════════════════════════════════════════════════════════
Secao("4. PERCURSOS (TRAVERSALS)");

var p = new ArvoreBinaria<int>();
p.InserirVarios(50, 30, 70, 20, 40, 80);

Console.WriteLine("Arvore usada:");
p.ExibirVisual();
Console.WriteLine();

string preOrdem = string.Join(", ", p.PreOrdem());
string emOrdem  = string.Join(", ", p.EmOrdem());
string posOrdem = string.Join(", ", p.PosOrdem());
string largura  = string.Join(", ", p.EmLargura());

Console.WriteLine("  Percurso          Ordem de visita          Resultado");
Console.WriteLine("  ─────────────────────────────────────────────────────");
Console.WriteLine($"  Pre-ordem         Raiz -> Esq -> Dir:      {preOrdem}");
Console.WriteLine($"  Em-ordem          Esq  -> Raiz -> Dir:     {emOrdem}");
Console.WriteLine($"  Pos-ordem         Esq  -> Dir  -> Raiz:    {posOrdem}");
Console.WriteLine($"  Em largura (BFS)  nivel por nivel:         {largura}");
Console.WriteLine();
Console.WriteLine("  *** Em-ordem retorna os valores em ORDEM CRESCENTE! ***");
Console.WriteLine("      Isso e uma propriedade de toda BST valida.\n");

Console.WriteLine("  Impressao da arvore por nivel (percurso em largura):");
p.ImprimirPorNivel();

// ════════════════════════════════════════════════════════════════
//  SECAO 5 — IMPACTO DA ORDEM DE INSERCAO
// ════════════════════════════════════════════════════════════════
Secao("5. IMPACTO DA ORDEM DE INSERCAO NA ALTURA");

Console.WriteLine("Os mesmos 7 valores, ordens diferentes — resultados muito diferentes:\n");

var bstBal = new ArvoreBinaria<int>();
bstBal.InserirVarios(40, 20, 60, 10, 30, 50, 70);
Console.WriteLine($"  Ordem: 40, 20, 60, 10, 30, 50, 70  -->  Altura: {bstBal.Altura}  (BALANCEADA)");
bstBal.ExibirVisual();
Console.WriteLine();

var bstDeg = new ArvoreBinaria<int>();
bstDeg.InserirVarios(10, 20, 30, 40, 50, 60, 70);
Console.WriteLine($"  Ordem: 10, 20, 30, 40, 50, 60, 70  -->  Altura: {bstDeg.Altura}  (DEGENERADA!)");
bstDeg.ExibirVisual();
Console.WriteLine();

Console.WriteLine($"  Altura balanceada: {bstBal.Altura} (busca em ate {bstBal.Altura + 1} comparacoes)");
Console.WriteLine($"  Altura degenerada: {bstDeg.Altura} (busca em ate {bstDeg.Altura + 1} comparacoes = O(n)!)");
Console.WriteLine();
Console.WriteLine("  Quando inserimos em ordem crescente ou decrescente,");
Console.WriteLine("  a BST vira uma lista ligada. A AVL (Projeto 2) resolve isso.");

// ════════════════════════════════════════════════════════════════
//  SECAO 6 — BST DE STRINGS
// ════════════════════════════════════════════════════════════════
Secao("6. BST DE STRINGS — DICIONARIO ORDENADO");

var dic = new ArvoreBinaria<string>();
string[] palavras = { "python", "csharp", "java", "rust", "go", "kotlin", "swift" };

Console.Write("  Inserindo (fora de ordem): ");
Console.WriteLine(string.Join(", ", palavras));
foreach (string palavra in palavras) dic.Inserir(palavra);

Console.WriteLine();
Console.WriteLine("  Estrutura da arvore:");
dic.ExibirVisual();

Console.WriteLine();
Console.Write("  Em-ordem (alfabetico):  ");
Console.WriteLine(string.Join(", ", dic.EmOrdem()));
Console.WriteLine();
Console.WriteLine("  A BST organiza strings em ordem alfabetica automaticamente.");
Console.WriteLine("  O percurso em-ordem sempre entrega os elementos ordenados.");

Linha();
Console.WriteLine("  Proximo passo: Projeto 2 — Arvore AVL (auto-balanceamento).");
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
    Console.WriteLine(new string('-', 55));
    Console.WriteLine($"  {titulo}");
    Console.WriteLine(new string('-', 55));
    Console.WriteLine();
}

static void Linha() => Console.WriteLine(new string('-', 55));
