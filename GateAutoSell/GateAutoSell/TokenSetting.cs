using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GateAutoSell
{
    // Token设置类
    public class TokenSetting
    {
        public string Name { get; set; }
        public bool Enabled { get; set; }
        public decimal MinAmount { get; set; }
        public decimal MaxAmount { get; set; }
        public decimal Balance { get; set; }

        public TokenSetting()
        {
            Enabled = true;
            MinAmount = 0;
            MaxAmount = decimal.MaxValue;
        }
    }
}
