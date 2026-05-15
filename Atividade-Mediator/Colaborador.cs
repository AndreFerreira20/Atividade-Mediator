using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Mediator
{
    public abstract class Colaborador
    {
        protected Mediador mediador;
    
        public void SetMediador(Mediador mediador)
        {
            this.mediador = mediador;
            mediador.Register(this);
        }
        
    }
}
