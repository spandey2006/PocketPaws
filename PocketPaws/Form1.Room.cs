
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PocketPaws
{
    public partial class Form1
    {
        private Color roomWallpaper = Color.MistyRose;
        private Color roomCurtain = Color.LightPink;
        private Color roomSofa = Color.Thistle;
        private Color roomHouse = Color.BurlyWood;

        private string roomRug = "Heart";
        private string roomSofaStyle = "Rounded";

        private bool roomPlant = true;
        private bool roomArt = true;
        private bool roomToys = true;
        private bool roomNight;

        private void ResetRoomDecor()
        {
            roomWallpaper = Color.MistyRose;
            roomCurtain = Color.LightPink;
            roomSofa = Color.Thistle;
            roomHouse = Color.BurlyWood;

            roomRug = "Heart";
            roomSofaStyle = "Rounded";

            roomPlant = true;
            roomArt = true;
            roomToys = true;
            roomNight = false;
        }

        private void InitializeRoomDecor()
        {
            Button button = new Button
            {
                Name = "btnRoomDecor",
                Text = "Room Decor",
                Location = new Point(10, 580),
                Size = new Size(180, 48),
                BackColor = pink,
                ForeColor = textColor,
                Font = new Font(
                    "Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            button.Click += (s, e) => ShowRoomDecor();

            pnlSidebar.Controls.Add(button);

            LoadLegacyRoom();
        }

        private void LoadLegacyRoom()
        {
            using var connection = OpenPetsDatabase();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT COUNT(*) FROM sqlite_master
                WHERE type = 'table' AND name = 'RoomDecor';";

            if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                return;

            command.CommandText = @"
                SELECT Wallpaper, Curtain, Sofa, House,
                Rug, SofaStyle, Plant, Art, Toys, Night,
                Accessory
                FROM RoomDecor WHERE Id = 1;";

            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return;

            roomWallpaper = Color.FromArgb(reader.GetInt32(0));
            roomCurtain = Color.FromArgb(reader.GetInt32(1));
            roomSofa = Color.FromArgb(reader.GetInt32(2));
            roomHouse = Color.FromArgb(reader.GetInt32(3));

            roomRug = reader.GetString(4);
            roomSofaStyle = reader.GetString(5);

            roomPlant = reader.GetInt32(6) == 1;
            roomArt = reader.GetInt32(7) == 1;
            roomToys = reader.GetInt32(8) == 1;
            roomNight = reader.GetInt32(9) == 1;

            accessory = reader.GetString(10);
        }

        private RoomView CreateRoom()
        {
            return new RoomView
            {
                Wallpaper = roomWallpaper,
                Curtain = roomCurtain,
                SofaColor = roomSofa,
                HouseColor = roomHouse,
                RugShape = roomRug,
                SofaStyle = roomSofaStyle,
                ShowPlant = roomPlant,
                ShowArt = roomArt,
                ShowToys = roomToys,
                NightMode = roomNight
            };
        }

        private void ShowRoomDecor()
        {
            if (!HasPet())
                return;

            ClearPage("Room Decor");

            AddLabel(
                $"{pet!.Name}'s Dream Home",
                30, 5, 800, 45, 22);

            RoomView room = CreateRoom();

            room.Location = new Point(30, 55);
            room.Size = new Size(800, 350);

            pnlMain.Controls.Add(room);

            PetView preview = new PetView
            {
                Species = pet.Species,
                Accessory = accessory,
                Location = new Point(300, 135),
                Size = new Size(200, 205),
                BackColor = Color.Transparent
            };

            room.Controls.Add(preview);

            preview.Click += (s, e) =>
                preview.Celebrate();

            void RefreshRoom()
            {
                room.Wallpaper = roomWallpaper;
                room.Curtain = roomCurtain;
                room.SofaColor = roomSofa;
                room.HouseColor = roomHouse;
                room.RugShape = roomRug;
                room.SofaStyle = roomSofaStyle;
                room.ShowPlant = roomPlant;
                room.ShowArt = roomArt;
                room.ShowToys = roomToys;
                room.NightMode = roomNight;

                room.Invalidate(true);

                SaveGame();
            }

            Color[] colors =
            {
                Color.LightPink,
                Color.Thistle,
                Color.PaleGreen,
                Color.LightBlue,
                Color.FloralWhite
            };

            string[] names =
            {
                "Pink", "Lavender", "Green", "Blue", "Cream"
            };

            AddColorOptions(
                "Wallpaper", 30, 420,
                colors, names, color =>
                {
                    roomWallpaper = color;
                    RefreshRoom();
                });

            AddColorOptions(
                "Curtains", 440, 420,
                colors, names, color =>
                {
                    roomCurtain = color;
                    RefreshRoom();
                });

            AddColorOptions(
                "Sofa Color", 30, 495,
                colors, names, color =>
                {
                    roomSofa = color;
                    RefreshRoom();
                });

            AddColorOptions(
                "Pet House", 440, 495,
                colors, names, color =>
                {
                    roomHouse = color;
                    RefreshRoom();
                });

            AddLabel(
                "Rug Shape", 30, 565, 380, 25, 12);

            string[] rugs =
            {
                "Heart", "Round", "Cloud", "Rectangle"
            };

            for (int i = 0; i < rugs.Length; i++)
            {
                string shape = rugs[i];

                AddButton(
                    shape,
                    30 + i * 95,
                    595, 90, 35, () =>
                    {
                        roomRug = shape;
                        RefreshRoom();
                    });
            }

            AddLabel(
                "Sofa Style", 440, 565, 380, 25, 12);

            string[] sofas =
            {
                "Classic", "Rounded", "Armchair"
            };

            for (int i = 0; i < sofas.Length; i++)
            {
                string style = sofas[i];

                AddButton(
                    style,
                    440 + i * 125,
                    595, 120, 35, () =>
                    {
                        roomSofaStyle = style;
                        RefreshRoom();
                    });
            }

            AddToggle(
                "Plant", 40, 655,
                roomPlant, value =>
                {
                    roomPlant = value;
                    RefreshRoom();
                });

            AddToggle(
                "Wall Art", 200, 655,
                roomArt, value =>
                {
                    roomArt = value;
                    RefreshRoom();
                });

            AddToggle(
                "Toys", 370, 655,
                roomToys, value =>
                {
                    roomToys = value;
                    RefreshRoom();
                });

            AddToggle(
                "Night Mode", 540, 655,
                roomNight, value =>
                {
                    roomNight = value;
                    RefreshRoom();
                });

            AddButton(
                "Save My Dream Home",
                280, 700, 300, 45, () =>
                {
                    SaveGame();

                    MessageBox.Show(
                        $"{pet.Name}'s dream home is saved!");
                });

            AddButton(
                "Back to My Pet",
                280, 760, 300, 45,
                ShowHome);
        }

        private void AddColorOptions(
            string title, int x, int y,
            Color[] colors, string[] names,
            Action<Color> action)
        {
            AddLabel(title, x, y, 380, 25, 12);

            for (int i = 0; i < colors.Length; i++)
            {
                Color selected = colors[i];

                Button button = AddButton(
                    names[i],
                    x + i * 77,
                    y + 28,
                    72, 35,
                    () => action(selected));

                button.BackColor = selected;

                button.Font = new Font("Segoe UI", 8);

                button.FlatAppearance.MouseOverBackColor =
                    ControlPaint.Light(selected);
            }
        }

        private void AddToggle(
            string title, int x, int y,
            bool initialValue, Action<bool> action)
        {
            CheckBox check = new CheckBox
            {
                Text = title,
                Location = new Point(x, y),
                Size = new Size(150, 30),
                Checked = initialValue,
                ForeColor = textColor,
                Font = new Font("Segoe UI", 11)
            };

            check.CheckedChanged += (s, e) =>
                action(check.Checked);

            pnlMain.Controls.Add(check);
        }
    }
}
