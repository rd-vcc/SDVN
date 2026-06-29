using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDVN.Model
{
    public class ProductOutput
    {
        public DateTime Day { get; set; }
        public string LineName { get; set; }
        public string MachineName { get; set; }
        public int TotalProduct_Target { get; set; }
        public int TotalProduct_Actual { get; set; }
        public int TotalProduct_OK { get; set; }
        public int TotalProduct_NG { get; set; }
        public int ProductShift1_Target { get; set; }
        public int ProductShift1_Actual { get; set; }
        public int ProductShift1_OK { get; set; }
        public int ProductShift1_NG { get; set; }
        public int ProductShift2_Target { get; set; }
        public int ProductShift2_Actual { get; set; }
        public int ProductShift2_OK { get; set; }
        public int ProductShift2_NG { get; set; }
        public int ProductShift3_Target { get; set; }
        public int ProductShift3_Actual { get; set; }
        public int ProductShift3_OK { get; set; }
        public int ProductShift3_NG { get; set; }

    }
}
