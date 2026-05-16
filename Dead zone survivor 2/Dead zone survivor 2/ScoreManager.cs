using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Dead_zone_survivor_2
{
    public class ScoreEntry
    {
        public int Score { get; set; }
        public int Level { get; set; }
        public DateTime Date { get; set; }
    }

    public static class ScoreManager
    {
        private static string filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "DeadZoneSurvivor", "scores.txt");

        public static void SaveScore(int score, int level)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(filePath));
                string entry = $"{score}|{level}|{DateTime.Now:yyyy-MM-dd HH:mm}";
                File.AppendAllText(filePath, entry + Environment.NewLine);
            }
            catch { }
        }

        public static List<ScoreEntry> GetTopScores(int count = 10)
        {
            var list = new List<ScoreEntry>();
            try
            {
                if (!File.Exists(filePath)) return list;
                var lines = File.ReadAllLines(filePath);
                foreach (var line in lines)
                {
                    var parts = line.Split('|');
                    if (parts.Length >= 3)
                    {
                        list.Add(new ScoreEntry
                        {
                            Score = int.Parse(parts[0]),
                            Level = int.Parse(parts[1]),
                            Date = DateTime.Parse(parts[2])
                        });
                    }
                }
            }
            catch { }

            return list.OrderByDescending(x => x.Score).Take(count).ToList();
        }
    }
}