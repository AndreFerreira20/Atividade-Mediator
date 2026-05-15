using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Mediator
{
    internal class Usuario : Colaborador
    {
        public string nome;      

        public void SendMSG(string msg)
        {
            mediador.Notify(this, msg);
        }

        public void ReceiveMSG(Colaborador user, string msg)
        {
            Usuario pessoa = (Usuario)user;
            Console.WriteLine($"[{nome.ToUpper()}]: Mensagem recebida de {pessoa.nome}");
        }
    }
}
