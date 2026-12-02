
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace PocketPaws
{
    public partial class Form1
    {
        private int activePetId;

        private SqliteConnection OpenPetsDatabase()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "PocketPaws");

            Directory.CreateDirectory(folder);

            var connection = new SqliteConnection(
                new SqliteConnectionStringBuilder
                {
                    DataSource = Path.Combine(
                        folder, "PocketPaws.db")
                }.ToString());

            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS PetCollection (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Species TEXT NOT NULL,
                    Fullness INTEGER,
                    Happiness INTEGER,
                    Energy INTEGER,
                    Hygiene INTEGER,
                    XP INTEGER,
                    Accessory TEXT,
                    Wallpaper INTEGER,
                    Curtain INTEGER,
                    Sofa INTEGER,
                    House INTEGER,
                    Rug TEXT,
                    SofaStyle TEXT,
                    Plant INTEGER,
                    Art INTEGER,
                    Toys INTEGER,
                    Night INTEGER
                );

                CREATE TABLE IF NOT EXISTS PetSelection (
                    Id INTEGER PRIMARY KEY,
                    ActivePetId INTEGER
                );";

            command.ExecuteNonQuery();

            return connection;
        }

        private void InitializeMyPets()
        {
            Button button = new Button
            {
                Name = "btnMyPets",
                Text = "My Pets",
                Location = new Point(10, 640),
                Size = new Size(180, 48),
                BackColor = pink,
                ForeColor = textColor,
                Font = new Font(
                    "Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            button.Click += (s, e) => ShowMyPets();

            pnlSidebar.Controls.Add(button);

            int savedId = 0;

            using (var connection = OpenPetsDatabase())
            using (var command = connection.CreateCommand())
            {
                command.CommandText =
                    "SELECT ActivePetId FROM PetSelection WHERE Id = 1";

                object? result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                    savedId = Convert.ToInt32(result);
            }

            if (savedId > 0 && LoadCollectionPet(savedId))
                return;

            activePetId = 0;

            if (pet != null)
                SaveCollectionPet();
        }

        private void SaveCollectionPet()
        {
            if (pet == null)
                return;

            using var connection = OpenPetsDatabase();
            using var transaction = connection.BeginTransaction();
            using var command = connection.CreateCommand();

            command.Transaction = transaction;

            if (activePetId == 0)
            {
                command.CommandText = @"
                    INSERT INTO PetCollection
                    (
                        Name, Species, Fullness,
                        Happiness, Energy, Hygiene,
                        XP, Accessory, Wallpaper,
                        Curtain, Sofa, House,
                        Rug, SofaStyle, Plant,
                        Art, Toys, Night
                    )
                    VALUES
                    (
                        $name, $species, $fullness,
                        $happiness, $energy, $hygiene,
                        $xp, $accessory, $wallpaper,
                        $curtain, $sofa, $house,
                        $rug, $style, $plant,
                        $art, $toys, $night
                    );";
            }
            else
            {
                command.CommandText = @"
                    UPDATE PetCollection SET
                        Name = $name,
                        Species = $species,
                        Fullness = $fullness,
                        Happiness = $happiness,
                        Energy = $energy,
                        Hygiene = $hygiene,
                        XP = $xp,
                        Accessory = $accessory,
                        Wallpaper = $wallpaper,
                        Curtain = $curtain,
                        Sofa = $sofa,
                        House = $house,
                        Rug = $rug,
                        SofaStyle = $style,
                        Plant = $plant,
                        Art = $art,
                        Toys = $toys,
                        Night = $night
                    WHERE Id = $id;";

                command.Parameters.AddWithValue(
                    "$id", activePetId);
            }

            command.Parameters.AddWithValue("$name", pet.Name);
            command.Parameters.AddWithValue("$species", pet.Species);
            command.Parameters.AddWithValue("$fullness", pet.Fullness);
            command.Parameters.AddWithValue("$happiness", pet.Happiness);
            command.Parameters.AddWithValue("$energy", pet.Energy);
            command.Parameters.AddWithValue("$hygiene", pet.Hygiene);
            command.Parameters.AddWithValue("$xp", pet.XP);
            command.Parameters.AddWithValue("$accessory", accessory);

            command.Parameters.AddWithValue(
                "$wallpaper", roomWallpaper.ToArgb());

            command.Parameters.AddWithValue(
                "$curtain", roomCurtain.ToArgb());

            command.Parameters.AddWithValue(
                "$sofa", roomSofa.ToArgb());

            command.Parameters.AddWithValue(
                "$house", roomHouse.ToArgb());

            command.Parameters.AddWithValue("$rug", roomRug);
            command.Parameters.AddWithValue("$style", roomSofaStyle);
            command.Parameters.AddWithValue("$plant", roomPlant ? 1 : 0);
            command.Parameters.AddWithValue("$art", roomArt ? 1 : 0);
            command.Parameters.AddWithValue("$toys", roomToys ? 1 : 0);
            command.Parameters.AddWithValue("$night", roomNight ? 1 : 0);

            command.ExecuteNonQuery();

            int savedId = activePetId;

            if (savedId == 0)
            {
                using var idCommand = connection.CreateCommand();

                idCommand.Transaction = transaction;
                idCommand.CommandText =
                    "SELECT last_insert_rowid();";

                savedId = Convert.ToInt32(
                    idCommand.ExecuteScalar());
            }

            using var selection = connection.CreateCommand();

            selection.Transaction = transaction;

            selection.CommandText = @"
                INSERT OR REPLACE INTO PetSelection
                (Id, ActivePetId)
                VALUES (1, $active);";

            selection.Parameters.AddWithValue("$active", savedId);
            selection.ExecuteNonQuery();

            transaction.Commit();

            activePetId = savedId;
        }

        private bool LoadCollectionPet(int id)
        {
            using var connection = OpenPetsDatabase();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT
                    Name, Species, Fullness,
                    Happiness, Energy, Hygiene,
                    XP, Accessory, Wallpaper,
                    Curtain, Sofa, House,
                    Rug, SofaStyle, Plant,
                    Art, Toys, Night
                FROM PetCollection
                WHERE Id = $id;";

            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return false;

            string name = reader.GetString(0);
            string species = reader.GetString(1);

            pet = species switch
            {
                "Cat" => new Cat(name),
                "Dog" => new Dog(name),
                _ => new Bunny(name)
            };

            pet.RestoreStats(
                reader.GetInt32(2),
                reader.GetInt32(3),
                reader.GetInt32(4),
                reader.GetInt32(5),
                reader.GetInt32(6));

            accessory = reader.GetString(7);

            roomWallpaper = Color.FromArgb(reader.GetInt32(8));
            roomCurtain = Color.FromArgb(reader.GetInt32(9));
            roomSofa = Color.FromArgb(reader.GetInt32(10));
            roomHouse = Color.FromArgb(reader.GetInt32(11));

            roomRug = reader.GetString(12);
            roomSofaStyle = reader.GetString(13);

            roomPlant = reader.GetInt32(14) == 1;
            roomArt = reader.GetInt32(15) == 1;
            roomToys = reader.GetInt32(16) == 1;
            roomNight = reader.GetInt32(17) == 1;

            activePetId = id;

            return true;
        }

        private int GetPetCount()
        {
            using var connection = OpenPetsDatabase();
            using var command = connection.CreateCommand();

            command.CommandText =
                "SELECT COUNT(*) FROM PetCollection;";

            return Convert.ToInt32(command.ExecuteScalar());
        }

        private void ShowMyPets()
        {
            SaveGame();

            ClearPage("My Pets");

            AddLabel(
                "My Little Family",
                30, 15, 800, 60, 24);

            AddLabel(
                $"Your family has {GetPetCount()} adorable pets!",
                30, 80, 800, 35, 13);

            AddButton(
                "Adopt Another Pet",
                280, 130, 300, 50,
                ShowNewPetAdoption);

            var pets = new List<
                (int Id, string Name, string Species,
                int XP, string Accessory)>();

            using (var connection = OpenPetsDatabase())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    SELECT Id, Name, Species, XP, Accessory
                    FROM PetCollection
                    ORDER BY Id;";

                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    pets.Add((
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        reader.GetInt32(3),
                        reader.GetString(4)));
                }
            }

            if (pets.Count == 0)
            {
                AddLabel(
                    "Your little family is waiting!",
                    30, 250, 800, 60, 18);

                return;
            }

            for (int i = 0; i < pets.Count; i++)
            {
                var item = pets[i];

                int x = 35 + (i % 3) * 270;
                int y = 210 + (i / 3) * 320;

                PetView view = AddPetView(
                    item.Species,
                    x, y, 250, 180, false);

                view.Accessory = item.Accessory;
                view.Click += (s, e) => view.Celebrate();

                AddLabel(
                    item.Name,
                    x, y + 180, 250, 35, 18);

                AddLabel(
                    $"{item.Species} | Level {1 + item.XP / 100}",
                    x, y + 215, 250, 30, 11);

                Button select = AddButton(
                    item.Id == activePetId
                        ? "Currently Selected"
                        : "Switch Pet",
                    x + 15, y + 250,
                    220, 40,
                    () => SwitchPet(item.Id));

                if (item.Id == activePetId)
                    select.BackColor = lavender;
            }

            int bottom =
                210 + ((pets.Count + 2) / 3) * 320;

            AddButton(
                "Rename Current Pet",
                280, bottom, 300, 45,
                RenameCurrentPet);
        }

        private void SwitchPet(int id)
        {
            SaveGame();

            if (LoadCollectionPet(id))
            {
                SaveGame();

                ShowPetRoom(
                    $"Welcome back, {pet!.Name}!");

                petView?.Celebrate();
            }
        }

        private void ShowNewPetAdoption()
        {
            if (pet != null && coins < 100)
            {
                MessageBox.Show(
                    "You need 100 coins to adopt another pet!");

                return;
            }

            ShowAdoption();
        }

        private void AdoptAdditionalPet(
            string species, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "Please enter your pet's name!");

                return;
            }

            if (pet != null)
            {
                if (coins < 100)
                {
                    MessageBox.Show("Not enough coins!");
                    return;
                }

                DialogResult answer = MessageBox.Show(
                    $"Adopt {name.Trim()} for 100 coins?",
                    "Adopt Pet",
                    MessageBoxButtons.YesNo);

                if (answer != DialogResult.Yes)
                    return;

                SaveGame();

                coins -= 100;
            }

            activePetId = 0;

            pet = species switch
            {
                "Cat" => new Cat(name.Trim()),
                "Dog" => new Dog(name.Trim()),
                _ => new Bunny(name.Trim())
            };

            accessory = "None";

            ResetRoomDecor();

            SaveGame();

            ShowPetRoom(
                $"Welcome to the family, {pet.Name}!");

            petView?.Celebrate();
        }

        private void RenameCurrentPet()
        {
            if (!HasPet())
                return;

            using Form dialog = new Form
            {
                Text = "Rename Your Pet",
                ClientSize = new Size(400, 200),
                BackColor = background,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label title = new Label
            {
                Text = "Choose a new name",
                Location = new Point(25, 20),
                Size = new Size(350, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = textColor,
                Font = new Font(
                    "Segoe UI", 16, FontStyle.Bold)
            };

            TextBox input = new TextBox
            {
                Text = pet!.Name,
                Location = new Point(50, 75),
                Size = new Size(300, 35),
                MaxLength = 20,
                Font = new Font("Segoe UI", 14)
            };

            Button save = new Button
            {
                Text = "Save Name",
                Location = new Point(100, 130),
                Size = new Size(200, 45),
                BackColor = pink,
                ForeColor = textColor,
                FlatStyle = FlatStyle.Flat
            };

            save.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(input.Text))
                {
                    MessageBox.Show("Please enter a name.");
                    return;
                }

                pet.Rename(input.Text);

                SaveGame();

                dialog.DialogResult = DialogResult.OK;
            };

            dialog.Controls.Add(title);
            dialog.Controls.Add(input);
            dialog.Controls.Add(save);

            dialog.AcceptButton = save;

            if (dialog.ShowDialog(this) == DialogResult.OK)
                ShowMyPets();
        }
    }
}
