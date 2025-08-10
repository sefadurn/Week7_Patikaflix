using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patikaflix
{
    internal class KomediDiziler
    {
        public string DiziAdi { get; set; }
        public string Turu { get; set; }
        public string Yonetmen { get; set; }


        public override string ToString()
        {
            return $"{DiziAdi} - {Turu} - {Yonetmen}";
        }
    }
}
