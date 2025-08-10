using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patikaflix
{
    internal class Diziler
    {
        public string DiziAdi { get; set; }
        public int YapimYili { get; set; }
        public string Turu { get; set; }
        public int YayinYili { get; set; }
        public string Yonetmen { get; set; }
        public string Platform { get; set; }


        public override string ToString()
        {
            return $"{DiziAdi} - {YapimYili} - {Turu} - {YayinYili} - {Yonetmen} - {Platform}";
        }
    }

}



