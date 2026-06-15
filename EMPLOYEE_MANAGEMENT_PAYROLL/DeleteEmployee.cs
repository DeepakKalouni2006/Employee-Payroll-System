using Microsoft.Data.SqlClient;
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
    public partial class DeleteEmployee : Form
    {
        public DeleteEmployee()
        {
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("Are you sure to delete the data?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog == DialogResult.Yes)
            {
                string dbConnection = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=EmployeeManagement_DB;Integrated Security=True;Trust Server Certificate=True";

                using (SqlConnection con = new SqlConnection(dbConnection))
                {
                    string query = "DELETE FROM Emp_table WHERE EmpID= @id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", textBox1.Text);
                    con.Open();
                    int row = cmd.ExecuteNonQuery();
                    if (row > 0)
                    {
                        MessageBox.Show("Employee Data is Deleted");
                    }
                    else
                    {
                        MessageBox.Show("Employee Data is not Found!");
                    }
                }
                textBox1.Clear();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            MainMenu f1 = new MainMenu();
            f1.Show();
            this.Hide();
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = Color.Blue;
            button1.ForeColor = Color.White;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.BackColor = Color.Gold;
            button1.ForeColor = Color.Black;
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
            ViewEmployee f3 = new ViewEmployee();
            f3.Show();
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
           UpdateEmployee f4 = new UpdateEmployee();
           f4.Show();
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

        

        private void button7_MouseEnter(object sender, EventArgs e)
        {
            button7.BackColor = ColorTranslator.FromHtml("#C0392B");
            button7.ForeColor = Color.White;
        }

        private void button7_MouseLeave(object sender, EventArgs e)
        {
            button7.BackColor = ColorTranslator.FromHtml("#E74C3C");
            button7.ForeColor = Color.Black;
        }
    }
}
