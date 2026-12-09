using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrganizadorTarefas
{
    public class TarefaEscolar:Tarefa
    {
        private string materia;
        private DateTime dataEntrega;

        public TarefaEscolar(string descricao,string materia,DateTime dataEntrega):base(descricao)
        {
            this.materia = materia;
            this.dataEntrega = dataEntrega;
        }

        public string Materia
        {
            get
            {
                return this.materia;
            }
        }
        public DateTime DataEntrega
        {
            get
            {
                return this.dataEntrega;
            }
        }

        public override void ExibirDados()
        {
            base.ExibirDados();
            Console.WriteLine("=== MATÉRIA DA TAREFA ===");
            Console.WriteLine("\nMatéria: {0}", Materia);
            Console.WriteLine("=== DATA DE ENTREGA DA TAREFA ===");
            Console.WriteLine("\nData de Entrega: {0}", DataEntrega);
        }
    }
}
