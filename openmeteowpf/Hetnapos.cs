using System;
using System.Collections.Generic;
using System.Text;

namespace openmeteowpf
{
    public class Hetnapos
    {
        public Hourly hourly { get; set; }

        public Hetnapos(Hourly hourly)
        {
            this.hourly = hourly;
        }

    }

    public class Hourly
    {
        public List<String> hours { get; set; }
        public List<String> tempreture_2m
        {
            get; set;
        }
    }
}
