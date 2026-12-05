using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace COMPSCI221_Final_Project
{
    public abstract class GameRating<TRating> : VideoGame
    {
        private TRating rating;

        public GameRating(string title, string developer, string publisher, int releaseYear, string genre, string platform, int averagePlaytime, TRating rating) : base(title, developer, publisher, releaseYear, genre, platform, averagePlaytime)
        {
            Rating = rating;
        }

        public override string ToString()
        {
            return $"Title: {Title}\n" +
                   $"Developer: {Developer}\n" +
                   $"Publisher: {Publisher}\n" +
                   $"Release Year: {ReleaseYear}\n" +
                   $"Genre: {Genre}\n" +
                   $"Platform: {Platform}\n" +
                   $"Average Playtime: {AveragePlaytime} hours\n" +
                   $"Rating: {Rating}\n";
        }

        public TRating Rating
        {
            get => rating;
            set
            {
                rating = value;
            }
        }
    }
}
