using System;
using System.Collections.Generic;
using System.Text;

namespace stajio.Models
{
    public class User // sınıf
    {
        public int UserID { get; set;  } // get bilgiyi okumayı, set bilgiyi değiştirmeyi sağlar
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string UserType { get; set; } // öğrenci mi işletme mi?
    }
}
