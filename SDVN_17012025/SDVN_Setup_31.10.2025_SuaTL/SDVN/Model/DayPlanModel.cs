using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDVN.Model
{
    public class DayPlanModel
    {
        public DateTime Day { get; set; }
        public string DayPlan { get; set; }
        public string LineName { get; set; }
        public string MachineName { get; set; }
        public string CycleTime { get; set; }
        public string TargetProduct { get; set; }
        public DateTime? StartShift_1 { get; set; }
        public DateTime? EndShift_1 { get; set; }
        public DateTime? StartShift_2 { get; set; }
        public DateTime? EndShift_2 { get; set; }
        public string ExceedTime_1 { get; set; } //Quy
        public string ExceedTime_2 { get; set; } //Quy
        public DateTime? StartExceedTime_1 { get; set; }
        public DateTime? EndExceedTime_1 { get; set; }
        public DateTime? StartExceedTime_OT1 { get; set; }
        public DateTime? EndExceedTime_OT1 { get; set; }

        public DateTime? StartExceedTime_2 { get; set; }
        public DateTime? EndExceedTime_2 { get; set; }
        public DateTime? StartExceedTime_OT2 { get; set; }
        public DateTime? EndExceedTime_OT2 { get; set; }

    }
}
