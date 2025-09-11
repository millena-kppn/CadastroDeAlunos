// See https://aka.ms/new-console-template for more information
//variaveis
bool deveContinuar = true;
var alunos = new List<string>();
//laço de repetição
while (deveContinuar) 
{ 
    //Console.WriteLine("Bem vindo ao programa de cadastro de aluno.");
    Console.WriteLine("Oque deseja cadastrar fazer? 1 - Cadastrar, 2 - Remover, 3 - Listar, 0 - Fechar o programa");
    //Console.WriteLine("Qual o nome do aluno?");
    string opcao = Console.ReadLine();
    if (opcao == "1")
    {
        Console.WriteLine("Qual o nome do aluno?");
        string nomeAluno = Console.ReadLine();
        alunos.Add(nomeAluno);// Adiciona o nome do aluno à lista
        Console.WriteLine($"Aluno(a) cadastrado, {nomeAluno}.");
    }
    else if (opcao == "2") {
        Console.WriteLine("Qual o nome do aluno que deseja remover?");
        string nomeAluno = Console.ReadLine();
        alunos.Remove(nomeAluno);// Remove o nome do aluno da lista
        Console.WriteLine($"Aluno(a) removido, {nomeAluno}.");

    }
    else if (opcao == "3")
    {
        //laço de repetição
        foreach (var aluno in alunos)// Itera sobre a lista de alunos
        {
            Console.WriteLine($"Aluno cadastrado: {aluno}");
        }
    }
    else if (opcao == "0")
    {
        deveContinuar = false;
    }
    else
    {
        Console.WriteLine("Opção inválida, tente novamente.");
    }
    //string nomeAluno = Console.ReadLine();
    //alunos.Add(nomeAluno);// Adiciona o nome do aluno à lista
    //Console.WriteLine($"O nome do aluno é {nomeAluno}");
    //foreach (var aluno in alunos)// Itera sobre a lista de alunos
    //{
    //    Console.WriteLine($"Aluno cadastrado: {aluno}");
    //}
}
