using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Moneda.Models
{
    public class Cambio
    {
        public int amount { get; set; }
        public int date { get; set; }
        public Rates rates { get; set; }
    }
}