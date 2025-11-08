using DemoLib;
using DemoLib.Models;
using SimpleDemoWin;
using System;
using System.Windows.Forms;

namespace DemoProject
{
    public partial class AuthorizeForm : Form
    {
        private UsersModel model_ = new UsersModel();

        public AuthorizeForm()
        {
            InitializeComponent();
        }

        private void AuthorizeForm_Load(object sender, EventArgs e)
        {
            LoginComboBox.DataSource = model_.GetAllLogins();
        }

        private void RunButton_Click(object sender, EventArgs e)
        {
            string login = LoginComboBox.SelectedItem.ToString();
            string password = PasswordTextBox.Text;

            User user = model_.Authorization(login, password);
            if (user != null)
            {
                MainForm mainForm = new MainForm(user);
                mainForm.Show();
                Hide();
            }
            else
            {
                MessageBox.Show("Вы не молодец, неверный пароль");
            }
        }

        private void previewButton_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm(null);
            mainForm.Show();
            Hide();
        }
    }
}
