using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp
{
    public class CompareItems
    {
        public int id_tarif { get; set; }
        public string tarif_name { get; set; }
        public decimal totalCost { get; set;  }
        public decimal tech { get; set;  }
        public decimal master { get; set;  }
        public decimal yurist { get; set;  }
        public int duration { get; set;  }

    }

    public static class CompareStorage
    {
        public static List<CompareItems> Items = new List<CompareItems>();
    }
}
