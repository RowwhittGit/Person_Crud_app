using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Person_Crud_app;

namespace Person_Crud_app
{
    public partial class Form1 : Form
    {
        private readonly Services.PersonService _personService;

        public Form1()
        {
            InitializeComponent();
            _personService = new Services.PersonService();

            // Wire up events
            this.Load += Form1_Load;
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            txtSearch.TextChanged += TxtSearch_TextChanged;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadPersons();
        }

        private void LoadPersons(string search = "")
        {
            var persons = _personService.GetAllPersons();

            if (!string.IsNullOrWhiteSpace(search))
            {
                persons = persons
                    .Where(p => p.FullName.Contains(search, StringComparison.OrdinalIgnoreCase)
                             || p.Email.Contains(search, StringComparison.OrdinalIgnoreCase)
                             || p.Phone.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            dgvPersons.DataSource = persons;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (Form2 form2 = new Form2())
            {
                if (form2.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _personService.AddPerson(form2.PersonData);
                        LoadPersons();
                        MessageBox.Show("New person added successfully!",
                                        "Success",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvPersons.CurrentRow == null)
            {
                MessageBox.Show("Please select a person to update.");
                return;
            }

            var selectedPerson = (Person_Crud_app.Person)dgvPersons.CurrentRow.DataBoundItem;

            using (Form2 form2 = new Form2(selectedPerson))
            {
                if (form2.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _personService.UpdatePerson(form2.PersonData);
                        LoadPersons();
                        MessageBox.Show("Person updated successfully!",
                                        "Success",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPersons.CurrentRow == null)
            {
                MessageBox.Show("Please select a person to delete.");
                return;
            }

            var selectedPerson = (Person_Crud_app.Person)dgvPersons.CurrentRow.DataBoundItem;

            var confirm = MessageBox.Show($"Are you sure you want to delete {selectedPerson.FullName}?",
                                          "Confirm Delete",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _personService.DeletePerson(selectedPerson.Id);
                    LoadPersons();
                    MessageBox.Show("Person deleted successfully!",
                                    "Success",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadPersons(txtSearch.Text);
        }
    }
}
