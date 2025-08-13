using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5bW257238
{
    internal class Episode
    {
        public string StoryId { get; }
        public int Season {  get; }
        public int SeasonYear { get; }
        public string Title { get; }

        public Episode(string storyId, int season, int seasonYear, string title)
        {
            StoryId = storyId;
            Season = season;
            SeasonYear = seasonYear;
            Title = title;
        }
    }
}
