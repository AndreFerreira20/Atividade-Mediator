using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Mediator
{
    internal class ChatRoom : Mediador
    {
        private List<Colaborador> usuarios = new List<Colaborador> { };

        public ChatRoom() { }

        
        public void Register(Colaborador user)
        {
            foreach (Colaborador usuario in usuarios)
            {
                Usuario pessoa = (Usuario)user;

                if (pessoa == usuario)
                {
                    Console.WriteLine($"Usuário {pessoa.nome} já cadastrado.");
                    return;
                }

                continue;
            }

            usuarios.Add(user);
        }
        

        public void Notify(Colaborador usuario, string msg)
        {
            Usuario recebe;

            foreach (Colaborador user in usuarios)
            {
                if (user == usuario)
                    continue;

                Usuario pessoa = (Usuario)usuario;
                recebe = (Usuario)user;

                recebe.ReceiveMSG(pessoa, msg);
            }

            Console.WriteLine("\n\n");
        }
    }
}
