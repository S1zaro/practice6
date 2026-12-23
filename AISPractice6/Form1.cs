using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Shared;

namespace AISPractice6
{
    public partial class Form1 : Form, IView
    {
        public event Action<EntityEventArgs> AddEmployeeEvent;
        public event Action<EntityEventArgs> AddInformationEvent;

        public event Action<EntityEventArgs> ChangeBankEvent;
        private DataDTO Data { get; set; }
        
        public Form1(DataDTO data)
        {
            InitializeComponent();
            Data = data;
            BankComboBox.Items.AddRange(data.ListBanks);
            BankComboBox.SelectedItem = BankComboBox.Items[0];
            EmployeeComboBox.Items.AddRange(data.ListPositions);
            EmployeeComboBox.SelectedItem = EmployeeComboBox.Items[0];
        }

        public void RedrawForm(DataDTO info)
        {
            EmployeeListView.Items.Clear();
            foreach (var employee in info.ListEmployees)
            {
                var item = new ListViewItem(employee.Id.ToString());
                item.SubItems.Add(employee.Name);
                item.SubItems.Add(employee.BankService.Name);
                item.SubItems.Add(employee.BaseSalary.ToString());
                item.SubItems.Add(employee.BankSalary.ToString());
                item.SubItems.Add(employee.Info);
                item.Tag = employee;
                EmployeeListView.Items.Add(item);
            }
        }

        private void AddEmployeeButton_Click(object sender, EventArgs e)
        {
            EntityEventArgs args = new EntityEventArgs(EmployeeComboBox.SelectedItem.ToString(), BankComboBox.SelectedItem.ToString());
            AddEmployeeEvent?.Invoke(args);
            Reset();
        }

        private void DegreeCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (DegreeCheckBox.Checked == true)
            {
                CheckFillDegree();
                ScienceFieldBox.Visible = true;
                ScienceFieldText.Visible = true;

                ThemeBox.Visible = true;
                ThemeText.Visible = true;

                YearBox.Visible = true;
                YearText.Visible = true;


                ChangeInfoAcademicButton.Visible = true;
            }
            else
            {
                AddEmployeeButton.Enabled = true;
                ScienceFieldBox.Visible = false;
                ScienceFieldText.Visible = false;

                ThemeBox.Visible = false;
                ThemeText.Visible = false;

                YearBox.Visible = false;
                YearText.Visible = false;

                ChangeInfoAcademicButton.Visible = false;
            }
        }

        private void EnglishCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (EnglishCheckBox.Checked == true)
            {
                CheckEnglishInfo();
                NameSertificateBox.Visible = true;
                NameSertificateText.Visible = true;

                DateSertificateBox.Visible = true;
                DateSertificateText.Visible = true;

                ChangeInfoEnglishButton.Visible = true;
            }
            else
            {
                AddEmployeeButton.Enabled = true;
                NameSertificateBox.Visible = false;
                NameSertificateText.Visible = false;

                DateSertificateBox.Visible = false;
                DateSertificateText.Visible = false;
                ChangeInfoEnglishButton.Visible = false;

            }
        }

        private void CheckFillDegree()
        {
            if (String.IsNullOrWhiteSpace(ScienceFieldBox.Text) || String.IsNullOrWhiteSpace(ThemeBox.Text) || String.IsNullOrWhiteSpace(YearBox.Text))
            {
                ChangeInfoAcademicButton.Enabled = false;
            }
            else
            {
                ChangeInfoAcademicButton.Enabled = true;
            }
        }

        private void CheckEnglishInfo()
        {
            if (String.IsNullOrWhiteSpace(NameSertificateBox.Text) || String.IsNullOrWhiteSpace(DateSertificateBox.Text))
            {
                ChangeInfoEnglishButton.Enabled = false;
            }
            else
            {
                ChangeInfoEnglishButton.Enabled = true;
            }
        }

        private void Reset()
        {
            BankComboBox.SelectedItem = BankComboBox.Items[0];
            EmployeeComboBox.SelectedItem = EmployeeComboBox.Items[0];
            EmployeeComboBox.Enabled = true;
            DegreeCheckBox.Checked = false;
            ScienceFieldBox.Text = "";
            ThemeBox.Text = "";
            YearBox.Text = "";

            EnglishCheckBox.Checked = false;
            NameSertificateBox.Text = "";
            DateSertificateBox.Text = "";

            ChangeInfoAcademicButton.Visible = false;
            ChangeInfoEnglishButton.Visible = false;
            EnglishCheckBox.Visible = false;
            DegreeCheckBox.Visible = false;
            AddEmployeeButton.Enabled = true;
        }

        private void YearBox_TextChanged(object sender, EventArgs e)
        {
            CheckFillDegree();
        }

        private void ThemeBox_TextChanged(object sender, EventArgs e)
        {
            CheckFillDegree();
        }

        private void ScienceFieldBox_TextChanged(object sender, EventArgs e)
        {
            CheckFillDegree();
        }

        private void NameSertificateBox_TextChanged(object sender, EventArgs e)
        {
            CheckEnglishInfo();
        }

        private void DateSertificateBox_TextChanged(object sender, EventArgs e)
        {
            CheckEnglishInfo();
        }

        private void EmployeeListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (EmployeeListView.SelectedItems.Count == 0)
            {
                DegreeCheckBox.Visible = false;
                DegreeCheckBox.Checked = false;
                EnglishCheckBox.Visible = false;
                EnglishCheckBox.Checked = false;
                EmployeeComboBox.Enabled = true;
                ChangeInfoAcademicButton.Visible = false;
                ChangeInfoEnglishButton.Visible = false;
                AddEmployeeButton.Enabled = true;
                return;
            }
            DegreeCheckBox.Visible = true;
            EnglishCheckBox.Visible = true;
            EmployeeComboBox.Enabled = false;
            AddEmployeeButton.Enabled = false;
        }

        private void ChangeInfoAcademicButton_Click(object sender, EventArgs e)
        {
            var employee = EmployeeListView.SelectedItems[0];
            if (employee.Tag is EmployeeDTO emp)
            {

                EntityEventArgs args = new EntityEventArgs(ScienceFieldBox.Text, ThemeBox.Text, YearBox.Text, emp);
                AddInformationEvent?.Invoke(args);
                Reset();
            }
        }

        private void ChangeInfoEnglishButton_Click(object sender, EventArgs e)
        {
            var employee = EmployeeListView.SelectedItems[0];
            if (employee.Tag is EmployeeDTO emp)
            {
                EntityEventArgs args = new EntityEventArgs(NameSertificateBox.Text, DateSertificateBox.Text, emp);
                AddInformationEvent?.Invoke(args);
                Reset();
            }
        }

        private void BankComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (EmployeeListView.SelectedItems.Count != 0)
            {
                var employee = EmployeeListView.SelectedItems[0];
                if (employee.Tag is EmployeeDTO emp)
                {
                    EntityEventArgs args = new EntityEventArgs(BankComboBox.Text, emp);
                    ChangeBankEvent?.Invoke(args);
                    Reset();
                }
            }
        }
    }
}
