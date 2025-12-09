using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rock_Paper_Scissors_Game
{
    public partial class Form4 : Form
    {
        private Random random = new Random();
        private int playerWins = 0;
        private int computerWins = 0;
        private string leaderboardFile = "leaderboard.txt";
        private Dictionary<string, int> leaderboard = new Dictionary<string, int>();
        private string playerName = "Player";
        public Form4()
        {
            InitializeComponent();
            LoadLeaderboard();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            PlayRound("Rock");
        }
        private void button2_Click(object sender, EventArgs e)
        {
            PlayRound("Paper");
        }
        private void button3_Click(object sender, EventArgs e)
        {
            PlayRound("Scissors");
        }
        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void PlayRound(string playerChoice)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter your name before playing!");
                return;
            }

            playerName = textBox1.Text.Trim();

            string[] choices = { "Rock", "Paper", "Scissors" };
            string computerChoice = choices[random.Next(choices.Length)];

            pictureBox1.Image = GetChoiceImage(playerChoice);
            pictureBox2.Image = GetChoiceImage(computerChoice);

            string result = DetermineWinner(playerChoice, computerChoice);

            label1.Text = $"You chose {playerChoice}, Computer chose {computerChoice}. {result}";
            label2.Text = $"Score - You: {playerWins} | Computer: {computerWins}";

            CheckForMatchWinner();
        }

        private Image GetChoiceImage(string choice)
        {
            switch (choice)
            {
                case "Rock": return Properties.Resources.rock;
                case "Paper": return Properties.Resources.paper;
                case "Scissors": return Properties.Resources.scissors;
                default: return null;
            }
        }

        private string DetermineWinner(string player, string computer)
        {
            if (player == computer)
                return "It's a tie!";

            if ((player == "Rock" && computer == "Scissors") ||
                (player == "Paper" && computer == "Rock") ||
                (player == "Scissors" && computer == "Paper"))
            {
                playerWins++;
                return "You win this round!";
            }
            else
            {
                computerWins++;
                return "Computer wins this round!";
            }
        }

        private void CheckForMatchWinner()
        {
            if (playerWins == 5)
            {
                MessageBox.Show($"🎉 {playerName} won the match! First to 5!");
                SaveResult(playerName);
                ResetGame();
            }
            else if (computerWins == 5)
            {
                MessageBox.Show("💻 Computer won the match! First to 5!");
                SaveResult("Computer");
                ResetGame();
            }
        }

        private void SaveResult(string winner)
        {
            if (!leaderboard.ContainsKey(winner))
                leaderboard[winner] = 0;

            leaderboard[winner]++;

            try
            {
                using (StreamWriter sw = new StreamWriter(leaderboardFile, false))
                {
                    foreach (var entry in leaderboard)
                    {
                        sw.WriteLine($"{entry.Key}:{entry.Value}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving leaderboard: {ex.Message}");
            }

            LoadLeaderboard();
        }

        private void LoadLeaderboard()
        {
            leaderboard.Clear();
            listBox1.Items.Clear();

            try
            {
                if (File.Exists(leaderboardFile))
                {
                    string[] lines = File.ReadAllLines(leaderboardFile);
                    foreach (string line in lines)
                    {
                        var parts = line.Split(':');
                        if (parts.Length == 2 && int.TryParse(parts[1], out int wins))
                        {
                            leaderboard[parts[0]] = wins;
                        }
                    }
                }

                foreach (var entry in leaderboard.OrderByDescending(x => x.Value))
                {
                    listBox1.Items.Add($"{entry.Key} - {entry.Value} wins");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading leaderboard: {ex.Message}");
            }
        }

        private void ResetGame()
        {
            playerWins = 0;
            computerWins = 0;
            label1.Text = "Score - You: 0 | Computer: 0";
            label2.Text = "New match started!";
            pictureBox1.Image = null;
            pictureBox2.Image = null;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            LoadLeaderboard();
        }
    }
}