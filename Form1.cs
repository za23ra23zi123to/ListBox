using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        // Добавьте этот метод
        private void Form1_Load(object sender, EventArgs e)
        {
            // Ничего не делаем
        }

        private void SetupUI()
        {
            this.Text = "Список дел";
            this.Size = new Size(400, 500);

            var listBox = new ListBox { Location = new Point(20, 20), Size = new Size(340, 250), Font = new Font("Arial", 10) };
            var txtInput = new TextBox { Location = new Point(20, 290), Size = new Size(200, 20) };
            var btnAdd = new Button { Text = "Добавить", Location = new Point(230, 288), Size = new Size(75, 25) };
            var btnDelete = new Button { Text = "Удалить", Location = new Point(310, 288), Size = new Size(75, 25) };
            var btnDeleteAll = new Button { Text = "Удалить все", Location = new Point(230, 320), Size = new Size(75, 25) };
            var btnEdit = new Button { Text = "Изменить", Location = new Point(310, 320), Size = new Size(75, 25) };
            var btnToggle = new Button { Text = "Выполнить/Отменить", Location = new Point(20, 320), Size = new Size(130, 25) };

            btnAdd.Click += (s, e) => { if (!string.IsNullOrWhiteSpace(txtInput.Text)) listBox.Items.Add("☐ " + txtInput.Text); txtInput.Clear(); };
            btnDelete.Click += (s, e) => { if (listBox.SelectedItem != null) listBox.Items.RemoveAt(listBox.SelectedIndex); };
            btnDeleteAll.Click += (s, e) => listBox.Items.Clear();
            btnEdit.Click += (s, e) =>
            {
                if (listBox.SelectedItem != null && !string.IsNullOrWhiteSpace(txtInput.Text))
                {
                    string oldText = listBox.SelectedItem.ToString();
                    string status = oldText.StartsWith("☑") ? "☑ " : "☐ ";
                    listBox.Items[listBox.SelectedIndex] = status + txtInput.Text;
                    txtInput.Clear();
                }
            };
            btnToggle.Click += (s, e) =>
            {
                if (listBox.SelectedItem != null)
                {
                    string item = listBox.SelectedItem.ToString();
                    if (item.StartsWith("☐")) listBox.Items[listBox.SelectedIndex] = "☑ " + item.Substring(2);
                    else if (item.StartsWith("☑")) listBox.Items[listBox.SelectedIndex] = "☐ " + item.Substring(2);
                }
            };

            this.Controls.AddRange(new Control[] { listBox, txtInput, btnAdd, btnDelete, btnDeleteAll, btnEdit, btnToggle });
        }
    }
}