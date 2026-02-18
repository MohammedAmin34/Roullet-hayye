namespace Roullet_hayye
{
    public partial class Form1 : Form
    {
        int Balance = 100;
        string betting = string.Empty;

        bool bettingBool = false;
        public Form1()
        {
            InitializeComponent();

            List<Button> numberButtons = new List<Button>();

            foreach (Button btn in this.Controls.OfType<Button>())
            {
                try
                {
                    int number = int.Parse(btn.Text);
                    numberButtons.Add(btn);
                }
                catch
                {

                }
            }

            foreach (Button btn in numberButtons)
            {
                btn.Click += NumberButton_Click;
            }
        }

        private void NumberButton_Click(object? sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button37_Click(object sender, EventArgs e)
        {

        }

        private void button35_Click(object sender, EventArgs e)
        {

        }

        private void button22_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void button30_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            balanceText.Text = "Balance: $" + Balance;
        }

        private void betButton_Click(object sender, EventArgs e)
        {
            int bet = Convert.ToInt32(betamount.Text);
            if (bet >= Balance)
            {
                MessageBox.Show("You don't have enough balance to place this bet.");
                return;
            }

            betting = betamount.Text;
            Balance -= bet;
            balanceText.Enabled = false;
            betButton.Enabled = false;
        }

        private void button41_Click(object sender, EventArgs e)
        {
            if (!bettingBool && !string.IsNullOrEmpty(betting))
            {
                bettingBool = true;
                if (sender is TextBox textu)
            {

            }
            int bet = Convert.ToInt32(betting);
            Random rand = new Random();
            int winningNumber = rand.Next(3, 5);


            if (winningNumber == 3 && sender == button38)
            {
                int winnings = bet * 2;
                Balance += winnings;
                MessageBox.Show($"Congratulations! Red won. You won ${winnings}!");
            }
            else if (winningNumber == 4 && sender == button41)
            {
                int winnings = bet * 2;
                Balance += winnings;
                MessageBox.Show($"Congratulations! Black won. You won ${winnings}!");
            }
            else
            {
                int winnings = bet;
                MessageBox.Show($"Sorry, you lost  ${winnings}. Better luck next time!");
            }
                Button clickedbutton = sender as Button;

                balanceText.Enabled = true;
                betButton.Enabled = true;

                betting = string.Empty;
                bettingBool = false;
            }
           
        
        }

        private void NumberBetFunc(object sender, EventArgs e)
        {
            if (!bettingBool && !string.IsNullOrEmpty(betting))
            {
                bettingBool = true;
                Random rand = new Random();
            int winningNumber = rand.Next(0, 37);
            Button clickedButton = sender as Button;
            if (clickedButton != null)
            {
                int chosenNumber = int.Parse(clickedButton.Text);
                int bet = Convert.ToInt32(betting);
                if (chosenNumber == winningNumber)
                {
                    int winnings = bet * 36;

                    Balance += winnings;
                    MessageBox.Show($"Congratulations! The winning number is {winningNumber}. You won ${winnings}!");
                }
                else
                {
                    MessageBox.Show($"Sorry, the winning number is {winningNumber}. Better luck next time!");
                }
                balanceText.Enabled = true;
                betButton.Enabled = true;
            }

                betting = string.Empty;
                bettingBool = false;

            }
        }

        private void button38_Click(object sender, EventArgs e)
        {
            if (!bettingBool && !string.IsNullOrEmpty(betting))
            {
                bettingBool = true;
                if (sender is TextBox texb)
            {

            }
            int bet = Convert.ToInt32(betting);
            Random rand = new Random();
            int winningNumber = rand.Next(1, 3);


            if (winningNumber == 1 && sender == button38)
            {
                int winnings = bet * 2;
                Balance += winnings;
                MessageBox.Show($"Congratulations! Red won. You won ${winnings}!");
            }
            else if (winningNumber == 2 && sender == button39)
            {
                int winnings = bet * 2;
                Balance += winnings;
                MessageBox.Show($"Congratulations! Black won. You won ${winnings}!");
            }
            else
            {
                int winnings = bet;
                MessageBox.Show($"Sorry, you lost  ${winnings}. Better luck next time!");
            }
            Button clickedbutton = sender as Button;
            if (clickedbutton != null)
            {


            }
            balanceText.Enabled = true;
            betButton.Enabled = true;

                betting = string.Empty;
                bettingBool = false;
            }
          
        }

        private void button39_Click(object sender, EventArgs e)
        {
            if (!bettingBool && !string.IsNullOrEmpty(betting))
            {
                bettingBool = true;
                if (sender is TextBox textu)
            {

            }
            int bet = Convert.ToInt32(betting);
            Random rand = new Random();
            int winningNumber = rand.Next(3, 5);


            if (winningNumber == 3 && sender == button39)
            {
                int winnings = bet * 2;
                Balance += winnings;
                MessageBox.Show($"Congratulations! Odd Won. You won ${winnings}!");
            }
            else if (winningNumber == 4 && sender == button36)
            {
                int winnings = bet * 2;
                Balance += winnings;
                MessageBox.Show($"Congratulations! Even won. You won ${winnings}!");
            }
            else
            {
                int winnings = bet;
                MessageBox.Show($"Sorry, you lost  ${winnings}. Better luck next time!");
            }
            Button clickedbutton = sender as Button;

            balanceText.Enabled = true;
            betButton.Enabled = true;

                betting = string.Empty;
                bettingBool = false;
            }
          
        }

        private void button36_Click(object sender, EventArgs e)
        {
            if (!bettingBool && !string.IsNullOrEmpty(betting))
            {
                bettingBool = true;
                if (sender is TextBox textu)
            {

            }
            int bet = Convert.ToInt32(betting);
            Random rand = new Random();
            int winningNumber = rand.Next(3, 5);


            if (winningNumber == 3 && sender == button39)
            {
                int winnings = bet * 2;
                Balance += winnings;
                MessageBox.Show($"Congratulations! Odd Won. You won ${winnings}!");
            }
            else if (winningNumber == 4 && sender == button36)
            {
                int winnings = bet * 2;
                Balance += winnings;
                MessageBox.Show($"Congratulations! Even won. You won ${winnings}!");
            }
            else
            {
                int winnings = bet;
                MessageBox.Show($"Sorry, you lost  ${winnings}. Better luck next time!");
            }
            Button clickedbutton = sender as Button;

            balanceText.Enabled = true;
            betButton.Enabled = true;

                betting = string.Empty;
                bettingBool = false;
            }
          
        }
    }
}
    


