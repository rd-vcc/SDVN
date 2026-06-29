using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace SDVN.Model
{
    public class TimeSegment
    {
        public string Name { get; set; }
        public TimeSpan Start { get; set; }
        public TimeSpan End { get; set; }
        public Brush Color { get; set; } // Màu theo dạng hex

        public int Width {  get; set; }
        public int Height { get; set; }
    }
}
