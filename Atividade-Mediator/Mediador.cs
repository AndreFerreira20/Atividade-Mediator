using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Mediator
{
    public interface Mediador
    {
        void Notify(Colaborador user, string msg);
        void Register(Colaborador user);

    }
}
