using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeConsole.Domain.Beverages
{
    public class Espresso:IBeverage
    {
        public string Name => "Espresso";

        public decimal Cost() => 2.50m;

        public string Describe() => "Espresso";
    }
}
