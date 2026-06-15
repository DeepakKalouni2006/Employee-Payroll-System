namespace EMPLOYEE_MANAGEMENT_PAYROLL
{
    public partial class Form1 : Form
    {
        int attempt = 3;
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        void checkAttempt()
        {
            if (attempt == 0)
            {
                MessageBox.Show("Too many failed attempts. Try again later.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(0);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            string? username = textBox1.Text;
            string? password = textBox2.Text;


            if (string.IsNullOrWhiteSpace(username) && string.IsNullOrWhiteSpace(password))
            {
                attempt--;
                MessageBox.Show("Please Enter Username and Password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                checkAttempt();
                return;
            }
            else if (string.IsNullOrWhiteSpace(username))
            {
                attempt--;
                MessageBox.Show("Please Enter Username!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                checkAttempt();
                return;
            }
            else if (string.IsNullOrWhiteSpace(password))
            {
                attempt--;
                MessageBox.Show("Please Enter Password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                checkAttempt();
                return;
            }
            else if (password.Length <= 6)
            {
                MessageBox.Show("Password should be greater than 6 digits.", "Login Failed");
                textBox2.Clear();
                return;
            }
            else if (username == "Admin" && password == "admin123")
            {
                MainMenu f1 = new MainMenu();
                f1.Show();
                this.Hide();
                return;
            }
            attempt--;
            MessageBox.Show("Wrong Username or Password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            checkAttempt();
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = Color.FromArgb(39, 174, 96);
            button1.ForeColor = Color.White;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.BackColor = Color.FromArgb(46, 204, 113);
            button1.ForeColor = Color.Black;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox2.UseSystemPasswordChar == true)
            {
                textBox2.UseSystemPasswordChar = false; // show password
                button2.Text = "🙈";
            }
            else
            {
                textBox2.UseSystemPasswordChar = true; // hide password
                button2.Text = "👁";
            }
        }   
    }
}