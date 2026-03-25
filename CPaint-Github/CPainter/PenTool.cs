using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPainter
{
    public class PenTool
    {
        public PenTool(string cName, float size = 1, bool fill = false, float fillSize = 0)
        {
            name = cName;
            penSize = size;
            fillSC = fill;
            scPenSize = fillSize;
        }
        public string name { get; set; }
        public float penSize { get; set; } = 1;

        public bool fillSC { get; set; } = false;
        public float scPenSize { get; set; } = 0;
    }
}
