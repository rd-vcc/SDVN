using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDVN.Model
{
    public class Machine
    {
        public int MachineID { get; set; }
        public string MachineName { get; set; }
        public int LineID { get; set; }
        public int IDwithPLC { get; set; }
        public double CycleTime { get; set; }   
    }
}
