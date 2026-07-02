using System;

public class Aluno
{
    public double id {get; set; }
    public string nome {get; set; }
    public int idade {get; set; }
    public string  curso {get; set; }
    public double nota {get; set; }

    public void ExibirInformacoes()
    {
        Console.WriteLine($"id {id}");
        Console.WriteLine($"nome {nome}");
        Console.WriteLine($"idade {idade}");
        Console.WriteLine($"curso {curso}");
        Console.WriteLine($"nota {nota}");
        Console.WriteLine();

        if (nota >= 7)
        {
            Console.WriteLine("Aprovado");
        }
        else
        {
            Console.WriteLine("Reprovado");
        }
        Console.WriteLine();
    }
}

class program
{
    static void Main(string[] args)
    {
        Aluno aluno1 = new Aluno();
        aluno1.id = 20045674;
        aluno1.nome = "Igor Barbosa";
        aluno1.idade = 27;
        aluno1.curso = "Desenvolvedor web";
        aluno1.nota = 10.0;

        Aluno aluno2 = new Aluno();
        aluno2.id = 4568973;
        aluno2.nome = "Luisa Francisca De souza";
        aluno2.idade = 34;
        aluno2.curso = "Ciencia Da Computacao";
        aluno2.nota = 5.0;

        Console.WriteLine(aluno1);
        aluno1.ExibirInformacoes();

        Console.WriteLine(aluno2);
        aluno2.ExibirInformacoes();
    }
}
