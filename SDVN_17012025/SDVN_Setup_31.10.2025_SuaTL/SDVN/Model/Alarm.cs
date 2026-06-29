using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDVN.Model
{
    public class Alarm
    {
        public int No { get;set; }
        public string AlarmNo { get; set; }
        public string Message { get; set;}
        public int Count { get; set; }
        public int WaitTime { get; set; }
        public double RecoveryTime { get; set; }
    }
}
