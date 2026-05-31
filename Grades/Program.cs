using Microsoft.AspNetCore.Mvc.Rendering;

List<string> alunos = new List<string>();
List<double> notas = new List<double>();

Console.Write("Quantos alunos deseja cadastrar? ");

int quantidade = int.Parse(Console.ReadLine());

for (int i = 0; i < quantidade; i++)
{
    Console.WriteLine();

    Console.Write($"Nome do aluno {i + 1}: ");
    string nome = Console.ReadLine();

    Console.Write($"Nota do aluno {i + 1}: ");
    double nota = double.Parse(Console.ReadLine());

    alunos.Add(nome);
    notas.Add(nota);
}
double soma = 0;

Console.WriteLine();
Console.WriteLine("=== RESULTADO ===");

for (int i = 0; i < alunos.Count; i++)
{
    string status;

    if (notas[i] >= 6)
    {
        status = "Aprovado";
    }
    else
    {
        status = "Reprovado";
    }

    Console.WriteLine($"Aluno: {alunos[i]} - Nota: {notas[i]} - Status: {status}");

    soma += notas[i];
}

double media = soma / alunos.Count;

Console.WriteLine();
Console.WriteLine($"Média da turma: {media:F2}");
Console.ReadKey();