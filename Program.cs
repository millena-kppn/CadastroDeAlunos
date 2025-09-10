// See https://aka.ms/new-console-template for more information
//variaveis
bool deveContinuar = true;
var alunos = new List<string>();
//laço de repetição
while (deveContinuar) 
{ 
Console.WriteLine("Bem vindo ao programa de cadastro de aluno.");
Console.WriteLine("Qual o nome do aluno?");
string nomeAluno = Console.ReadLine();
    alunos.Add(nomeAluno);// Adiciona o nome do aluno à lista
    Console.WriteLine($"O nome do aluno é {nomeAluno}");
    foreach (var aluno in alunos)// Itera sobre a lista de alunos
    {
        Console.WriteLine($"Aluno cadastrado: {aluno}");
    }
}


