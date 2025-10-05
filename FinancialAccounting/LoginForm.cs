using FinancialAccounting.Interfaces;
using FinancialAccounting.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinancialAccounting
{
    public partial class LoginForm : Form
    {
        private readonly IUserProvider _userProvider;
        public LoginForm(IUserProvider userProvider)
        {
            InitializeComponent();
            _userProvider = userProvider;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            User inputUser = new User
            {
                Login = txt_login.Text,
                PasswordHash = txt_password.Text
            };
            User? user = _userProvider.GetUser(inputUser);
            if (user != null)
            {
                if (user.Login == inputUser.Login && user.VerifyPassword(inputUser.PasswordHash))
                {
                    Form1 mainForm = new Form1();
                    mainForm.Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show("Невірний логін та пароль", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Registration registrationForm = new Registration(_userProvider);
            registrationForm.ShowDialog();
        }
    }
}
