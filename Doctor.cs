using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5bW257238
{
    internal class Doctor
    {
        public int DoctorId { get;}
        public string Actor { get;}
        public int Series { get; }
        public int Age { get; }
        public String Debut { get; }
        public byte[] Picture { get; }

        public Doctor(int doctorId, string actor, int series, int age, string debut, byte[] picture)
        {
            DoctorId = doctorId;
            Actor = actor;
            Series = series;
            Age = age;
            Debut = debut;
            Picture = picture;
        }

        public override string ToString() => Actor;
    }
}
