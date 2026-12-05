namespace COMPSCI221_Final_Project
{
    public abstract class VideoGame
    {
        private string title;
        private string developer;
        private string publisher;
        private int releaseYear;
        private string genre;
        private string platform;
        private int averagePlaytime;

        public VideoGame(string title, string developer, string publisher, int releaseYear, string genre, string platform, int averagePlaytime)
        {
            Title = title;
            Developer = developer;
            Publisher = publisher;
            ReleaseYear = releaseYear;
            Genre = genre;
            Platform = platform;
            AveragePlaytime = averagePlaytime;
        }

        public override string ToString()
        {
            return $"Title: {Title}\n" +
           $"Developer: {Developer}\n" +
           $"Publisher: {Publisher}\n" +
           $"Release Year: {ReleaseYear}\n" +
           $"Genre: {Genre}\n" +
           $"Platform: {Platform}\n" +
           $"Average Playtime: {AveragePlaytime} hours\n";
        }

        public string Title
        {
            get => title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new System.Exception("Title cannot be empty.");
                }
                title = value;
            }
        }

        public string Developer
        {
            get => developer;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new System.Exception("Developer cannot be empty.");
                }
                developer = value;
            }
        }

        public string Publisher
        {
            get => publisher;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new System.Exception("Publisher cannot be empty.");
                }
                publisher = value;
            }
        }

        public int ReleaseYear
        {
            get => releaseYear;
            set
            {
                if (value < 1958 || value > 2026)
                {
                    throw new System.Exception("Release year must be 1958-2026.");
                }
                releaseYear = value;
            }
        }

        public string Genre
        {
            get => genre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new System.Exception("Genre cannot be empty.");
                }
                genre = value;
            }
        }

        public string Platform
        {
            get => platform;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new System.Exception("Platform cannot be empty.");
                }
                platform = value;
            }
        }

        public int AveragePlaytime
        {
            get => averagePlaytime;
            set
            {
                if (value < 0)
                {
                    throw new System.Exception("Average playtime must be positive.");
                }
                averagePlaytime = value;
            }
        }
    }
}