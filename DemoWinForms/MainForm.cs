using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;
using ClientCard;
using DemoLib;
using DemoLib.Models.Clients;
using DemoLib.Presenters;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace SimpleDemoWin
{
    public partial class MainForm : Form
    {
        private List<Client> allClients_ = new List<Client>();
        private MySQLClientsModel model_;
        private User currentUser_ = null;

        public MainForm(User user)
        {
            InitializeComponent();

            currentUser_ = user;
            SetupAccessControls();
        }

        private void SetupAccessControls()
        {
            if (currentUser_ == null)
            {
                SetReadOnlyMode();
                return;
            }

            switch (Convert.ToString(currentUser_.Role).ToLower())
            {
                case "admin":
                    Card.Cursor = Cursors.Hand;
                    break;

                case "manager":
                    Card.DoubleClick -= Card_DoubleClick;
                    Card.Cursor = Cursors.Default;
                    break;

                case "client":
                    SetClientMode();
                    break;

                default:
                    SetReadOnlyMode();
                    break;
            }
        }

        private void SetReadOnlyMode()
        {
            AddButton.Enabled = false;
            RemoveButton.Enabled = false;
            EditButton.Enabled = false;

            Card.DoubleClick -= Card_DoubleClick;
            Card.Cursor = Cursors.Default;

            SearchByNameTextBox.Enabled = true;
            AlphabetComboBox.Enabled = true;
        }

        private void SetClientMode()
        {
            AddButton.Enabled = false;
            RemoveButton.Enabled = false;
            EditButton.Enabled = false;

            Card.DoubleClick -= Card_DoubleClick;
            Card.Cursor = Cursors.Default;

            SearchByNameTextBox.Enabled = true;
            AlphabetComboBox.Enabled = true;
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            model_ = new MySQLClientsModel();

            allClients_ = model_.ReadAllClients();
            ShowClients(allClients_);

            AttachDoubleClickToCardControls(Card);
        }

        private void ClientsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            var item = ClientsListBox.SelectedItem;
            if (item == null)
            {
                return;
            }

            Client client = item as Client;
            if (client == null)
            {
                return;
            }

            Card.ShowClientInfo(client);
        }

        private void ShowClients(List<Client> clients)
        {
            ClientsListBox.DataSource = null;
            ClientsListBox.Items.Clear();
            ClientsListBox.DataSource = clients;
            ClientsListBox.DisplayMember = "Name";
        }

        private void FilterAndSearch()
        {
            if (IsNotSettedFilterAndSearch())
            {
                ShowClients(allClients_);
                return;
            }

            string searchingText = SearchByNameTextBox.Text;
            string alphabetText = AlphabetComboBox.Text;

            List<Client> resultClients = new List<Client>();
            foreach (Client client in allClients_)
            {
                if ((String.IsNullOrEmpty(searchingText)
                     || client.Name.ToLower().Contains(searchingText.ToLower()))
                    && (String.IsNullOrEmpty(alphabetText)
                     || client.Name[0] == alphabetText[0]))
                {
                    resultClients.Add(client);
                }
            }

            ShowClients(resultClients);
        }

        private void SearchByNameTextBox_TextChanged(object sender, EventArgs e)
        {
            FilterAndSearch();
        }

        private bool IsNotSettedFilterAndSearch()
        {
            return string.IsNullOrEmpty(AlphabetComboBox.Text)
                        && string.IsNullOrEmpty(SearchByNameTextBox.Text);
        }

        private void AlphabetComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterAndSearch();
        }

        private void AlphabetComboBox_TextChanged(object sender, EventArgs e)
        {
            FilterAndSearch();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (currentUser_ == null ||
                (Convert.ToString(currentUser_.Role).ToLower() != "admin" &&
                 Convert.ToString(currentUser_.Role).ToLower() != "manager"))
            {
                MessageBox.Show("Недостаточно прав для добавления клиентов", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AddClientForm addForm = new AddClientForm(model_, 0, null);
            DialogResult result = addForm.ShowDialog();
            if (result == DialogResult.OK)
            {
                model_.AddClient(addForm.GetNewClient());
                allClients_.Clear();
                allClients_ = model_.ReadAllClients();
                ShowClients(allClients_);
            }
        }

        private void RemoveButton_Click(object sender, EventArgs e)
        {
            if (currentUser_ == null ||
                (Convert.ToString(currentUser_.Role).ToLower() != "admin" &&
                 Convert.ToString(currentUser_.Role).ToLower() != "manager"))
            {
                MessageBox.Show("Недостаточно прав для удаления клиентов", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var item = ClientsListBox.SelectedItem;
            if (item == null)
            {
                return;
            }

            Client client = item as Client;
            if (client == null)
            {
                return;
            }

            DialogResult result = MessageBox.Show($"Вы уверены, что хотите удалить клиента {client.Name}?", "Подтверждение удаления",
                                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                model_.RemoveClient(client);
                allClients_.Clear();
                allClients_ = model_.ReadAllClients();
                ShowClients(allClients_);
            }
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (currentUser_ == null ||
                (Convert.ToString(currentUser_.Role).ToLower() != "admin" &&
                 Convert.ToString(currentUser_.Role).ToLower() != "manager"))
            {
                MessageBox.Show("Недостаточно прав для редактирования клиентов", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var item = ClientsListBox.SelectedItem;
            if (item == null)
            {
                return;
            }

            Client client = item as Client;
            if (client == null)
            {
                return;
            }

            AddClientForm addForm = new AddClientForm(model_, 1, client);
            DialogResult result = addForm.ShowDialog();
            if (result == DialogResult.OK)
            {
                model_.EditClient(addForm.GetNewClient());
                allClients_.Clear();
                allClients_ = model_.ReadAllClients();
                ShowClients(allClients_);
            }
        }

        private void Card_DoubleClick(object sender, EventArgs e)
        {
            if (currentUser_ == null || Convert.ToString(currentUser_.Role).ToLower() != "admin")
            {
                MessageBox.Show("Недостаточно прав для просмотра заказов", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var item = ClientsListBox.SelectedItem;
            if (item == null)
            {
                return;
            }

            Client client = item as Client;
            if (client == null)
            {
                return;
            }

            ClientOrdersForm ordersForm = new ClientOrdersForm(client, model_);
            ordersForm.Text = "Заказы клиента " + client.Name;
            ordersForm.ShowDialog();
        }

        private void AttachDoubleClickToCardControls(Control container)
        {
            foreach (Control control in container.Controls)
            {
                control.DoubleClick += Card_DoubleClick;
                if (control.HasChildren)
                {
                    AttachDoubleClickToCardControls(control);
                }
            }
        }
    }
}