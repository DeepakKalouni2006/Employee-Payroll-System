using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace EMPLOYEE_MANAGEMENT_PAYROLL
{
    public partial class AddEmployee : Form
    {
        public AddEmployee()
        {
            InitializeComponent();
        }

        private void AddEmployee_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string dbConnection = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=EmployeeManagement_DB;Integrated Security=True;Trust Server Certificate=True";

            using (SqlConnection con = new SqlConnection(dbConnection))
            {
            string empName = textBox2.Text;
            string empAge = textBox3.Text;
            string empSalary = textBox4.Text;
            string empDepartment = textBox5.Text;
            string query = "INSERT INTO Emp_table (EmpName, EmpAge, EmpSalary,EmpDepartment) VALUES(@name, @age, @salary,@department)";    
            SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name",textBox2.Text);
                cmd.Parameters.AddWithValue("@age",textBox3.Text);
                cmd.Parameters.AddWithValue("@salary",textBox4.Text);
                cmd.Parameters.AddWithValue("@department",textBox5.Text);
                con.Open();
                cmd.ExecuteNonQuery();
            }


            MessageBox.Show("New Employee Added..");

            
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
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
            MainMenu f2 = new MainMenu();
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
            AddEmployee f3 = new AddEmployee();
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
            ViewEmployee f4 = new ViewEmployee();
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
            UpdateEmployee f4 = new UpdateEmployee();
            f4.Show();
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
            DeleteEmployee f6 = new DeleteEmployee();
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
            PayRoll f7 = new PayRoll();
            f7.Show();
            this.Hide();
        }

        private void button7_MouseEnter(object sender, EventArgs e)
        {
            button7.BackColor = Color.Blue;
            button7.ForeColor = Color.White;
        }

        private void button7_MouseLeave(object sender, EventArgs e)
        {
            button7.BackColor = Color.Gold;
            button7.ForeColor = Color.Black;
        }
    }
}
