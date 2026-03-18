using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marquesina.DataAccess.Entidades
{
    class Estacion
    {
        public Estacion() { }
        /*public int id { get; set; }
        public string recurso { get; set; }
        public string estacion { get; set; }
        public string num_parte { get; set; }
        public string zona { get; set; }
        public Boolean estatus { get; set; } */
        public int ID { get; set; }
        public string RESOURCENAME { get; set;}
        public string DEPT { get; set; }
        public string RESOURCE { get; set; }
        public string PATH { get; set; }
        public string ACTIVE { get; set; }
        public string MANUAL { get; set; }
        public string REPORTING_DEVICE { get; set; }     
        public int SUBRESOURCE { get; set; }
    }
}
