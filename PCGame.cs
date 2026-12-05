using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace COMPSCI221_Final_Project
{
    public class PCGame : GameRating<int>
    {
        public PCGame(string title, string developer, string publisher, int releaseYear, string genre, string platform, int averagePlaytime, int rating) : base(title, developer, publisher, releaseYear, genre, platform, averagePlaytime, rating) { }
    }
}
