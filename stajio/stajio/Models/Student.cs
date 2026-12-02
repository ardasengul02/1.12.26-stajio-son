using System;
using System.Collections.Generic;
using System.Text;

namespace stajio.Models
{
    public class Student : User // : User ifadesi student sınıfının user sınıfından kalıtım aldığını gösteriyor. Yani student artık user sınıfındaki özelliklere de sahip.
    {
        public string School { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string ClassLevel { get; set; } = string.Empty;
    }
}
