using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrganizadorTarefas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tarefa tarefaPessoal = new TarefaPessoal("Lavar a louça da pia", "Cozinha");

            Tarefa tarefaEscolar = new TarefaEscolar("Fazer um organizador de tarefas e versionar com Git",
                "Programação e algoritmos",new DateTime(2026,12,11,23,59,59));

            Console.WriteLine("=== TAREFA PESSOAL COM TAREFA NÃO CONCLUIDA ===");
            tarefaPessoal.ExibirDados();

            tarefaPessoal.MarcarComoConcluida();
            Console.WriteLine("\n=== TAREFA PESSOAL COM TAREFA CONCLUIDA ===");
            tarefaPessoal.ExibirDados();

            Console.WriteLine("\n=== TAREFA ESCOLAR COM TAREFA NÃO CONCLUIDA ===");
            tarefaEscolar.ExibirDados();

            tarefaEscolar.MarcarComoConcluida();
            Console.WriteLine("\n=== TAREFA ESCOLAR COM TAREFA CONCLUIDA ===");
            tarefaEscolar.ExibirDados();

            Console.ReadKey();
        }
    }
}
