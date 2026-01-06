using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Teacher : Person
    {
        private bool iseducator;
        private DateTime startworkingdate;

        public bool Iseducator { get => iseducator; set => iseducator = value; }
        public DateTime Startworkingdate { get => startworkingdate; set => startworkingdate = value; }
    }
}
