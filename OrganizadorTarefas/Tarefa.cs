using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrganizadorTarefas
{
    public abstract class Tarefa
    {
        private string descricao;
        private bool concluida;

        public Tarefa(string descricao)
        {
            this.descricao = descricao;
            this.concluida = false;
        }

        public string Descricao
        {
            get
            {
                return this.descricao;
            }
        }
        public bool Concluida
        {
            get
            {
                return this.concluida;
            }
        }

        public void MarcarComoConcluida()
        {
            this.concluida = true;
        }

        public virtual void ExibirDados()
        {

            Console.WriteLine("=== DESCRIÇÃO DA TAREFA ===");
            Console.WriteLine("\nDescrição: {0}",Descricao);
            Console.WriteLine("=== STATUS DA TAREFA ===");
            Console.WriteLine("\nStatus: {0}", Concluida?"Concluida":"Não Concluida");

        }
    }
    
}
