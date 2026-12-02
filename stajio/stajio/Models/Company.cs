using System;
using System.Collections.Generic;
using System.Text;

namespace stajio.Models
{
    public class Company : User
    {
        public string Sector { get; set; } = string.Empty;
        public string Website { get; set; } = string.Empty;
    }
}
