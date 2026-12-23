namespace AISPractice6
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.EmployeeListView = new System.Windows.Forms.ListView();
            this.IDHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.PositionHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.BankHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SalaryHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SalaryProcHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.InfoHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.AddEmployeeButton = new System.Windows.Forms.Button();
            this.EmployeeComboBox = new System.Windows.Forms.ComboBox();
            this.BankComboBox = new System.Windows.Forms.ComboBox();
            this.PositionText = new System.Windows.Forms.Label();
            this.BankText = new System.Windows.Forms.Label();
            this.DegreeCheckBox = new System.Windows.Forms.CheckBox();
            this.EnglishCheckBox = new System.Windows.Forms.CheckBox();
            this.ScienceFieldText = new System.Windows.Forms.Label();
            this.ScienceFieldBox = new System.Windows.Forms.TextBox();
            this.YearBox = new System.Windows.Forms.TextBox();
            this.YearText = new System.Windows.Forms.Label();
            this.ThemeText = new System.Windows.Forms.Label();
            this.ThemeBox = new System.Windows.Forms.TextBox();
            this.DateSertificateText = new System.Windows.Forms.Label();
            this.NameSertificateBox = new System.Windows.Forms.TextBox();
            this.NameSertificateText = new System.Windows.Forms.Label();
            this.DateSertificateBox = new System.Windows.Forms.TextBox();
            this.ChangeInfoAcademicButton = new System.Windows.Forms.Button();
            this.ChangeInfoEnglishButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // EmployeeListView
            // 
            this.EmployeeListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.IDHeader,
            this.PositionHeader,
            this.BankHeader,
            this.SalaryHeader,
            this.SalaryProcHeader,
            this.InfoHeader});
            this.EmployeeListView.FullRowSelect = true;
            this.EmployeeListView.HideSelection = false;
            this.EmployeeListView.Location = new System.Drawing.Point(12, 12);
            this.EmployeeListView.MultiSelect = false;
            this.EmployeeListView.Name = "EmployeeListView";
            this.EmployeeListView.Size = new System.Drawing.Size(868, 282);
            this.EmployeeListView.TabIndex = 0;
            this.EmployeeListView.UseCompatibleStateImageBehavior = false;
            this.EmployeeListView.View = System.Windows.Forms.View.Details;
            this.EmployeeListView.SelectedIndexChanged += new System.EventHandler(this.EmployeeListView_SelectedIndexChanged);
            // 
            // IDHeader
            // 
            this.IDHeader.Text = "ID";
            this.IDHeader.Width = 25;
            // 
            // PositionHeader
            // 
            this.PositionHeader.Text = "Должность";
            this.PositionHeader.Width = 80;
            // 
            // BankHeader
            // 
            this.BankHeader.Text = "Банк";
            this.BankHeader.Width = 63;
            // 
            // SalaryHeader
            // 
            this.SalaryHeader.Text = "ЗП";
            this.SalaryHeader.Width = 50;
            // 
            // SalaryProcHeader
            // 
            this.SalaryProcHeader.Text = "С %";
            this.SalaryProcHeader.Width = 50;
            // 
            // InfoHeader
            // 
            this.InfoHeader.Text = "Доп. инфа";
            this.InfoHeader.Width = 310;
            // 
            // AddEmployeeButton
            // 
            this.AddEmployeeButton.Location = new System.Drawing.Point(28, 324);
            this.AddEmployeeButton.Name = "AddEmployeeButton";
            this.AddEmployeeButton.Size = new System.Drawing.Size(195, 106);
            this.AddEmployeeButton.TabIndex = 1;
            this.AddEmployeeButton.Text = "Нанять сотрудника";
            this.AddEmployeeButton.UseVisualStyleBackColor = true;
            this.AddEmployeeButton.Click += new System.EventHandler(this.AddEmployeeButton_Click);
            // 
            // EmployeeComboBox
            // 
            this.EmployeeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.EmployeeComboBox.FormattingEnabled = true;
            this.EmployeeComboBox.Location = new System.Drawing.Point(353, 330);
            this.EmployeeComboBox.Name = "EmployeeComboBox";
            this.EmployeeComboBox.Size = new System.Drawing.Size(121, 24);
            this.EmployeeComboBox.TabIndex = 8;
            // 
            // BankComboBox
            // 
            this.BankComboBox.FormattingEnabled = true;
            this.BankComboBox.Location = new System.Drawing.Point(515, 330);
            this.BankComboBox.Name = "BankComboBox";
            this.BankComboBox.Size = new System.Drawing.Size(121, 24);
            this.BankComboBox.TabIndex = 10;
            this.BankComboBox.SelectedIndexChanged += new System.EventHandler(this.BankComboBox_SelectedIndexChanged);
            // 
            // PositionText
            // 
            this.PositionText.AutoSize = true;
            this.PositionText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.PositionText.Location = new System.Drawing.Point(361, 307);
            this.PositionText.Name = "PositionText";
            this.PositionText.Size = new System.Drawing.Size(103, 20);
            this.PositionText.TabIndex = 11;
            this.PositionText.Text = "Должность";
            // 
            // BankText
            // 
            this.BankText.AutoSize = true;
            this.BankText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.BankText.Location = new System.Drawing.Point(552, 307);
            this.BankText.Name = "BankText";
            this.BankText.Size = new System.Drawing.Size(50, 20);
            this.BankText.TabIndex = 12;
            this.BankText.Text = "Банк";
            // 
            // DegreeCheckBox
            // 
            this.DegreeCheckBox.AutoSize = true;
            this.DegreeCheckBox.Location = new System.Drawing.Point(258, 377);
            this.DegreeCheckBox.Name = "DegreeCheckBox";
            this.DegreeCheckBox.Size = new System.Drawing.Size(195, 20);
            this.DegreeCheckBox.TabIndex = 13;
            this.DegreeCheckBox.Text = "Наличие ученой степени";
            this.DegreeCheckBox.UseVisualStyleBackColor = true;
            this.DegreeCheckBox.Visible = false;
            this.DegreeCheckBox.CheckedChanged += new System.EventHandler(this.DegreeCheckBox_CheckedChanged);
            // 
            // EnglishCheckBox
            // 
            this.EnglishCheckBox.AutoSize = true;
            this.EnglishCheckBox.Location = new System.Drawing.Point(496, 377);
            this.EnglishCheckBox.Name = "EnglishCheckBox";
            this.EnglishCheckBox.Size = new System.Drawing.Size(290, 20);
            this.EnglishCheckBox.TabIndex = 14;
            this.EnglishCheckBox.Text = "Знание английского уровня Intermediate";
            this.EnglishCheckBox.UseVisualStyleBackColor = true;
            this.EnglishCheckBox.Visible = false;
            this.EnglishCheckBox.CheckedChanged += new System.EventHandler(this.EnglishCheckBox_CheckedChanged);
            // 
            // ScienceFieldText
            // 
            this.ScienceFieldText.AutoSize = true;
            this.ScienceFieldText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.ScienceFieldText.Location = new System.Drawing.Point(288, 410);
            this.ScienceFieldText.Name = "ScienceFieldText";
            this.ScienceFieldText.Size = new System.Drawing.Size(133, 20);
            this.ScienceFieldText.TabIndex = 15;
            this.ScienceFieldText.Text = "Область науки";
            this.ScienceFieldText.Visible = false;
            // 
            // ScienceFieldBox
            // 
            this.ScienceFieldBox.Location = new System.Drawing.Point(298, 433);
            this.ScienceFieldBox.Name = "ScienceFieldBox";
            this.ScienceFieldBox.Size = new System.Drawing.Size(111, 22);
            this.ScienceFieldBox.TabIndex = 16;
            this.ScienceFieldBox.Visible = false;
            this.ScienceFieldBox.TextChanged += new System.EventHandler(this.ScienceFieldBox_TextChanged);
            // 
            // YearBox
            // 
            this.YearBox.Location = new System.Drawing.Point(298, 544);
            this.YearBox.Name = "YearBox";
            this.YearBox.Size = new System.Drawing.Size(111, 22);
            this.YearBox.TabIndex = 20;
            this.YearBox.Visible = false;
            this.YearBox.TextChanged += new System.EventHandler(this.YearBox_TextChanged);
            // 
            // YearText
            // 
            this.YearText.AutoSize = true;
            this.YearText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.YearText.Location = new System.Drawing.Point(300, 521);
            this.YearText.Name = "YearText";
            this.YearText.Size = new System.Drawing.Size(109, 20);
            this.YearText.TabIndex = 19;
            this.YearText.Text = "год защиты";
            this.YearText.Visible = false;
            // 
            // ThemeText
            // 
            this.ThemeText.AutoSize = true;
            this.ThemeText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.ThemeText.Location = new System.Drawing.Point(276, 464);
            this.ThemeText.Name = "ThemeText";
            this.ThemeText.Size = new System.Drawing.Size(166, 20);
            this.ThemeText.TabIndex = 18;
            this.ThemeText.Text = "Тема диссертации";
            this.ThemeText.Visible = false;
            // 
            // ThemeBox
            // 
            this.ThemeBox.Location = new System.Drawing.Point(298, 487);
            this.ThemeBox.Name = "ThemeBox";
            this.ThemeBox.Size = new System.Drawing.Size(111, 22);
            this.ThemeBox.TabIndex = 17;
            this.ThemeBox.Visible = false;
            this.ThemeBox.TextChanged += new System.EventHandler(this.ThemeBox_TextChanged);
            // 
            // DateSertificateText
            // 
            this.DateSertificateText.AutoSize = true;
            this.DateSertificateText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.DateSertificateText.Location = new System.Drawing.Point(573, 464);
            this.DateSertificateText.Name = "DateSertificateText";
            this.DateSertificateText.Size = new System.Drawing.Size(145, 20);
            this.DateSertificateText.TabIndex = 24;
            this.DateSertificateText.Text = "Дата получения";
            this.DateSertificateText.Visible = false;
            // 
            // NameSertificateBox
            // 
            this.NameSertificateBox.Location = new System.Drawing.Point(586, 433);
            this.NameSertificateBox.Name = "NameSertificateBox";
            this.NameSertificateBox.Size = new System.Drawing.Size(111, 22);
            this.NameSertificateBox.TabIndex = 23;
            this.NameSertificateBox.Visible = false;
            this.NameSertificateBox.TextChanged += new System.EventHandler(this.NameSertificateBox_TextChanged);
            // 
            // NameSertificateText
            // 
            this.NameSertificateText.AutoSize = true;
            this.NameSertificateText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.NameSertificateText.Location = new System.Drawing.Point(573, 410);
            this.NameSertificateText.Name = "NameSertificateText";
            this.NameSertificateText.Size = new System.Drawing.Size(134, 20);
            this.NameSertificateText.TabIndex = 22;
            this.NameSertificateText.Text = "Наименование";
            this.NameSertificateText.Visible = false;
            // 
            // DateSertificateBox
            // 
            this.DateSertificateBox.Location = new System.Drawing.Point(586, 487);
            this.DateSertificateBox.Name = "DateSertificateBox";
            this.DateSertificateBox.Size = new System.Drawing.Size(111, 22);
            this.DateSertificateBox.TabIndex = 25;
            this.DateSertificateBox.Visible = false;
            this.DateSertificateBox.TextChanged += new System.EventHandler(this.DateSertificateBox_TextChanged);
            // 
            // ChangeInfoAcademicButton
            // 
            this.ChangeInfoAcademicButton.Enabled = false;
            this.ChangeInfoAcademicButton.Location = new System.Drawing.Point(298, 588);
            this.ChangeInfoAcademicButton.Name = "ChangeInfoAcademicButton";
            this.ChangeInfoAcademicButton.Size = new System.Drawing.Size(108, 45);
            this.ChangeInfoAcademicButton.TabIndex = 26;
            this.ChangeInfoAcademicButton.Text = "Добавить информацию";
            this.ChangeInfoAcademicButton.UseVisualStyleBackColor = true;
            this.ChangeInfoAcademicButton.Visible = false;
            this.ChangeInfoAcademicButton.Click += new System.EventHandler(this.ChangeInfoAcademicButton_Click);
            // 
            // ChangeInfoEnglishButton
            // 
            this.ChangeInfoEnglishButton.Enabled = false;
            this.ChangeInfoEnglishButton.Location = new System.Drawing.Point(589, 521);
            this.ChangeInfoEnglishButton.Name = "ChangeInfoEnglishButton";
            this.ChangeInfoEnglishButton.Size = new System.Drawing.Size(108, 45);
            this.ChangeInfoEnglishButton.TabIndex = 27;
            this.ChangeInfoEnglishButton.Text = "Добавить информацию";
            this.ChangeInfoEnglishButton.UseVisualStyleBackColor = true;
            this.ChangeInfoEnglishButton.Visible = false;
            this.ChangeInfoEnglishButton.Click += new System.EventHandler(this.ChangeInfoEnglishButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(892, 645);
            this.Controls.Add(this.ChangeInfoEnglishButton);
            this.Controls.Add(this.ChangeInfoAcademicButton);
            this.Controls.Add(this.DateSertificateBox);
            this.Controls.Add(this.DateSertificateText);
            this.Controls.Add(this.NameSertificateBox);
            this.Controls.Add(this.NameSertificateText);
            this.Controls.Add(this.YearBox);
            this.Controls.Add(this.YearText);
            this.Controls.Add(this.ThemeText);
            this.Controls.Add(this.ThemeBox);
            this.Controls.Add(this.ScienceFieldBox);
            this.Controls.Add(this.ScienceFieldText);
            this.Controls.Add(this.EnglishCheckBox);
            this.Controls.Add(this.DegreeCheckBox);
            this.Controls.Add(this.BankText);
            this.Controls.Add(this.PositionText);
            this.Controls.Add(this.BankComboBox);
            this.Controls.Add(this.EmployeeComboBox);
            this.Controls.Add(this.AddEmployeeButton);
            this.Controls.Add(this.EmployeeListView);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView EmployeeListView;
        private System.Windows.Forms.Button AddEmployeeButton;
        private System.Windows.Forms.ColumnHeader IDHeader;
        private System.Windows.Forms.ColumnHeader PositionHeader;
        private System.Windows.Forms.ColumnHeader BankHeader;
        private System.Windows.Forms.ColumnHeader SalaryHeader;
        private System.Windows.Forms.ColumnHeader SalaryProcHeader;
        private System.Windows.Forms.ColumnHeader InfoHeader;
        private System.Windows.Forms.ComboBox EmployeeComboBox;
        private System.Windows.Forms.ComboBox BankComboBox;
        private System.Windows.Forms.Label PositionText;
        private System.Windows.Forms.Label BankText;
        private System.Windows.Forms.CheckBox DegreeCheckBox;
        private System.Windows.Forms.CheckBox EnglishCheckBox;
        private System.Windows.Forms.Label ScienceFieldText;
        private System.Windows.Forms.TextBox ScienceFieldBox;
        private System.Windows.Forms.TextBox YearBox;
        private System.Windows.Forms.Label YearText;
        private System.Windows.Forms.Label ThemeText;
        private System.Windows.Forms.TextBox ThemeBox;
        private System.Windows.Forms.Label DateSertificateText;
        private System.Windows.Forms.TextBox NameSertificateBox;
        private System.Windows.Forms.Label NameSertificateText;
        private System.Windows.Forms.TextBox DateSertificateBox;
        private System.Windows.Forms.Button ChangeInfoAcademicButton;
        private System.Windows.Forms.Button ChangeInfoEnglishButton;
    }
}

