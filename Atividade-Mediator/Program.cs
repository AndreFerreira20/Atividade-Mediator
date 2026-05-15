using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Mediator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ChatRoom room = new ChatRoom();

            Usuario user1 = new Usuario("André");
            Usuario user2 = new Usuario("Aninha");
            Usuario user3 = new Usuario("Cabeça de Prego");

            user1.SetMediador(room);
            user2.SetMediador(room);
            user3.SetMediador(room);

            user1.SendMSG("aloo");
            user2.SendMSG("Perneta");
            user3.SendMSG("Tomaaa");
        }
    }
}
