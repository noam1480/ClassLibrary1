using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class City : BaseEntity
    {
        private string name;

        public string Name { get => name; set => name = value; }
    }
}
