using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Moneda.Controllers
{
    public class DtoEntrada
    {
        
        public decimal cantidad { get; set; }
        public string tipotipoMonedaEntrada { get; set; }
        public string tipoMonedaSalida { get; set; }
    }
}