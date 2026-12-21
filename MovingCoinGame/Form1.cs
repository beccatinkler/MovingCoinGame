using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace MovingCoinGame
{
    public partial class Form1 : Form
    {

        // Make one dimensional array to hold what kind of coin is where
        int[] board = {1,1,1,1,0,2,2,2,2};

        // Make variable to hold each image
        Image dime = Properties.Resources.dime;
        Image nickel = Properties.Resources.nickel;
        Image blank = Properties.Resources.whitesquare;

        // Variable to hold how many turns user takes
        int turns = 0;

        public Form1()
        {
            InitializeComponent();
            StartScreen();
        }

        // Moves coins around on screen  
        private void UpdateScreen()
        {
            // Array to hold labels and position
            PictureBox[] Pictures = { Pb1, Pb2, Pb3, Pb4, Pb5, Pb6, Pb7, Pb8, Pb9 };

            try
            {
                // Goes through every picturebox
                for (int x = 0; x <= 9; x++)
                {
                    // If array is zero display blank
                    if (board[x] == 0)
                    {
                        Pictures[x].Image = blank;
                    }
                    // If array is one display nickel
                    if (board[x] == 1)
                    {
                        Pictures[x].Image = nickel;
                    }
                    // If array is two display dime
                    if (board[x] == 2)
                    {
                        Pictures[x].Image = dime;
                    }
                }
            }
            catch (Exception)
            {

            }
        }

        // Make sure coin isnt moving backwards 
        // and can move to spot one or two in front
        private void CheckLegal(int x)
        {

            // Check if blank is to right for nickels only
            // Swaps values in array
            // Adds to turns count if coin is able to move
            if (board[x] == 1)
            {
                try
                {
                    if (board[x + 1] == 0)
                    {
                        board[x + 1] = board[x];
                        board[x] = 0;
                        turns++;
                    }
                }
                catch (Exception)
                {

                }

                // Check if blank is to right by two for nickels only
                // Swaps values in array 
                // Adds to turns count if coin is able to move
                try
                {
                    if (board[x + 2] == 0)
                    {
                        board[x + 2] = board[x];
                        board[x] = 0;
                        turns++;
                    }
                }
                catch (Exception)
                {

                }
            }

            // Check if blank is to left for dimes only
            // Swaps values in array
            // Adds to turns count if coin is able to move
            if (board[x] == 2)
            {
                try
                {
                    if (board[x - 1] == 0)
                    {
                        board[x - 1] = board[x];
                        board[x] = 0;
                        turns++;
                    }
                }
                catch (Exception)
                {

                }

                // Check if blank is to left by two for dimes only
                // Swaps values in array
                // Adds to turns count if coin is able to move
                try
                {
                    if (board[x - 2] == 0)
                    {
                        board[x - 2] = board[x];
                        board[x] = 0;
                        turns++;
                    }
                }
                catch (Exception)
                {

                }
            }
            
            UpdateScreen();
        }

        // Checks to see if user has won
        private void CheckWin()
        {
            // Array for what board is when done
            int[] linedone = { 2, 2, 2, 2, 0, 1, 1, 1, 1 };


            // Initializes bool
            bool arraysEqual = true;


            // First checks to make sure they're equal lenth
            if (board.Length != linedone.Length)
            {
                arraysEqual = false;
            }

            // Goes through each row and compares nums
            // If nums are different bool is set to false
            try
            {
                for (int row = 0; row <= 9; row++)
                {
                    if (board[row] != linedone[row])
                    {
                        arraysEqual = false;
                    }
                }
            }
            catch (Exception)
            {

            }
            
            // If user has won call win screen method
            if (arraysEqual == true)
            {
                WinScreen();
            }
        }

        private void WinScreen()
        {
            try
            {
                // Declare a StreamWriter variable
                StreamWriter outputFile;


                // Open the users.txt for appending
                // Get a streamwriter object
                outputFile = File.AppendText("userandscore.txt");


                // Write the users name and score to the file
                outputFile.WriteLine(UserNameTxtBx.Text);
                outputFile.WriteLine(turns);
                // Close the file
                outputFile.Close();
            }
            catch (Exception)
            {

            }
            UserScoresBtn.Visible = true;
            winlbl.Visible = true;
            starpb.Visible = true;
            wintrieslbl.Visible = true;
            wintrieslbl.Text = ("It took you " + turns + " moves :)");
        }

        private void UserScoresBtn_Click(object sender, EventArgs e)
        {
            UsersLb.Visible = true;
            Closescoresbtn.Visible = true;
            playerspb.Visible = true;
            try
            {
                
                // Varibale to hold users name
                string username;
                int userscore;
                //Declare streamreader variable
                StreamReader outputFile;

                // Open file and get streamreader object
                outputFile = File.OpenText("userandscore.txt");

                // Clear anything currently in listbox
                UsersLb.Items.Clear();

                // Read file's contents
                while (!outputFile.EndOfStream)
                {
                    // Get user name and score
                    username = outputFile.ReadLine();
                    userscore = int.Parse(outputFile.ReadLine());

                    // Add name to list box
                    UsersLb.Items.Add("User: " + username);
                    UsersLb.Items.Add("Score: " + userscore);
                    UsersLb.Items.Add(" ");
                }
                // Close file
                outputFile.Close();
            }
            catch (Exception)
            {
                
            }
            winlbl.Visible = false;
            starpb.Visible = false;
            wintrieslbl.Visible = false;
        }
        private void Closescores_Click(object sender, EventArgs e)
        {
            UsersLb.Visible = false;
            Closescoresbtn.Visible = false;
            playerspb.Visible = false;
        }

        private void RestartBtn_Click(object sender, EventArgs e)
        {
            UserScoresBtn.Visible = false;
            // Makes new array with original starting points
            int[] resetboard = { 1, 1, 1, 1, 0, 2, 2, 2, 2 };

            // Sets arrays equal
            board = resetboard;

            // Resets turn count
            turns = 0;

            // Updates screen to original state
            UpdateScreen();
        }

        private void StartScreen()
        {
            Pb1.Visible = false;
            Pb2.Visible = false;
            Pb3.Visible = false;
            Pb4.Visible = false;
            Pb5.Visible = false;
            Pb6.Visible = false;
            Pb7.Visible = false;
            Pb8.Visible = false;
            Pb9.Visible = false;
            winlbl.Visible = false;
            starpb.Visible = false;
            wintrieslbl.Visible = false;
            playerspb.Visible = false;

            RestartBtn.Visible = false;
            UserScoresBtn.Visible = false;
            UsersLb.Visible = false;
            Closescoresbtn.Visible = false;
        }
        private void StartBtn_Click(object sender, EventArgs e)
        {
            Pb1.Visible = true;
            Pb2.Visible = true;
            Pb3.Visible = true;
            Pb4.Visible = true;
            Pb5.Visible = true;
            Pb6.Visible = true;
            Pb7.Visible = true;
            Pb8.Visible = true;
            Pb9.Visible = true;

            RestartBtn.Visible = true;
            

            RulesLbl.Visible = false;
            WelcomeLbl.Visible = false;
            EnterNameLbl.Visible = false;
            UserNameTxtBx.Visible = false;
            StartBtn.Visible = false;
        }

        // All picture box clicks give picturebox an x value
        // X value is sent into check legal array
        // Check win array is then called 
        private void Pb1_Click(object sender, EventArgs e)
        {
            int x = 0;
            CheckLegal(x);
            CheckWin();
        }

        private void Pb2_Click(object sender, EventArgs e)
        {
            int x = 1;
            CheckLegal(x);
            CheckWin();
        }

        private void Pb3_Click(object sender, EventArgs e)
        {
            int x = 2;
            CheckLegal(x);
            CheckWin();
        }

        private void Pb4_Click(object sender, EventArgs e)
        {
            int x = 3;
            CheckLegal(x);
            CheckWin();
        }

        private void Pb5_Click(object sender, EventArgs e)
        {
            int x = 4;
            CheckLegal(x);
            CheckWin();
        }

        private void Pb6_Click(object sender, EventArgs e)
        {
            int x = 5;
            CheckLegal(x);
            CheckWin();
        }

        private void Pb7_Click(object sender, EventArgs e)
        {
            int x = 6;
            CheckLegal(x);
            CheckWin();
        }

        private void Pb8_Click(object sender, EventArgs e)
        {
            int x = 7;
            CheckLegal(x);
            CheckWin();
        }

        private void Pb9_Click(object sender, EventArgs e)
        {
            int x = 8;
            CheckLegal(x);
            CheckWin();
        }


        // Waits for user to click exit button to exit
        private void ExitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            //exit application when form is closed

            Application.Exit();
        }
    }
}
