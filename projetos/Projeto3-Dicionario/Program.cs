// ================================================================
//  Program.cs — Dicionário Digital com BST
//  Projeto 3 — Aplicação Prática
//  UDA: Introdução às Árvores em C# — PUC Minas
//
//  Execute com: dotnet run
//
//  Demonstra o uso prático de uma Árvore Binária de Pesquisa
//  como estrutura de dados de um dicionário digital.
//
//  Operações demonstradas:
//    1. Inserção de palavras fora de ordem alfabética
//    2. Busca em O(log n)
//    3. Listagem em ordem alfabética via percurso em-ordem
//    4. Remoção com rebalanceamento automático (AVL)
//    5. O problema do desbalanceamento (inserção em ordem)
// ================================================================

using Projeto3_Dicionario;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Titulo("PROJETO 3  —  DICIONARIO DIGITAL COM BST");
Console.WriteLine("Aplicacao pratica de uma Arvore Binaria de Pesquisa:\n");
Console.WriteLine("  + Inserir palavra     O(log n)");
Console.WriteLine("  ? Buscar palavra      O(log n)");
Console.WriteLine("  - Remover palavra     O(log n)");
Console.WriteLine("  = Listar (em-ordem)   O(n) — ja em ordem alfabetica!\n");

// ════════════════════════════════════════════════════════════════
//  1. INSERINDO PALAVRAS FORA DE ORDEM ALFABETICA
// ════════════════════════════════════════════════════════════════
Secao("1. INSERINDO PALAVRAS");

var dic = new Dicionario();

string[] palavras = {
    "programacao", "algoritmo", "recursao",
    "estrutura", "dados", "arvore", "no"
};

Console.WriteLine("Palavras inseridas (fora de ordem):");
Console.WriteLine("  " + string.Join(", ", palavras));

foreach (string p in palavras)
    dic.Adicionar(p);

Console.WriteLine($"\nTotal: {dic.Total} palavras no dicionario.");

// ════════════════════════════════════════════════════════════════
//  2. ESTRUTURA INTERNA DA ARVORE
// ════════════════════════════════════════════════════════════════
Secao("2. ESTRUTURA INTERNA DA ARVORE (AVL)");

Console.WriteLine("Veja como a AVL organizou as palavras:");
Console.WriteLine("(FB = Fator de Balanceamento: deve ser -1, 0 ou +1)\n");
dic.ExibirEstrutura();

Console.WriteLine();
Console.WriteLine("Observe: a arvore esta balanceada mesmo com 7 palavras.");
Console.WriteLine("A busca nunca percorre mais de log2(7) ≈ 3 nos.");

// ════════════════════════════════════════════════════════════════
//  3. BUSCA
// ════════════════════════════════════════════════════════════════
Secao("3. BUSCA EM O(log n)");

string[] buscas = { "algoritmo", "arvore", "grafo", "dados", "pilha" };

Console.WriteLine("Buscando palavras no dicionario:\n");
foreach (string b in buscas)
{
    bool encontrou = dic.Buscar(b);
    string icone = encontrou ? "✓" : "✗";
    string status = encontrou ? "encontrada" : "nao existe";
    Console.WriteLine($"  {icone}  '{b}' — {status}");
}

// ════════════════════════════════════════════════════════════════
//  4. LISTAGEM EM ORDEM ALFABETICA
// ════════════════════════════════════════════════════════════════
Secao("4. LISTAGEM EM ORDEM ALFABETICA — percurso em-ordem");

Console.WriteLine("Percurso em-ordem (Esquerda → Raiz → Direita):");
Console.WriteLine("Numa BST de strings = ordem ALFABETICA automatica!\n");

Console.Write("Resultado: ");
Console.WriteLine(string.Join(", ", dic.Listar()));
// algoritmo, arvore, dados, estrutura, no, programacao, recursao

Console.WriteLine();
Console.WriteLine("Nenhum algoritmo de ordenacao foi usado —");
Console.WriteLine("a propria estrutura da arvore garante a ordem.");

// ════════════════════════════════════════════════════════════════
//  5. REMOCAO
// ════════════════════════════════════════════════════════════════
Secao("5. REMOCAO");

Console.WriteLine("Removendo 'dados' e 'no'...\n");
dic.Remover("dados");
dic.Remover("no");

Console.WriteLine($"Dicionario apos remocao: {dic.Total} palavras");
Console.Write("Ordem alfabetica: ");
Console.WriteLine(string.Join(", ", dic.Listar()));
// algoritmo, arvore, estrutura, programacao, recursao

// ════════════════════════════════════════════════════════════════
//  6. O PROBLEMA DO DESBALANCEAMENTO
// ════════════════════════════════════════════════════════════════
Secao("6. BST SIMPLES vs. AVL — o impacto da ordem de insercao");

Console.WriteLine("Inserindo as mesmas palavras em ORDEM ALFABETICA:\n");

// Simula uma BST sem balanceamento para mostrar o problema
// (usando contagem manual de niveis)
string[] emOrdem = { "algoritmo", "arvore", "dados", "estrutura", "no", "programacao", "recursao" };

Console.WriteLine("  BST simples (sem AVL) com insercao em ordem:");
Console.WriteLine();
int nivel = 0;
foreach (string p in emOrdem)
{
    Console.WriteLine($"  {"  ".PadLeft(nivel * 2)}[{p}]");
    nivel++;
}
Console.WriteLine();
Console.WriteLine($"  Altura: {emOrdem.Length - 1}  ← O(n)! busca degrada para lista ligada");
Console.WriteLine();

var dicAVL = new Dicionario();
foreach (string p in emOrdem) dicAVL.Adicionar(p);

Console.WriteLine("  AVL (este projeto) com a mesma ordem de insercao:");
dicAVL.ExibirEstrutura();

Linha();
Console.WriteLine();
Console.WriteLine("CONCLUSAO:");
Console.WriteLine("  A AVL rebalanceou automaticamente — altura mantida em O(log n).");
Console.WriteLine("  A BST simples teria degenerado em altura 6 (lista ligada).");
Console.WriteLine();
Console.WriteLine("  Para um dicionario real (200.000 palavras), a diferenca entre");
Console.WriteLine("  O(log n) e O(n) e a diferenca entre 17 e 200.000 comparacoes.");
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
    Console.WriteLine(new string('-', 58));
    Console.WriteLine($"  {titulo}");
    Console.WriteLine(new string('-', 58));
    Console.WriteLine();
}

static void Linha() => Console.WriteLine(new string('-', 58));
