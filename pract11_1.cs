using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract11_1
{
     class pract11_1
    {
        public string name;
        public int rost;
        private double ves;

        public double GetEat()
        {
            return ves;
        }
        public void StartVes(double start)
        {
            ves=start;
        }
        public void SetEat(double eda)
        {
            double kkal = eda * 1000;
            if (eda > 5 && eda <= 10)
            {
                rost = rost - 1;
                ves = ves + (kkal - 1600) * 0.7/1000;
            }

            else if (eda > 10)
            {
                rost = rost - 2;
                ves = ves + (kkal + 1800) * 0.5/1000;
                
            }
            else
            {
                ves = ves + kkal * 0.1/1000;
            }
        }
    }
}
