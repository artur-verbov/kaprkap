using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;

namespace kaprkap
{
    public static class DatabaseService
    {
        private static string dbFile = "tournament.db";
        private static string connectionString = $"Data Source={dbFile}";

        public static void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Teams (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        TotalScore INTEGER DEFAULT 0
                    );
                    
                    CREATE TABLE IF NOT EXISTS Tournaments (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Winner TEXT,
                        StartDate DATETIME DEFAULT CURRENT_TIMESTAMP
                    );

                    CREATE TABLE IF NOT EXISTS MatchHistory (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        TournamentId INTEGER,
                        Team1 TEXT NOT NULL,
                        Team2 TEXT NOT NULL,
                        Score1 INTEGER NOT NULL,
                        Score2 INTEGER NOT NULL,
                        Winner TEXT NOT NULL,
                        MatchDate DATETIME DEFAULT CURRENT_TIMESTAMP,
                        FOREIGN KEY(TournamentId) REFERENCES Tournaments(Id)
                    );
                ";
                command.ExecuteNonQuery();

                // Ensure TournamentId column exists (for upgrades)
                try
                {
                    var alterCmd = connection.CreateCommand();
                    alterCmd.CommandText = "ALTER TABLE MatchHistory ADD COLUMN TournamentId INTEGER DEFAULT NULL;";
                    alterCmd.ExecuteNonQuery();
                }
                catch { /* Column might already exist */ }

                // Ensure TotalScore column exists (for upgrades)
                try
                {
                    var alterCmd = connection.CreateCommand();
                    alterCmd.CommandText = "ALTER TABLE Teams ADD COLUMN TotalScore INTEGER DEFAULT 0;";
                    alterCmd.ExecuteNonQuery();
                }
                catch { /* Column might already exist */ }

                // Check if table is empty
                var countCmd = connection.CreateCommand();
                countCmd.CommandText = "SELECT COUNT(*) FROM Teams";
                var count = (long)countCmd.ExecuteScalar();

                if (count == 0)
                {
                    // Insert default teams
                    var defaultTeams = new List<string> {
                        "1A", "1B", "1C", "1D", "1E", "2A", "2B", "2C", "2D", "2E",
                        "3A", "3B", "3C", "3D", "3E", "4A", "4B", "4C", "4D", "4E"
                    };

                    using (var transaction = connection.BeginTransaction())
                    {
                        foreach (var team in defaultTeams)
                        {
                            var insertCmd = connection.CreateCommand();
                            insertCmd.Transaction = transaction;
                            insertCmd.CommandText = "INSERT INTO Teams (Name, TotalScore) VALUES ($name, 0)";
                            insertCmd.Parameters.AddWithValue("$name", team);
                            insertCmd.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                }
            }
        }

        public static void ResetScores()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "UPDATE Teams SET TotalScore = 0;";
                command.ExecuteNonQuery();
            }
        }

        public static int CreateTournament()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO Tournaments (Winner) VALUES (NULL); SELECT last_insert_rowid();";
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public static void UpdateTournamentWinner(int tournamentId, string winner)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "UPDATE Tournaments SET Winner = $w WHERE Id = $id";
                command.Parameters.AddWithValue("$w", winner);
                command.Parameters.AddWithValue("$id", tournamentId);
                command.ExecuteNonQuery();
            }
        }

        public static void AddMatchRecord(int tournamentId, string team1, string team2, int score1, int score2, string winner)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO MatchHistory (TournamentId, Team1, Team2, Score1, Score2, Winner) VALUES ($tid, $t1, $t2, $s1, $s2, $w)";
                command.Parameters.AddWithValue("$tid", tournamentId);
                command.Parameters.AddWithValue("$t1", team1);
                command.Parameters.AddWithValue("$t2", team2);
                command.Parameters.AddWithValue("$s1", score1);
                command.Parameters.AddWithValue("$s2", score2);
                command.Parameters.AddWithValue("$w", winner);
                command.ExecuteNonQuery();
            }
        }

        public static List<string[]> GetTournaments()
        {
            var list = new List<string[]>();
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, Winner, StartDate FROM Tournaments ORDER BY StartDate DESC";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string id = reader.GetInt32(0).ToString();
                        string winner = reader.IsDBNull(1) ? "In Progress" : reader.GetString(1);
                        string date = reader.GetString(2);
                        list.Add(new string[] { id, winner, date });
                    }
                }
            }
            return list;
        }

        public static List<string[]> GetMatchesForTournament(int tournamentId)
        {
            var history = new List<string[]>();
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Team1, Team2, Score1, Score2, Winner, MatchDate FROM MatchHistory WHERE TournamentId = $tid ORDER BY MatchDate DESC";
                command.Parameters.AddWithValue("$tid", tournamentId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        history.Add(new string[] {
                            reader.GetString(0), // Team1
                            reader.GetString(1), // Team2
                            reader.GetInt32(2).ToString(), // Score1
                            reader.GetInt32(3).ToString(), // Score2
                            reader.GetString(4), // Winner
                            reader.GetString(5)  // Date
                        });
                    }
                }
            }
            return history;
        }

        public static void UpdateScore(string teamName, int pointsFor, int pointsAgainst)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "UPDATE Teams SET TotalScore = TotalScore + ($for - $against) WHERE Name = $name";
                command.Parameters.AddWithValue("$for", pointsFor);
                command.Parameters.AddWithValue("$against", pointsAgainst);
                command.Parameters.AddWithValue("$name", teamName);
                command.ExecuteNonQuery();
            }
        }

        public static int GetScore(string teamName)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT TotalScore FROM Teams WHERE Name = $name";
                command.Parameters.AddWithValue("$name", teamName);
                var result = command.ExecuteScalar();
                return result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
        }

        public static List<string> GetTeams()
        {
            var teams = new List<string>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = "SELECT Name FROM Teams";

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        teams.Add(reader.GetString(0));
                    }
                }
            }

            return teams;
        }
    }
}
