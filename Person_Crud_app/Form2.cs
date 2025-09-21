using System;
using System.Windows.Forms;
using Person_Crud_app.Person_Crud_app;

namespace Person_Crud_app
{
    public partial class Form2 : Form
    {
        public Person_Crud_app.Person PersonData { get; private set; }

        private bool _isEditMode;

        // Constructor for Add
        public Form2()
        {
            InitializeComponent();
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
            _isEditMode = false;
            PersonData = new Person_Crud_app.Person();
        }

        // Constructor for Edit
        public Form2(Person_Crud_app.Person person) : this()
        {
            _isEditMode = true;
            PersonData = person;

            // Fill fields
            txtFullName.Text = person.FullName;
            txtAddress.Text = person.Address;
            txtEmail.Text = person.Email;
            txtPhone.Text = person.Phone;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                PersonData.FullName = txtFullName.Text.Trim();
                PersonData.Address = txtAddress.Text.Trim();
                PersonData.Email = txtEmail.Text.Trim();
                PersonData.Phone = txtPhone.Text.Trim();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
