using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using MiBotica.SolPedido.Utiles;




namespace MiBotica.SolPedido.Entidades.Base
{
    public class BaseLN : Controller
    {
        protected log4net.ILog Log
        {
            get
            {
                return
                    log4net.LogManager.GetLogger(MethodBase.GetCurrentMethod().GetType());
            }
        }
    }
}
