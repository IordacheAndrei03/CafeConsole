using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeConsole.Domain.Beverages
{
    public class Tea:IBeverage
    {
        public string Name => "Tea";

        public decimal Cost() => 2.50m;

        public string Describe() => "Tea";
    }
}
