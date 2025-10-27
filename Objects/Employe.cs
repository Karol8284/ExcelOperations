using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExcelOperations.Objects
{
    public class Employe
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public decimal Salary { get; set; }

        public decimal Age { get; set; }
        public Employe() { }

    }
}
