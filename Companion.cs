using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5bW257238
{
    internal class Companion
    {
        public string Name { get; }
        public string Actor {  get; }
        public int DoctorId { get; }
        public string StoryId { get; }


        public Companion(string name, string actor, int doctorId, string storyId)
        {
            Name = name;
            Actor = actor;
            DoctorId = doctorId;
            StoryId = storyId;
        }
    }
}
