using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EMPLOYEE_MANAGEMENT_PAYROLL
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
            button2.Font = new Font("Poppins", 10, FontStyle.Regular);
            button3.Font = new Font("Poppins", 10, FontStyle.Regular);
            button4.Font = new Font("Poppins", 10, FontStyle.Regular);
            button5.Font = new Font("Poppins", 10, FontStyle.Regular);
            button6.Font = new Font("Poppins", 10, FontStyle.Regular);
            button7.Font = new Font("Poppins", 10, FontStyle.Regular);
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AddEmployee f2 = new AddEmployee();
            f2.Show();
            this.Hide();

        }
        private void button2_MouseEnter(object sender, EventArgs e)
        {
            button2.BackColor = Color.Blue;
            button2.ForeColor = Color.White;
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            button2.BackColor = Color.Gold;
            button2.ForeColor = Color.Black;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ViewEmployee f2 = new ViewEmployee();
            f2.Show();
            this.Hide();
        }
        private void button3_MouseEnter(object sender, EventArgs e)
        {
            button3.BackColor = Color.Blue;
            button3.ForeColor = Color.White;
        }

        private void button3_MouseLeave(object sender, EventArgs e)
        {
            button3.BackColor = Color.Gold;
            button3.ForeColor = Color.Black;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            UpdateEmployee f3 = new UpdateEmployee();
            f3.Show();
            this.Hide();
        }
        private void button4_MouseEnter(object sender, EventArgs e)
        {
            button4.BackColor = Color.Blue;
            button4.ForeColor = Color.White;
        }

        private void button4_MouseLeave(object sender, EventArgs e)
        {
            button4.BackColor = Color.Gold;
            button4.ForeColor = Color.Black;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DeleteEmployee f5 = new DeleteEmployee();
            f5.Show();
            this.Hide();
        }
        private void button5_MouseEnter(object sender, EventArgs e)
        {
            button5.BackColor = Color.Blue;
            button5.ForeColor = Color.White;
        }

        private void button5_MouseLeave(object sender, EventArgs e)
        {
            button5.BackColor = Color.Gold;
            button5.ForeColor = Color.Black;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            PayRoll f6 = new PayRoll();
            f6.Show();
            this.Hide();
        }
        private void button6_MouseEnter(object sender, EventArgs e)
        {
            button6.BackColor = Color.Blue;
            button6.ForeColor = Color.White;
        }

        private void button6_MouseLeave(object sender, EventArgs e)
        {
            button6.BackColor = Color.Gold;
            button6.ForeColor = Color.Black;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            DialogResult logout = MessageBox.Show("Are You Sure you want to Logout?", "LogOut", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (logout == DialogResult.Yes)
            {
                Form1 f1 = new Form1();
                f1.Show();
                this.Hide();
            }
        }
        private void button7_MouseEnter(object sender, EventArgs e)
        {
            button7.BackColor = ColorTranslator.FromHtml("#2C3E50");
            button7.ForeColor = Color.White;
        }

        private void button7_MouseLeave(object sender, EventArgs e)
        {
            button7.BackColor = ColorTranslator.FromHtml("#34495E");
            button7.ForeColor = Color.White;
        }
    }
}
