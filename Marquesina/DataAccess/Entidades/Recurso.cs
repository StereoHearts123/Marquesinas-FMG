using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marquesina.DataAccess.Entidades
{
    class Recurso
    {
        public Recurso() { }
        public int ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
        public string DeviceCode { get; set; }
        public string DepartmentCode { get; set; }
        public string ResourceCode { get; set; }
        public string PartNumber { get; set; }
    }
}
