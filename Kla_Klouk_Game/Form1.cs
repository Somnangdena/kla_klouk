using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kla_Klouk_Game
{
    public partial class Form1 : Form
    {
        int bokA = 0, bokB = 0, bokC = 0, bokD = 0, bokE = 0, bokF = 0;

        int balance = 10000, pay = 0;

        int random1,random2,random3;

        int win = 0;

        int A_win, B_win, C_win, D_win, E_win, F_win;
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            Play_button.Visible = false;
            Stop_button.Visible = false;
            Again_button.Visible = false;

        }

        private void A_button_Click(object sender, EventArgs e)
        {
            if (balance > 0)
            {
                bokA += 500;
                balance -= 500;
                pay += 500;
                A_label.Text = bokA.ToString();
                Balance_label.Text = balance.ToString();
                Pay_label.Text = pay.ToString();


            }
            else
            {
                MessageBox.Show("You don't have enough money.");
            }
            if (pay > 0)
                Play_button.Visible = true;
            
               
        }

        private void A_button_Dk_Click(object sender, EventArgs e)
        {
            if (bokA > 0)
            {
                bokA -= 500;
                balance += 500;
                pay -= 500;
                A_label.Text = bokA.ToString();
                Balance_label.Text = balance.ToString();
                Pay_label.Text = pay.ToString();
            }
            else
            {
                MessageBox.Show("Please Input Money");
                
            }
            if (pay < 1 )
                Play_button.Visible = false;

        }

        private void B_button_bok_Click(object sender, EventArgs e)
        {
            if (balance > 0)
            {
                bokB += 500;
                balance -= 500;
                pay += 500;
                B_label.Text = bokB.ToString();
                Balance_label.Text = balance.ToString();
                Pay_label.Text = pay.ToString();

            }
            else
            {
                MessageBox.Show("You don't have enough money.");
            }
            if (pay > 0)
                Play_button.Visible = true;
        }

        private void B_button_Dk_Click(object sender, EventArgs e)
        {
            if (bokB > 0)
            {
                bokB -= 500;
                balance += 500;
                pay -= 500;
                B_label.Text = bokB.ToString();
                Balance_label.Text = balance.ToString();
                Pay_label.Text = pay.ToString();
            }
            else
            {
                MessageBox.Show("Please Input Money");
            }
            if (pay < 1)
                Play_button.Visible = false;
        }

        private void C_button_bok_Click(object sender, EventArgs e)
        {
            if (balance > 0)
            {
                bokC += 500;
                balance -= 500;
                pay += 500;
                C_label.Text = bokC.ToString();
                Balance_label.Text = balance.ToString();
                Pay_label.Text = pay.ToString();

            }
            else
            {
                MessageBox.Show("You don't have enough money.");
            }
            if (pay > 0)
                Play_button.Visible = true;
        }

        

        private void C_button_Dk_Click(object sender, EventArgs e)
        {
            if (bokC > 0)
            {
                bokC -= 500;
                balance += 500;
                pay -= 500;
                C_label.Text = bokC.ToString();
                Balance_label.Text = balance.ToString();
                Pay_label.Text = pay.ToString();
            }
            else
            {
                MessageBox.Show("Please Input Money");
            }
            if (pay < 1)
                Play_button.Visible = false;
        }

        private void D_button_bok_Click(object sender, EventArgs e)
        {
            if (balance > 0)
            {
                bokD += 500;
                balance -= 500;
                pay += 500;
                D_label.Text = bokD.ToString();
                Balance_label.Text = balance.ToString();
                Pay_label.Text = pay.ToString();

            }
            else
            {
                MessageBox.Show("You don't have enough money.");
            }
            if (pay > 0)
                Play_button.Visible = true;
        }

        

        private void D_button_Dk_Click(object sender, EventArgs e)
        {
            if (bokD > 0)
            {
                bokD -= 500;
                balance += 500;
                pay -= 500;
                D_label.Text = bokD.ToString();
                Balance_label.Text = balance.ToString();
                Pay_label.Text = pay.ToString();
            }
            else
            {
                MessageBox.Show("Please Input Money");
            }
            if (pay < 1)
                Play_button.Visible = false;
        }

        

        private void E_button_bok_Click(object sender, EventArgs e)
        {
            if (balance > 0)
            {
                bokE += 500;
                balance -= 500;
                pay += 500;
                E_label.Text = bokE.ToString();
                Balance_label.Text = balance.ToString();
                Pay_label.Text = pay.ToString();

            }
            else
            {
                MessageBox.Show("You don't have enough money.");
            }
            if (pay > 0)
                Play_button.Visible = true;
        }

        

        private void E_button_Dk_Click(object sender, EventArgs e)
        {
            if (bokE > 0)
            {
                bokE -= 500;
                balance += 500;
                pay -= 500;
                E_label.Text = bokE.ToString();
                Balance_label.Text = balance.ToString();
                Pay_label.Text = pay.ToString();
            }
            else
            {
                MessageBox.Show("Please Input Money");
            }
            if (pay < 1)
                Play_button.Visible = false;
        }

        private void F_button_bok_Click(object sender, EventArgs e)
        {
            if (balance > 0)
            {
                bokF += 500;
                balance -= 500;
                pay += 500;
                F_label.Text = bokF.ToString();
                Balance_label.Text = balance.ToString();
                Pay_label.Text = pay.ToString();

            }
            else
            {
                MessageBox.Show("You don't have enough money.");
            }
            if (pay > 0)
                Play_button.Visible = true;
        }

        private void F_button_Dk_Click(object sender, EventArgs e)
        {
            if (bokF > 0)
            {
                bokF -= 500;
                balance += 500;
                pay -= 500;
                F_label.Text = bokF.ToString();
                Balance_label.Text = balance.ToString();
                Pay_label.Text = pay.ToString();
            }
            else
            {
                MessageBox.Show("Please Input Money");
            }
            if (pay < 1)
                Play_button.Visible = false;
        }
        private void Play_button_Click(object sender, EventArgs e)
        {
            timer1.Start();
            timer2.Start();
            timer3.Start();

            Stop_button.Visible = true;
            Play_button.Visible = false;

            A_button_bok.Visible = false;
            B_button_bok.Visible = false;
            C_button_bok.Visible = false;
            D_button_bok.Visible = false;
            E_button_bok.Visible = false;
            F_button_bok.Visible = false;

            A_button_Dk.Visible = false;
            B_button_Dk.Visible = false;
            C_button_Dk.Visible = false;
            D_button_Dk.Visible = false;
            E_button_Dk.Visible = false;
            F_button_Dk.Visible = false;

        }
        private void Again_button_Click(object sender, EventArgs e)
        {
            balance += win;
            Balance_label.Text= balance.ToString();

            bokA = 0;
            bokB = 0;
            bokC = 0;
            bokD = 0;
            bokE = 0;
            bokF = 0;

            A_win = 0;
            B_win = 0;
            C_win = 0;
            D_win = 0;
            E_win = 0;
            F_win = 0;

            pay = 0;
            win = 0;
            
            A_label.Text = "0";
            B_label.Text = "0";
            C_label.Text = "0";
            D_label.Text = "0";
            E_label.Text = "0";
            F_label.Text = "0";
            Pay_label.Text = "0";
            Win_label.Text = "0";

            Again_button.Visible = false;

            A_button_bok.Visible = true;
            B_button_bok.Visible = true;
            C_button_bok.Visible = true;
            D_button_bok.Visible = true;
            E_button_bok.Visible = true;
            F_button_bok.Visible = true;

            A_button_Dk.Visible = true;
            B_button_Dk.Visible = true;
            C_button_Dk.Visible = true;
            D_button_Dk.Visible = true;
            E_button_Dk.Visible = true;
            F_button_Dk.Visible = true;
        }


        private void Stop_button_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            timer2.Stop();
            timer3.Stop();

            if(bokA > 0)
            {
                if (random1 == 0)
                {
                    A_win += 1;
                }
                if (random2 == 11)
                {
                    A_win += 1;
                }
                if (random3 == 15)
                {
                    A_win += 1;
                }
                if (A_win ==1)
                {
                    bokA *= 2;
                    win += bokA;
                    Win_label.Text = win.ToString();
                }
                else if (A_win == 2)
                {
                    bokA *= 3;
                    win += bokA;
                    Win_label.Text = win.ToString();
                }
                else if (A_win == 3)
                {
                    bokA *= 4;
                    win += bokA;
                    Win_label.Text = win.ToString();
                }
            }

            if (bokB > 0)
            {
                if (random1 == 1)
                {
                    B_win += 1;
                }
                if (random2 == 10)
                {
                    B_win += 1;
                }
                if (random3 == 13)
                {
                    B_win += 1;
                }
                if (B_win == 1)
                {
                    bokB *= 2;
                    win += bokB;
                    Win_label.Text = win.ToString();
                }
                else if (B_win == 2)
                {
                    bokB *= 3;
                    win += bokB;
                    Win_label.Text = win.ToString();
                }
                else if (B_win == 3)
                {
                    bokB *= 4;
                    win += bokB;
                    Win_label.Text = win.ToString();
                }
            }

            if (bokC > 0)
            {
                if (random1 == 2)
                {
                    C_win += 1;
                }
                if (random2 == 9)
                {
                    C_win += 1;
                }
                if (random3 == 14)
                {
                    C_win += 1;
                }
                if (C_win == 1)
                {
                    bokC *= 2;
                    win += bokC;
                    Win_label.Text = win.ToString();
                }
                else if (C_win == 2)
                {
                    bokC *= 3;
                    win += bokC;
                    Win_label.Text = win.ToString();
                }
                else if (C_win == 3)
                {
                    bokC *= 4;
                    win += bokC;
                    Win_label.Text = win.ToString();
                }
            }

            if (bokD > 0)
            {
                if (random1 == 3)
                {
                    D_win += 1;
                }
                if (random2 == 8)
                {
                    D_win += 1;
                }
                if (random3 == 18)
                {
                    D_win += 1;
                }
                if (D_win == 1)
                {
                    bokD *= 2;
                    win += bokD;
                    Win_label.Text = win.ToString();
                }
                else if (D_win == 2)
                {
                    bokD *= 3;
                    win += bokD;
                    Win_label.Text = win.ToString();
                }
                else if (D_win == 3)
                {
                    bokD *= 4;
                    win += bokD;
                    Win_label.Text = win.ToString();
                }
            }

            if (bokE > 0)
            {
                if (random1 == 4)
                {
                    E_win += 1;
                }
                if (random2 == 7)
                {
                    E_win += 1;
                }
                if (random3 == 16)
                {
                    E_win += 1;
                }
                if (E_win == 1)
                {
                    bokE *= 2;
                    win += bokE;
                    Win_label.Text = win.ToString();
                }
                else if (E_win == 2)
                {
                    bokE *= 3;
                    win += bokE;
                    Win_label.Text = win.ToString();
                }
                else if (E_win == 3)
                {
                    bokE *= 4;
                    win += bokE;
                    Win_label.Text = win.ToString();
                }
            }

            if (bokF > 0)
            {
                if (random1 == 5)
                {
                    F_win += 1;
                }
                if (random2 == 6)
                {
                    F_win += 1;
                }
                if (random3 == 17)
                {
                    F_win += 1;
                }
                if (F_win == 1)
                {
                    bokF *= 2;
                    win += bokF;
                    Win_label.Text = win.ToString();
                }
                else if (F_win == 2)
                {
                    bokF *= 3;
                    win += bokF;
                    Win_label.Text = win.ToString();
                }
                else if (F_win == 3)
                {
                    bokF *= 4;
                    win += bokF;
                    Win_label.Text = win.ToString();
                }
            }

            Again_button.Visible= true;
            Stop_button.Visible= false;
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            Random image1= new Random();
            random1 = image1.Next(6);
            if(random1 == 0)
            {
                A_pic1.Visible = true;
                B_pic1.Visible = false;
                C_pic1.Visible = false;
                D_pic1.Visible = false;
                E_pic1.Visible = false;
                F_pic1.Visible = false;
            }
            else if (random1 == 1)
            {
                A_pic1.Visible = false;
                B_pic1.Visible = true;
                C_pic1.Visible = false;
                D_pic1.Visible = false;
                E_pic1.Visible = false;
                F_pic1.Visible = false;
            }
            else if (random1 == 2)
            {
                A_pic1.Visible = false;
                B_pic1.Visible = false;
                C_pic1.Visible = true;
                D_pic1.Visible = false;
                E_pic1.Visible = false;
                F_pic1.Visible = false;
            }
            else if (random1 == 3)
            {
                A_pic1.Visible = false;
                B_pic1.Visible = false;
                C_pic1.Visible = false;
                D_pic1.Visible = true;
                E_pic1.Visible = false;
                F_pic1.Visible = false;
            }
            else if (random1 == 4)
            {
                A_pic1.Visible = false;
                B_pic1.Visible = false;
                C_pic1.Visible = false;
                D_pic1.Visible = false;
                E_pic1.Visible = true;
                F_pic1.Visible = false;
            }
            else if (random1 == 5)
            {
                A_pic1.Visible = false;
                B_pic1.Visible = false;
                C_pic1.Visible = false;
                D_pic1.Visible = false;
                E_pic1.Visible = false;
                F_pic1.Visible = true;
            }
        }
        private void timer2_Tick(object sender, EventArgs e)
        {
            Random image2 = new Random();
            
            random2 = image2.Next(6 , 12);
            if (random2 == 6)
            {
                A_pic2.Visible = false;
                B_pic2.Visible = false;
                C_pic2.Visible = false;
                D_pic2.Visible = false;
                E_pic2.Visible = false;
                F_pic2.Visible = true;
            }
            else if (random2 == 7)
            {
                A_pic2.Visible = false;
                B_pic2.Visible = false;
                C_pic2.Visible = false;
                D_pic2.Visible = false;
                E_pic2.Visible = true;
                F_pic2.Visible = false;
            }
            else if (random2 == 8)
            {
                A_pic2.Visible = false;
                B_pic2.Visible = false;
                C_pic2.Visible = false;
                D_pic2.Visible = true;
                E_pic2.Visible = false;
                F_pic2.Visible = false;
            }
            else if (random2 == 9)
            {
                A_pic2.Visible = false;
                B_pic2.Visible = false;
                C_pic2.Visible = true;
                D_pic2.Visible = false;
                E_pic2.Visible = false;
                F_pic2.Visible = false;
            }
            else if (random2 == 10)
            {
                A_pic2.Visible = false;
                B_pic2.Visible = true;
                C_pic2.Visible = false;
                D_pic2.Visible = false;
                E_pic2.Visible = false;
                F_pic2.Visible = false;
            }
            else if (random2 == 11)
            {
                A_pic2.Visible = true;
                B_pic2.Visible = false;
                C_pic2.Visible = false;
                D_pic2.Visible = false;
                E_pic2.Visible = false;
                F_pic2.Visible = false;
            }

        }
        private void timer3_Tick(object sender, EventArgs e)
        {
            Random image3 = new Random();
            random3 = image3.Next(13 ,19);
            if (random3 == 13)
            {
                A_pic3.Visible = false;
                B_pic3.Visible = true;
                C_pic3.Visible = false;
                D_pic3.Visible = false;
                E_pic3.Visible = false;
                F_pic3.Visible = false;
            }
            else if (random3 == 14)
            {
                A_pic3.Visible = false;
                B_pic3.Visible = false;
                C_pic3.Visible = true;
                D_pic3.Visible = false;
                E_pic3.Visible = false;
                F_pic3.Visible = false;
            }
            else if (random3 == 15)
            {
                A_pic3.Visible = true;
                B_pic3.Visible = false;
                C_pic3.Visible = false;
                D_pic3.Visible = false;
                E_pic3.Visible = false;
                F_pic3.Visible = false;
            }
            else if (random3 == 16)
            {
                A_pic3.Visible = false;
                B_pic3.Visible = false;
                C_pic3.Visible = false;
                D_pic3.Visible = false;
                E_pic3.Visible = true;
                F_pic3.Visible = false;
            }
            else if (random3 == 17)
            {
                A_pic3.Visible = false;
                B_pic3.Visible = false;
                C_pic3.Visible = false;
                D_pic3.Visible = false;
                E_pic3.Visible = false;
                F_pic3.Visible = true;
            }
            else if (random3 == 18)
            {
                A_pic3.Visible = false;
                B_pic3.Visible = false;
                C_pic3.Visible = false;
                D_pic3.Visible = true;
                E_pic3.Visible = false;
                F_pic3.Visible = false;
            }
        }

    }
}
