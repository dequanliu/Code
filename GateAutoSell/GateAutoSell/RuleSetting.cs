using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GateAutoSell
{
    // 规则设置类
    public class RuleSetting
    {
        public string Symbol { get; set; }
        public decimal PriceLimit { get; set; }
        public decimal MinAmount { get; set; }
        public decimal MaxAmount { get; set; }
        public bool EnableAutoSell { get; set; }
        public decimal ProfitTarget { get; set; }

        public RuleSetting()
        {
            EnableAutoSell = true;
            MinAmount = 0;
            MaxAmount = decimal.MaxValue;
            ProfitTarget = 0;
        }
    }
}
