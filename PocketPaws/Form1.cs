
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PocketPaws
{
    public partial class Form1 : Form
    {
        private readonly DatabaseHelper database;

        private Pet? pet;
        private PetView? petView;

        private int coins = 250;
        private int food = 5;
        private bool bow;
        private string accessory = "None";

        private readonly Color pink =
            Color.FromArgb(232, 180, 204);

        private readonly Color background =
            Color.FromArgb(255, 245, 248);

        private readonly Color textColor =
            Color.FromArgb(135, 81, 109);

        private readonly Color lavender =
            Color.FromArgb(229, 221, 245);

        private readonly Color cream =
            Color.FromArgb(255, 249, 238);

        private readonly Random random = new Random();

        public Form1()
        {
            InitializeComponent();

            database = new DatabaseHelper();

            pet = database.LoadPet(
                out coins, out food, out bow);

            accessory = bow ? "Bow" : "None";

            btnHome.Click += (s, e) => ShowHome();
            btnMyPet.Click += (s, e) => ShowHome();
            btnShop.Click += (s, e) => ShowShop();
            btnInventory.Click += (s, e) => ShowInventory();
            btnMiniGames.Click += (s, e) => ShowMiniGame();
            btnDressUp.Click += (s, e) => ShowDressUp();
            btnAchievements.Click += (s, e) => ShowAchievements();
            btnSettings.Click += (s, e) => ShowSettings();

            InitializeRoomDecor();
            InitializeMyPets();

            foreach (Control control in pnlSidebar.Controls)
            {
                if (control is Button button)
                {
                    button.FlatAppearance.BorderSize = 0;

                    button.FlatAppearance.MouseOverBackColor =
                        Color.FromArgb(220, 155, 190);
                }
            }

            pnlSidebar.AutoScroll = true;

            FormClosing += (s, e) => SaveGame();

            UpdateHeader();
            ShowHome();
        }

        private void SaveGame()
        {
            if (pet != null)
            {
                SaveCollectionPet();

                database.SavePet(
                    pet, coins, food, bow);
            }

            UpdateHeader();
        }

        private void UpdateHeader()
        {
            lblCoins.Text = $"Coins: {coins}";
            lblLevel.Text = $"Level {pet?.Level ?? 1}";
        }

        private void ClearPage(string title)
        {
            petView = null;

            while (pnlMain.Controls.Count > 0)
            {
                Control control = pnlMain.Controls[0];

                pnlMain.Controls.Remove(control);
                control.Dispose();
            }

            pnlMain.BackColor = background;
            pnlMain.AutoScroll = true;
            pnlMain.AutoScrollPosition = Point.Empty;

            lblPageTitle.Text = title;
        }

        private Label AddLabel(
            string text, int x, int y,
            int width, int height, float size = 12)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                Font = new Font(
                    "Segoe UI", size, FontStyle.Bold),
                ForeColor = textColor,
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlMain.Controls.Add(label);

            return label;
        }

        private Button AddButton(
            string text, int x, int y,
            int width, int height, Action action)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = pink,
                ForeColor = textColor,
                Font = new Font(
                    "Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderSize = 0;

            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(220, 155, 190);

            button.Click += (s, e) => action();

            pnlMain.Controls.Add(button);

            return button;
        }

        private PetView AddPetView(
            string species, int x, int y,
            int width, int height,
            bool showAccessory = true)
        {
            PetView view = new PetView
            {
                Species = species,
                Accessory = showAccessory
                    ? accessory : "None",
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = background
            };

            pnlMain.Controls.Add(view);

            return view;
        }

        private bool HasPet()
        {
            if (pet != null)
                return true;

            MessageBox.Show("Adopt a pet first!");

            ShowAdoption();

            return false;
        }

        private void ShowHome()
        {
            if (pet == null)
                ShowAdoption();
            else
                ShowPetRoom();
        }

        private void ShowAdoption()
        {
            ClearPage("Adoption Center");

            AddLabel(
                "Find your new best friend!",
                30, 25, 800, 60, 24);

            AddLabel(
                pet == null
                    ? "Your first pet is free!"
                    : "Adoption fee: 100 coins",
                30, 90, 800, 40, 14);

            PetView catView = AddPetView(
                "Cat", 70, 140, 210, 180, false);

            PetView dogView = AddPetView(
                "Dog", 325, 140, 210, 180, false);

            PetView bunnyView = AddPetView(
                "Bunny", 580, 140, 210, 180, false);

            catView.Click += (s, e) => catView.Celebrate();
            dogView.Click += (s, e) => dogView.Celebrate();
            bunnyView.Click += (s, e) => bunnyView.Celebrate();

            AddLabel("Kitten", 70, 320, 210, 35, 18);
            AddLabel("Puppy", 325, 320, 210, 35, 18);
            AddLabel("Bunny", 580, 320, 210, 35, 18);

            AddLabel(
                "Curious and playful",
                70, 355, 210, 30, 11);

            AddLabel(
                "Loyal and energetic",
                325, 355, 210, 30, 11);

            AddLabel(
                "Sweet and gentle",
                580, 355, 210, 30, 11);

            AddLabel(
                "Give your pet a name",
                280, 470, 300, 40, 14);

            TextBox nameBox = new TextBox
            {
                Location = new Point(280, 520),
                Size = new Size(300, 40),
                Font = new Font("Segoe UI", 16),
                MaxLength = 20,
                PlaceholderText = "Enter a cute name...",
                TextAlign = HorizontalAlignment.Center
            };

            pnlMain.Controls.Add(nameBox);

            AddButton(
                "Adopt Kitten",
                70, 400, 210, 45,
                () => AdoptAdditionalPet(
                    "Cat", nameBox.Text));

            AddButton(
                "Adopt Puppy",
                325, 400, 210, 45,
                () => AdoptAdditionalPet(
                    "Dog", nameBox.Text));

            AddButton(
                "Adopt Bunny",
                580, 400, 210, 45,
                () => AdoptAdditionalPet(
                    "Bunny", nameBox.Text));

            if (pet != null)
            {
                AddButton(
                    "Back to My Pets",
                    280, 600, 300, 45,
                    ShowMyPets);
            }
        }

        private void AddStat(
            string name, int value,
            int x, int y, Color color)
        {
            AddLabel(
                $"{name}: {value}%",
                x, y, 340, 30, 12);

            Panel track = new Panel
            {
                Location = new Point(x, y + 35),
                Size = new Size(340, 23),
                BackColor = Color.FromArgb(235, 225, 232)
            };

            Panel fill = new Panel
            {
                Location = Point.Empty,
                Size = new Size(
                    340 * Math.Clamp(value, 0, 100) / 100,
                    23),
                BackColor = color
            };

            track.Controls.Add(fill);
            pnlMain.Controls.Add(track);
        }

        private void ShowPetRoom(string message = "")
        {
            if (pet == null)
            {
                ShowAdoption();
                return;
            }

            ClearPage("My Pet");

            AddLabel(
                $"{pet.Name}'s Cozy Room",
                30, 10, 800, 50, 24);

            RoomView room = CreateRoom();

            room.Location = new Point(30, 65);
            room.Size = new Size(800, 280);

            pnlMain.Controls.Add(room);

            petView = new PetView
            {
                Species = pet.Species,
                Accessory = accessory,
                Location = new Point(300, 95),
                Size = new Size(200, 180),
                BackColor = Color.Transparent
            };

            room.Controls.Add(petView);

            petView.Click += (s, e) =>
                petView?.Celebrate();

            AddLabel(
                $"{pet.Name} | {pet.Species} | {pet.GetMood()}",
                30, 350, 800, 35, 16);

            AddLabel(
                $"Level {pet.Level}   |   XP: {pet.XP}   |   Food: {food}",
                30, 385, 800, 30, 12);

            AddStat(
                "Fullness", pet.Fullness, 55, 425,
                Color.FromArgb(235, 174, 135));

            AddStat(
                "Happiness", pet.Happiness, 465, 425,
                Color.FromArgb(232, 150, 190));

            AddStat(
                "Energy", pet.Energy, 55, 495,
                Color.FromArgb(178, 161, 220));

            AddStat(
                "Hygiene", pet.Hygiene, 465, 495,
                Color.FromArgb(145, 200, 180));

            AddButton(
                "Feed", 45, 575, 180, 45, () =>
                {
                    if (food <= 0)
                    {
                        MessageBox.Show(
                            "You are out of food!");

                        return;
                    }

                    if (pet.Fullness == 100)
                    {
                        MessageBox.Show(
                            $"{pet.Name} is already full!");

                        return;
                    }

                    food--;

                    string result = pet.Feed();

                    SaveGame();
                    ShowPetRoom(result);

                    petView?.Celebrate();
                });

            AddButton(
                "Play", 245, 575, 180, 45, () =>
                {
                    bool canPlay =
                        pet.Energy >= 15 &&
                        pet.Fullness >= 10;

                    string result = pet.Play();

                    if (canPlay)
                        coins += 5;

                    SaveGame();
                    ShowPetRoom(result);

                    if (canPlay)
                        petView?.Celebrate();
                });

            AddButton(
                "Bathe", 445, 575, 180, 45, () =>
                {
                    if (pet.Hygiene == 100)
                    {
                        MessageBox.Show(
                            $"{pet.Name} is already clean!");

                        return;
                    }

                    string result = pet.Bathe();

                    SaveGame();
                    ShowPetRoom(result);

                    petView?.Celebrate();
                });

            AddButton(
                "Sleep", 645, 575, 180, 45, () =>
                {
                    if (pet.Energy == 100)
                    {
                        MessageBox.Show(
                            $"{pet.Name} is already well rested!");

                        return;
                    }

                    string result = pet.Sleep();

                    SaveGame();
                    ShowPetRoom(result);

                    petView?.Celebrate();
                });

            AddLabel(
                string.IsNullOrEmpty(message)
                    ? $"Click {pet.Name} to give some love!"
                    : message,
                30, 630, 800, 40, 13);

            AddButton(
                "Switch Pet",
                110, 680, 300, 40,
                ShowMyPets);

            AddButton(
                "Decorate Room",
                450, 680, 300, 40,
                ShowRoomDecor);
        }

        private void ShowShop()
        {
            if (!HasPet())
                return;

            ClearPage("Pet Shop");

            AddLabel(
                "Welcome to the Pet Shop!",
                30, 25, 800, 60, 24);

            AddLabel(
                $"Available coins: {coins}",
                30, 90, 800, 40, 14);

            Label foodCard = AddLabel(
                "PET FOOD",
                100, 150, 280, 130, 25);

            foodCard.BackColor = cream;

            PetView bowPreview = AddPetView(
                pet!.Species,
                480, 130, 280, 160);

            bowPreview.Accessory = "Bow";

            AddLabel(
                "Pet Food",
                100, 290, 280, 45, 18);

            AddLabel(
                "Pink Bow",
                480, 290, 280, 45, 18);

            AddLabel(
                "5 servings - 25 coins",
                100, 340, 280, 40);

            AddLabel(
                bow ? "Already owned" : "50 coins",
                480, 340, 280, 40);

            AddButton(
                "Buy Food",
                120, 400, 240, 50, () =>
                {
                    if (coins < 25)
                    {
                        MessageBox.Show("Not enough coins!");
                        return;
                    }

                    coins -= 25;
                    food += 5;

                    SaveGame();
                    ShowShop();
                });

            Button buyBow = AddButton(
                bow ? "Owned" : "Buy Bow",
                500, 400, 240, 50, () =>
                {
                    if (bow)
                        return;

                    if (coins < 50)
                    {
                        MessageBox.Show("Not enough coins!");
                        return;
                    }

                    coins -= 50;
                    bow = true;
                    accessory = "Bow";

                    SaveGame();
                    ShowShop();
                });

            buyBow.Enabled = !bow;

            AddLabel(
                "Accessories can be shared by all your pets!",
                30, 510, 800, 50, 13);

            AddButton(
                "Visit Dress Up",
                280, 570, 300, 50,
                ShowDressUp);
        }

        private void ShowInventory()
        {
            if (!HasPet())
                return;

            ClearPage("Inventory");

            AddLabel(
                "Your Little Collection",
                30, 25, 800, 60, 24);

            Label foodCard = AddLabel(
                $"Pet Food\n\n{food} servings",
                90, 130, 320, 160, 20);

            foodCard.BackColor = cream;

            Label bowCard = AddLabel(
                bow
                    ? "Pink Bow\n\nOwned"
                    : "Pink Bow\n\nNot owned",
                450, 130, 320, 160, 20);

            bowCard.BackColor = lavender;

            AddLabel(
                "Free Accessories",
                30, 330, 800, 45, 18);

            AddLabel(
                "Crown | Glasses | Scarf | Flower",
                30, 380, 800, 50, 14);

            AddLabel(
                $"{pet!.Name} is wearing: {accessory}",
                30, 440, 800, 50, 14);

            AddButton(
                "Visit Shop",
                100, 530, 300, 50,
                ShowShop);

            AddButton(
                "Dress Up",
                460, 530, 300, 50,
                ShowDressUp);
        }

        private void ShowDressUp()
        {
            if (!HasPet())
                return;

            ClearPage("Dress Up");

            AddLabel(
                $"Style {pet!.Name}!",
                30, 20, 800, 60, 24);

            PetView dressView = AddPetView(
                pet.Species,
                230, 90, 400, 300);

            Label selected = AddLabel(
                $"Wearing: {accessory}",
                30, 390, 800, 40, 16);

            string[] accessories =
            {
                "Bow",
                "Crown",
                "Glasses",
                "Scarf",
                "Flower",
                "None"
            };

            Button[] buttons =
                new Button[accessories.Length];

            for (int i = 0; i < accessories.Length; i++)
            {
                string item = accessories[i];

                int x = 105 + (i % 3) * 225;
                int y = 450 + (i / 3) * 65;

                string buttonText =
                    item == "None"
                        ? "Remove Accessory"
                        : item;

                if (item == "Bow" && !bow)
                    buttonText = "Bow - 50 coins";

                buttons[i] = AddButton(
                    buttonText,
                    x, y, 200, 50, () =>
                    {
                        if (item == "Bow" && !bow)
                        {
                            if (coins < 50)
                            {
                                MessageBox.Show(
                                    "Not enough coins!");

                                return;
                            }

                            DialogResult answer =
                                MessageBox.Show(
                                    "Purchase the bow for 50 coins?",
                                    "Buy Accessory",
                                    MessageBoxButtons.YesNo);

                            if (answer != DialogResult.Yes)
                                return;

                            coins -= 50;
                            bow = true;

                            buttons[0].Text = "Bow";
                        }

                        accessory = item;

                        dressView.Accessory = item;
                        dressView.Invalidate();

                        selected.Text =
                            $"Wearing: {item}";

                        foreach (Button button in buttons)
                        {
                            if (button != null)
                                button.BackColor = pink;
                        }

                        int index = Array.IndexOf(
                            accessories, item);

                        buttons[index].BackColor = lavender;

                        SaveGame();

                        dressView.Celebrate();
                    });

                if (item == accessory)
                    buttons[i].BackColor = lavender;
            }

            AddButton(
                "Back to My Pet",
                280, 600, 300, 45,
                ShowHome);
        }

        private void ShowMiniGame()
        {
            if (!HasPet())
                return;

            ClearPage("Mini Games");

            AddLabel(
                "Find the Hidden Treat!",
                30, 25, 800, 60, 24);

            AddLabel(
                "Choose a mystery box to win 20 coins!",
                30, 95, 800, 50, 13);

            int winner = random.Next(3);
            bool played = false;

            Button[] boxes = new Button[3];

            Label result = AddLabel(
                "Which box has the treat?",
                30, 430, 800, 70, 18);

            for (int i = 0; i < 3; i++)
            {
                int choice = i;

                boxes[i] = AddButton(
                    "?",
                    70 + i * 255,
                    200, 210, 180, () =>
                    {
                        if (played)
                            return;

                        played = true;

                        if (choice == winner)
                        {
                            coins += 20;

                            result.Text =
                                "You found it! +20 coins";

                            SaveGame();
                        }
                        else
                        {
                            result.Text =
                                $"Oops! The treat was in box {winner + 1}.";
                        }

                        for (int j = 0; j < boxes.Length; j++)
                        {
                            boxes[j].Text =
                                j == winner
                                    ? "TREAT!"
                                    : "Empty";

                            boxes[j].Font = new Font(
                                "Segoe UI", 18, FontStyle.Bold);

                            boxes[j].BackColor =
                                j == winner
                                    ? Color.FromArgb(205, 232, 213)
                                    : lavender;
                        }
                    });

                boxes[i].Font = new Font(
                    "Segoe UI", 45, FontStyle.Bold);
            }

            AddButton(
                "Play Again",
                280, 540, 300, 50,
                ShowMiniGame);
        }

        private void ShowAchievements()
        {
            if (!HasPet())
                return;

            ClearPage("Achievements");

            AddLabel(
                "Your Achievements",
                30, 25, 800, 60, 24);

            AddAchievement(
                "First Friend",
                "Adopt your first pet",
                GetPetCount() >= 1, 100);

            AddAchievement(
                "Growing Together",
                "Reach level 2 with your current pet",
                pet!.Level >= 2, 195);

            AddAchievement(
                "Little Millionaire",
                "Collect 500 coins",
                coins >= 500, 290);

            AddAchievement(
                "Fashion Star",
                "Purchase a pink bow",
                bow, 385);

            AddAchievement(
                "Best Friend Forever",
                "Reach level 5 with your current pet",
                pet.Level >= 5, 480);

            AddAchievement(
                "Happy Family",
                "Adopt at least three pets",
                GetPetCount() >= 3, 575);
        }

        private void AddAchievement(
            string title, string description,
            bool unlocked, int y)
        {
            string status =
                unlocked ? "UNLOCKED" : "LOCKED";

            Label label = AddLabel(
                $"{title} - {status}\n{description}",
                100, y, 660, 80, 15);

            label.BackColor =
                unlocked
                    ? Color.FromArgb(205, 232, 213)
                    : lavender;
        }

        private void ShowSettings()
        {
            ClearPage("Settings");

            AddLabel(
                "Game Settings",
                30, 25, 800, 60, 24);

            AddLabel(
                "Pocket Paws\n" +
                "Virtual Pet Simulator\n" +
                "C# | Modern .NET | SQLite",
                80, 130, 700, 150, 18);

            AddButton(
                "Save Game",
                280, 310, 300, 50, () =>
                {
                    if (!HasPet())
                        return;

                    SaveGame();

                    MessageBox.Show(
                        "Your entire family is saved!");
                });

            AddButton(
                "Rename Current Pet",
                280, 380, 300, 50,
                RenameCurrentPet);

            AddButton(
                "My Pets",
                280, 450, 300, 50,
                ShowMyPets);

            AddButton(
                "Exit Game",
                280, 520, 300, 50,
                Close);

            AddLabel(
                "Your progress is saved automatically.",
                30, 600, 800, 50, 12);
        }
    }
}
