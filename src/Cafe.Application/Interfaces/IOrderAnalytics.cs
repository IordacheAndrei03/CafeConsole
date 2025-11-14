using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Application.Interfaces
{
    public interface IOrderAnalytics
    {
        public int OrderCount { get; }
        public decimal Revenue { get; }
    }
}
