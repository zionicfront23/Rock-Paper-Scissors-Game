using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rock_Paper_Scissors_Game
{
    public partial class Form3 : Form
    {
        private Random random = new Random();
        private int playerWins = 0;
        private int computerWins = 0;
        public Form3()
        {
            InitializeComponent();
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
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
        private void button5_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void PlayRound(string playerChoice)
        {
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
                case "Rock":
                    return Properties.Resources.rock;      
                case "Paper":
                    return Properties.Resources.paper;     
                case "Scissors":
                    return Properties.Resources.scissors; 
                default:
                    return null;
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
                MessageBox.Show("🎉 You won the match! First to 5!");
                ResetGame();
            }
            else if (computerWins == 5)
            {
                MessageBox.Show("💻 Computer won the match! First to 5!");
                ResetGame();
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

        }
    }
}
