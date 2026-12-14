using System.Reflection.PortableExecutable;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        /* Name: Gursimranjot Singh
         * Date: 12 December 2026
         * This program rolls one dice or calculates mark stats.
         * Link to your repo in GitHub: https://github.com/Gursimran-01/lab05.git
         * */

        //class-level random object
        Random rand = new Random();

       
       
        private void Form1_Load(object sender, EventArgs e)
        {
            //select one roll radiobutton

            radOneRoll.Checked = true;
            this.Text = this.Text + " by Gursimranjot Singh";

        } // end form load

        private void btnClear_Click(object sender, EventArgs e)
        {
            //call the function
            ClearOneRoll();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            //call the function
            ClearStats();

        }
      
        private void btnRollDice_Click(object sender, EventArgs e)
        {
         //place integers into labels
            int dice1 = RollDice();
            int dice2 = RollDice();

            
            lblDice1.Text = dice1.ToString();
            lblDice2.Text = dice2.ToString();
           
            int total = dice1 + dice2;
            string rollName = GetName(total);
            lblRollName.Text = rollName;
           

            

        }

        /* Name: ClearOneRoll
        *  Sent: nothing
        *  Return: nothing
        *  Clear the labels */
        private void ClearOneRoll()
        {
            lblDice1.Text = "";
            lblDice2.Text = "";
            lblRollName.Text = "";
        }


        /* Name: ClearStats
        *  Sent: nothing
        *  Return: nothing
        *  Reset nud to minimum value, chkbox unselected, 
        *  clear labels and listbox */
        private void ClearStats()
        {
            nudNumber.Value = 50;
            chkSeed.Checked = false;
            lblPass.Text = "";
            lblFail.Text = "";
            lblAverage.Text = "";
            lstMarks.Items.Clear();
        }


        /* Name: RollDice
        * Sent: nothing
        * Return: integer (1-6)
        * Simulates rolling one dice */
        private int RollDice()
        {
            int roll = rand.Next(1, 7);
            return roll;
        }


        /* Name: GetName
        * Sent: 1 integer (total of dice1 and dice2) 
        * Return: string (name associated with total) 
        * Finds the name of dice roll based on total.
        * Use a switch statement with one return only
        * Names: 2 = Snake Eyes
        *        3 = Litle Joe
        *        5 = Fever
        *        7 = Most Common
        *        9 = Center Field
        *        11 = Yo-leven
        *        12 = Boxcars
        * Anything else = No special name*/
        private string GetName(int total)
        {
            string name = "";

            if (total == 2)
            {
                name = "Snake Eyes";
            }
            else if (total == 3)
            {
                name = "Ace Caught a Deuce";
            }
            else if (total == 7 || total == 11)
            {
                name = "Natural";
            }
            else if (total == 12)
            {
                name = "Boxcars";
            }
            else if (total == 4 || total == 5 || total == 6 || total == 8 || total == 9 || total == 10)
            {
                name = "Center Field";
            }

            return name;
        }

        private void btnSwapNumbers_Click(object sender, EventArgs e)
        {
          
           
            bool firstHasData = DataPresent(lblDice1.Text);
            bool secondHasData = DataPresent(lblDice2.Text);

            if (firstHasData == false || secondHasData == false)
            {
                MessageBox.Show("Data is missing in one or both dice labels.", "Data Missing");
                return;
            }

            string firstValue = lblDice1.Text;
            string secondValue = lblDice2.Text;

            SwapData(ref firstValue, ref secondValue);

            lblDice1.Text = firstValue;
            lblDice2.Text = secondValue;
        }


        /* Name: DataPresent
        * Sent: string
        * Return: bool (true if data, false if not) 
        * See if string is empty or not*/
        private bool DataPresent(string textValue)
        {
            if (textValue == "")
            {
                return false;
            }
            else
            {
                return true;
            }
        }


        /* Name: SwapData
        * Sent: 2 strings
        * Return: none 
        * Swaps the memory locations of two strings*/
        private void SwapData(ref string value1, ref string value2)
        {
            string temp = value1;
            value1 = value2;
            value2 = temp;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            {
                int count = (int)nudNumber.Value;
                int[] marks = new int[count];

                if (chkSeed.Checked == true)
                {
                    rand = new Random(1000);
                }

                lstMarks.Items.Clear();

                int index = 0;
                while (index < marks.Length)
                {
                    int passCount = 0;
                    int failCount = 0;
                    double average = 0;
                    // Random mark between 40 and 100 inclusive
                    int mark = rand.Next(40, 101);
                    marks[index] = mark;
                    lstMarks.Items.Add(mark);
                    index = index + 1;
                    CalcStats(marks, ref passCount, ref failCount, ref average);

                    lblPass.Text = passCount.ToString();
                    lblFail.Text = failCount.ToString();
                    lblAverage.Text = average.ToString("F2");
               
                }
            }
        }
        private void radOneRoll_CheckedChanged(object sender, EventArgs e)
        {
            // Show or hide groupboxes and call the clear method
                if (radOneRoll.Checked == true)
            {
                grpOneRoll.Visible = true;
                grpMarkStats.Visible = false;
                ClearOneRoll();
            }
            else
            {
                grpOneRoll.Visible = false;
                grpMarkStats.Visible = true;
                ClearStats();
            }
        }

        /* Name: CalcStats
        * Sent: array and 2 integers
        * Return: average (double) 
        * Run a foreach loop through the array.
        * Passmark is 60%
        * Calculate average and count how many marks pass and fail
        * The pass and fail values must also get returned for display*/
        private void CalcStats(int[] marks, ref int passCount, ref int failCount, ref double average)
        {
            int sum = 0;
            passCount = 0;
            failCount = 0;

            foreach (int mark in marks)
            {
                sum = sum + mark;

                // Adjust passing threshold if your course uses a different passing grade (e.g., 50 or 60)
                if (mark >= 50)
                {
                    passCount = passCount + 1;
                }
                else
                {
                    failCount = failCount + 1;
                }
            }

            if (marks.Length > 0)
            {
                average = (double)sum / marks.Length;
            }
            else
            {
                average = 0;
            }
        }
    }
}
    
