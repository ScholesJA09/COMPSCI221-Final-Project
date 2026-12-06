using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Policy;

namespace COMPSCI221_Final_Project
{
    static class FinalProject
    {
        static int GetLineCount(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("File not found.", path);
            }
            int count = 0;
            using StreamReader reader = new StreamReader(path);
            while (!reader.EndOfStream)
            {
                reader.ReadLine();
                count++;
            }
            return count;
        }

        static VideoGame[] ReadVideoGamesFromFile(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("File not found.", path);
            }
            int lineCount = GetLineCount(path);
            VideoGame[] videoGames = new VideoGame[lineCount - 1];
            using StreamReader reader = new StreamReader(path);
            reader.ReadLine();
            for (int i = 0; i < videoGames.Length; i++)
            {
                string line = reader.ReadLine();
                string[] cols = line.Split(',');
                string gameType = cols[0];
                string title = cols[1];
                string developer = cols[2];
                string publisher = cols[3];
                int releaseYear = int.Parse(cols[4]);
                string genre = cols[5];
                string platform = cols[6];
                int averagePlaytime = int.Parse(cols[7]);

                //Go to appropriate subclass with correct rating variable
                switch (gameType)
                {
                    case "PC":
                        int pcRating = int.Parse(cols[8]);
                        videoGames[i] = new PCGame(title, developer, publisher, releaseYear, genre, platform, averagePlaytime, pcRating);
                        break;

                    case "Console":
                        int consoleRating = int.Parse(cols[8]);
                        videoGames[i] = new ConsoleGame(title, developer, publisher, releaseYear, genre, platform, averagePlaytime, consoleRating);
                        break;

                    case "Handheld":
                        double handheldRating = double.Parse(cols[8]);
                        videoGames[i] = new HandheldGame(title, developer, publisher, releaseYear, genre, platform, averagePlaytime, handheldRating);
                        break;
                    default:
                        throw new Exception($"Unknown game type: {gameType}");
                }
            }
            return videoGames;
        }

        static void PrintAll(List<VideoGame> videoGames)
        {
            videoGames.ForEach(game => Console.WriteLine(game));
        }

        static void PrintPC(List<VideoGame> videoGames)
        {
            videoGames.ForEach(game =>
            {
                if (game is PCGame)
                {
                    Console.WriteLine(game);
                }
            });
        }

        static void PrintConsole(List<VideoGame> videoGames)
        {
            videoGames.ForEach(game =>
            {
                if (game is ConsoleGame)
                {
                    Console.WriteLine(game);
                }
            });
        }

        static void PrintHandheld(List<VideoGame> videoGames)
        {
            videoGames.ForEach(game =>
            {
                if (game is HandheldGame)
                {
                    Console.WriteLine(game);
                }
            });
        }

        static void PrintDeveloper(List<VideoGame> videoGames)
        {
            Console.WriteLine("Available Developers: ");

            List<string> developers = new List<string>();

            foreach(VideoGame game in videoGames)
            {
                if(!developers.Contains(game.Developer))
                {
                    developers.Add(game.Developer);
                    Console.WriteLine(game.Developer);
                }
            }

            Console.WriteLine();
            Console.WriteLine("Enter developer name: ");
            string developer = Console.ReadLine();

            videoGames.ForEach(game =>
            {
                if(game.Developer == developer)
                {
                    Console.WriteLine(game);
                }
            });
        }

        static void SortRating(List<VideoGame> videoGames)
        {
            videoGames.Sort((game1, game2) =>
            {
                double rating1;
                double rating2;

                //Get game1 rating
                if (game1 is HandheldGame)
                {
                    rating1 = ((GameRating<double>)game1).Rating;
                }
                else
                {
                    rating1 = ((GameRating<int>)game1).Rating;
                }

                //Get game2 rating
                if (game2 is HandheldGame)
                {
                    rating2 = ((GameRating<double>)game2).Rating;
                }
                else
                {
                    rating2 = ((GameRating<int>)game2).Rating;
                }

                //Sort
                return rating2.CompareTo(rating1);
            });

            PrintAll(videoGames);
        }
        

        static void SortYear(List<VideoGame> videoGames)
        {
            videoGames.Sort((game1, game2) => game1.ReleaseYear.CompareTo(game2.ReleaseYear));

            PrintAll(videoGames);
        }

		static void SortTitle(List<VideoGame> videoGames) {
			videoGames.Sort((game1, game2) => game1.Title.CompareTo(game2.Title));
			PrintAll(videoGames);
		}

		static void PrintYear(List<VideoGame> videoGames) {
			Console.WriteLine("What year would you like?");
            int year = 0;
			try {
				year = int.Parse(Console.ReadLine());
			}
			catch (Exception e)
			{
				Console.WriteLine($"Please input an integer!\n");
                return;
			}
			videoGames.ForEach(game => {
				if (game.ReleaseYear >= year) {
					Console.WriteLine(game);
				}
			});
		}

		static void PrintGenre(List<VideoGame> videoGames) {
			Console.WriteLine("What genre would you like?");
			string genre = Console.ReadLine();
			videoGames.ForEach(game => {
				if (game.Genre == genre) {
					Console.WriteLine(game);
				}
			});
		}

		static void SaveVideoGameToFile(List<VideoGame> videoGames, string path)
        {
            using StreamWriter writer = new StreamWriter(path);

            writer.WriteLine("GameType,Title,Developer,Publisher,ReleaseYear,Genre,Platform,AveragePlaytime,Rating");

            foreach(VideoGame game in videoGames)
            {
                string gameType = "";
                string rating = "";

                //Determine gametype and rating to save
                if (game is PCGame)
                {
                    gameType = "PC";
                    rating = ((GameRating<int>)game).Rating.ToString();
                }
                else if (game is ConsoleGame)
                {
                    gameType = "Console";
                    rating = ((GameRating<int>)game).Rating.ToString();
                }
                else if (game is HandheldGame)
                {
                    gameType = "Handheld";
                    rating = ((GameRating<double>)game).Rating.ToString();
                }


                writer.WriteLine($"{gameType},{game.Title},{game.Developer},{game.Publisher},{game.ReleaseYear},{game.Genre},{game.Platform},{game.AveragePlaytime},{rating}");
            }
        }

        static void AddGame(List<VideoGame> videoGames, string path)
        {
            Console.WriteLine("Enter Game Type (PC, Console, Handheld):");
            string gameType = Console.ReadLine(); 

            if(gameType != "PC" && gameType != "Console" && gameType != "Handheld")
                {
                Console.WriteLine("Invalid game type\n");
                return;
            }

            Console.WriteLine("Enter Title:");
            string title = Console.ReadLine();

            if(string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Title cannot be empty\n");
                return;
            }

            Console.WriteLine("Enter Developer:");
            string developer = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(developer))
            {
                Console.WriteLine("Developer cannot be empty\n");
                return;
            }

            Console.WriteLine("Enter Publisher:");
            string publisher = Console.ReadLine();

            if(string.IsNullOrWhiteSpace(publisher))
            {
                Console.WriteLine("Publisher cannot be empty\n");
                return;
            }

            Console.WriteLine("Enter Release Year:");
            if(!int.TryParse(Console.ReadLine(), out int releaseYear))
            {
                Console.WriteLine("Invalid year");
            }

            if(releaseYear < 1958 || releaseYear > 2026) 
            {
                Console.WriteLine("Release year must be between 1958 and 2026");
                return;
            }

            Console.WriteLine("Enter Genre:");
            string genre = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(genre))
            {
                Console.WriteLine("Genre cannot be empty\n");
                return;
            }

            Console.WriteLine("Enter Platform:");
            string platform = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(platform))
            {
                Console.WriteLine("Platform cannot be empty\n");
                return;
            }

            Console.WriteLine("Enter Average Playtime (hours):");
            if(!int.TryParse(Console.ReadLine(), out int averagePlaytime))
            {
                Console.WriteLine("Invalid playtime");
            }

            if(averagePlaytime < 0)
            {
                Console.WriteLine("Playtime must be longer than 0 hours");
            }

            Console.WriteLine("Enter Rating(0 - 100 for PC & Console, 0.0 - 5.0  for Handheld):");
            if(!double.TryParse(Console.ReadLine(), out double rating)) {
                Console.WriteLine("Invalid rating");
            }

            if(rating < 0 || rating > 100)
            {
                Console.WriteLine("Rating must at least be between 0 and 100");
                return;
            }

            VideoGame newGame = null;

            //Determine gametype and rating to add

            if (gameType == "PC")
            {
                newGame = new PCGame(title, developer, publisher, releaseYear, genre, platform, averagePlaytime, (int)rating);
            }

            else if (gameType == "Console")
            {
                newGame = new ConsoleGame(title, developer, publisher, releaseYear, genre, platform, averagePlaytime, (int)rating);
            }

            else if (gameType == "Handheld")
            {
                newGame = new HandheldGame(title, developer, publisher, releaseYear, genre, platform, averagePlaytime, rating);
            }

            videoGames.Add(newGame);
            SaveVideoGameToFile(videoGames, path);
            Console.WriteLine("Game succesffully added!\n");
        }

        static void RemoveGame(List<VideoGame> videoGames, string path)
        {
            if(videoGames.Count == 0)
            {
                Console.WriteLine("There are no games to remove.\n");
                return;
            }

            Console.WriteLine("Select a game to remove:\n");

            for(int i = 0; i < videoGames.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {videoGames[i].Title}");
            }

            Console.WriteLine("\nEnter the number of the game to remove:");

            if(!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input.\n");
                return;
            }

            VideoGame removedGame = videoGames[choice - 1];
            videoGames.RemoveAt(choice - 1);
            SaveVideoGameToFile(videoGames, path);
            Console.WriteLine($"\n{removedGame.Title} was succesfully removed\n");
        }

		static void GenerateGames(List<VideoGame> videoGames) {
			if (videoGames.Count < 5) {
				Console.WriteLine("Not enough games! Please have at least 5 in the list!\n");
				return;
			}
			Random rand = new Random();
			int[] list = { -1, -1, -1, -1, -1 };
			int rand_num = 0;
			for (int i = 0; i < 5; i++) {
				rand_num = rand.Next(0, videoGames.Count);
				while (list.Contains(rand_num)) {
					rand_num = rand.Next(0, videoGames.Count);
				}
				list[i] = rand_num;
				Console.WriteLine(videoGames[rand_num]);
			}
		}

		static void Main()
        {
            string path = "Video_Game_Collection.csv";
            List<VideoGame> videoGames = new List<VideoGame>(ReadVideoGamesFromFile(path));
            int input = 0;

            Console.WriteLine("Welcome to our video game collection!\n");

            while (input != (int)Input.Quit) //Loop until user inputs to quit
            {
                //Listing out commands
                Console.WriteLine("Enter the corresponding number to execute the following command:");
                Console.WriteLine("(1) Print out all video games");
                Console.WriteLine("(2) Print out all PC video games");
                Console.WriteLine("(3) Print out all console video games");
                Console.WriteLine("(4) Print out all handheld video games");
                Console.WriteLine("(5) Print out all video games given developer");
                Console.WriteLine("(6) Sort all video games by rating");
                Console.WriteLine("(7) Sort all video games by release year");
                Console.WriteLine("(8) Sort all video games by title");
                Console.WriteLine("(9) Print out all video games released on or after given year");
                Console.WriteLine("(10) Print out all video games given genre");
                Console.WriteLine("(11) Add a new game");
                Console.WriteLine("(12) Remove a game");
				Console.WriteLine("(13) Generate a random list of 5 games");
				Console.WriteLine("(14) Quit");
                Console.WriteLine();

                try
                {
                    input = int.Parse(Console.ReadLine());
                }
                catch (Exception e) //Parse failed
                {
                    Console.WriteLine($"[Error]: {e.Message}");
                }

                switch (input)
                {
                    case (int)Input.PrintAll: //Command 1
                        PrintAll(videoGames);
                        break;
                    case (int)Input.PrintPC: //Command 2
                        PrintPC(videoGames);
                        break;
                    case (int)Input.PrintConsole: //Command 3
                        PrintConsole(videoGames);
                        break;
                    case (int)Input.PrintHandheld: //Command 4
                        PrintHandheld(videoGames);
                        break;
                    case (int)Input.PrintDeveloper: //Command 5
                        PrintDeveloper(videoGames);
                        break;
                    case (int)Input.SortRating: //Command 6
                        SortRating(videoGames);
                        break;
                    case (int)Input.SortYear: //Command 7
                        SortYear(videoGames);
                        break;
                    case (int)Input.SortTitle: //Command 8
                        SortTitle(videoGames);
                        break;
                    case (int)Input.PrintYear: //Command 9
                        PrintYear(videoGames);
                        break;
                    case (int)Input.PrintGenre: //Command 10
                        PrintGenre(videoGames);
                        break;
                    case (int)Input.AddGame: //Command 11
                        AddGame(videoGames, path);
                        break;
                    case (int)Input.RemoveGame: //Command 12
                        RemoveGame(videoGames, path);
                        break;
                    case (int)Input.GenerateGames: //Command 13
                        GenerateGames(videoGames);
                        break;
                    case (int)Input.Quit: //Command 14
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Must be 1-11!\n"); //Input out of range
                        break;
                }
            }
        }
    }
}