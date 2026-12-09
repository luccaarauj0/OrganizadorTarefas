using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrganizadorTarefas
{
    public class TarefaPessoal:Tarefa
    {
        private string categoria;

        public TarefaPessoal(string descricao, string categoria) :base(descricao)
        {
            this.categoria = categoria;
        }

        public string Categoria
        {
            get
            {
                return this.categoria;
            }
        }
        public override void ExibirDados()
        {
            base.ExibirDados();
            Console.WriteLine("=== CATEGORIA DA TAREFA ===");
            Console.WriteLine("\nCategoria: {0}", Categoria);
        }
    }
}
