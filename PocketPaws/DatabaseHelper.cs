
using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace PocketPaws
{
    public class DatabaseHelper
    {
        public string DatabasePath { get; }

        public DatabaseHelper()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "PocketPaws");

            Directory.CreateDirectory(folder);
            DatabasePath = Path.Combine(folder, "PocketPaws.db");

            using var connection = OpenConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Pets (
                    Id INTEGER PRIMARY KEY,
                    Name TEXT NOT NULL,
                    Species TEXT NOT NULL,
                    Fullness INTEGER,
                    Happiness INTEGER,
                    Energy INTEGER,
                    Hygiene INTEGER,
                    XP INTEGER,
                    Coins INTEGER,
                    Food INTEGER,
                    Bow INTEGER
                );";

            command.ExecuteNonQuery();
        }

        private SqliteConnection OpenConnection()
        {
            var connection = new SqliteConnection(
                new SqliteConnectionStringBuilder
                {
                    DataSource = DatabasePath
                }.ToString());

            connection.Open();
            return connection;
        }

        public void SavePet(Pet pet, int coins, int food, bool bow)
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                INSERT OR REPLACE INTO Pets
                VALUES (1, $name, $species, $fullness,
                $happiness, $energy, $hygiene, $xp,
                $coins, $food, $bow);";

            command.Parameters.AddWithValue("$name", pet.Name);
            command.Parameters.AddWithValue("$species", pet.Species);
            command.Parameters.AddWithValue("$fullness", pet.Fullness);
            command.Parameters.AddWithValue("$happiness", pet.Happiness);
            command.Parameters.AddWithValue("$energy", pet.Energy);
            command.Parameters.AddWithValue("$hygiene", pet.Hygiene);
            command.Parameters.AddWithValue("$xp", pet.XP);
            command.Parameters.AddWithValue("$coins", coins);
            command.Parameters.AddWithValue("$food", food);
            command.Parameters.AddWithValue("$bow", bow ? 1 : 0);

            command.ExecuteNonQuery();
        }

        public Pet? LoadPet(out int coins, out int food, out bool bow)
        {
            coins = 250;
            food = 5;
            bow = false;

            using var connection = OpenConnection();
            using var command = connection.CreateCommand();

            command.CommandText = "SELECT * FROM Pets WHERE Id = 1";

            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return null;

            string name = reader.GetString(1);
            string species = reader.GetString(2);

            Pet pet = species switch
            {
                "Cat" => new Cat(name),
                "Dog" => new Dog(name),
                _ => new Bunny(name)
            };

            pet.RestoreStats(
                reader.GetInt32(3),
                reader.GetInt32(4),
                reader.GetInt32(5),
                reader.GetInt32(6),
                reader.GetInt32(7));

            coins = reader.GetInt32(8);
            food = reader.GetInt32(9);
            bow = reader.GetInt32(10) == 1;

            return pet;
        }
    }
}
