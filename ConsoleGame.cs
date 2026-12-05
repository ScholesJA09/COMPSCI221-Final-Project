using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace COMPSCI221_Final_Project
{
    public class ConsoleGame : GameRating<int>
    {
        public ConsoleGame(string title, string developer, string publisher, int releaseYear, string genre, string console, int averagePlaytime, int rating) : base(title, developer, publisher, releaseYear, genre, console, averagePlaytime, rating) { }
    }
}
