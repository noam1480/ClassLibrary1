using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Student : Person
    {
        private int tel;

        public int Tel { get => tel; set => tel = value; }
    }
}
