using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDVN.Model
{
    public class MachineStatus
    {
        public double StartTime { get; set; } // Giờ bắt đầu (0 - 24)
        public double EndTime { get; set; }   // Giờ kết thúc (0 - 24)
        public string StatusType { get; set; } // Loại trạng thái (Operation, Fault, Break,...)
    }
}
