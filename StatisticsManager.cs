using System;

namespace BlackJackLib;

public class StatisticsManager
{
	private int _gamesPlayed;
	private int _wins;
	private int _losses;
	private const string StatsFile = "playerStats.txt";

    public int GamesPlayed => _gamesPlayed;
    public int Wins => _wins;
    public int Losses => _losses;




    public StatisticsManager()
	{
	}

	public void UpdateStatistics(string result)
	{
        // to update the counters based on the results of the latest round
        _gamesPlayed++;
        if (result.ToLower() == "win")
        {
            _wins++;
        }
        else if (result.ToLower() == "loss")
        {
            _losses++;
            // Persist data immediately after update as shown in sequence diagram
            SaveStatistics();
        }

    }



    public void LoadStatistics() 
	{
        try
        {
            if (File.Exists(StatsFile))
            {
                string content = File.ReadAllText(StatsFile);
                string[] parts = content.Split(',');

                if (parts.Length == 3)
                {
                    _gamesPlayed = int.Parse(parts);
                    _wins = int.Parse(parts[9]);
                    _losses = int.Parse(parts[10]);
                }
            }
        }
        catch (Exception ex)
        {
            // try-catch to prevent app crash if file becomes corrupted 
            _gamesPlayed = 0;
            _wins = 0;
            _losses = 0;
        }
    }

	}

    // calculting the rate of winning in percentage
	public double CalculateWinRate() 
	{
        if (_gamesPlayed == 0) return 0.0;
        return (double)_wins / _gamesPlayed * 100;

    }

    public void SaveStatistics()
    {
        try
        {
            // Writing data into a text file format 
            string data = $"{_gamesPlayed},{_wins},{_losses}";
            File.WriteAllText(StatsFile, data);
        }
        catch (Exception ex)
        {
            // Ithis would use DisplayAlert to inform the user 
            Console.WriteLine($"Error saving statistics: {ex.Message}");
        }
    }

}
