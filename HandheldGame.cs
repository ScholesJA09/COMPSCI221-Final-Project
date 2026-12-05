using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace COMPSCI221_Final_Project
{
    public class HandheldGame : GameRating<double>
    {
        public HandheldGame(string title, string developer, string publisher, int releaseYear, string genre, string platform, int averagePlaytime, double rating) : base(title, developer, publisher, releaseYear, genre, platform, averagePlaytime, rating) { }
    }
}
