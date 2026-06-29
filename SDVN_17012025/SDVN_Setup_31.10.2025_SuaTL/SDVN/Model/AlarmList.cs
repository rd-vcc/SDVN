using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDVN.Model
{
    public class AlarmList
    {
        public string MachineName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string AlarmNo { get; set; }
        public int Count { get; set; }
        public string Message { get; set; }
        public double RecoveryTime { get; set; }
    }
}
