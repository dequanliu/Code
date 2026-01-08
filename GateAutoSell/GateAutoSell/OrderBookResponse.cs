using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GateAutoSell
{
    public class OrderBookResponse
    {
        public long id { get; set; }
        public long current { get; set; }
        public long update { get; set; }
        public List<List<string>> asks { get; set; }
        public List<List<string>> bids { get; set; }
    }
}
