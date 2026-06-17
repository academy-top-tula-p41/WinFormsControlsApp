namespace WinFormsControlsApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            textBoxSingleLine = new TextBox();
            textBoxMultiLines = new TextBox();
            checkBoxRussian = new CheckBox();
            checkBoxEnglish = new CheckBox();
            checkBoxFrance = new CheckBox();
            labelLanguage = new Label();
            radioButtonMale = new RadioButton();
            radioButtonFemale = new RadioButton();
            labelGender = new Label();
            listBoxCities = new ListBox();
            labelSelectedCity = new Label();
            textBoxNewCity = new TextBox();
            buttonAddCity = new Button();
            buttonRemoveCity = new Button();
            comboBoxCities = new ComboBox();
            numericUpDown = new NumericUpDown();
            trackBar1 = new TrackBar();
            labelTrackBar = new Label();
            progressBar = new ProgressBar();
            buttonStartProgress = new Button();
            timerProgress = new System.Windows.Forms.Timer(components);
            dateTimePicker1 = new DateTimePicker();
            monthCalendar1 = new MonthCalendar();
            ((System.ComponentModel.ISupportInitialize)numericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            SuspendLayout();
            // 
            // textBoxSingleLine
            // 
            textBoxSingleLine.Font = new Font("Segoe UI", 16F);
            textBoxSingleLine.Location = new Point(25, 24);
            textBoxSingleLine.Name = "textBoxSingleLine";
            textBoxSingleLine.Size = new Size(310, 36);
            textBoxSingleLine.TabIndex = 0;
            // 
            // textBoxMultiLines
            // 
            textBoxMultiLines.AcceptsTab = true;
            textBoxMultiLines.Font = new Font("Segoe UI", 16F);
            textBoxMultiLines.Location = new Point(25, 80);
            textBoxMultiLines.Multiline = true;
            textBoxMultiLines.Name = "textBoxMultiLines";
            textBoxMultiLines.ScrollBars = ScrollBars.Both;
            textBoxMultiLines.Size = new Size(310, 142);
            textBoxMultiLines.TabIndex = 1;
            textBoxMultiLines.WordWrap = false;
            // 
            // checkBoxRussian
            // 
            checkBoxRussian.AutoSize = true;
            checkBoxRussian.Font = new Font("Segoe UI", 16F);
            checkBoxRussian.Location = new Point(25, 294);
            checkBoxRussian.Name = "checkBoxRussian";
            checkBoxRussian.Size = new Size(103, 34);
            checkBoxRussian.TabIndex = 2;
            checkBoxRussian.Text = "Russian";
            checkBoxRussian.ThreeState = true;
            checkBoxRussian.UseVisualStyleBackColor = true;
            checkBoxRussian.CheckedChanged += checkBoxRussian_CheckedChanged;
            // 
            // checkBoxEnglish
            // 
            checkBoxEnglish.AutoSize = true;
            checkBoxEnglish.Font = new Font("Segoe UI", 16F);
            checkBoxEnglish.Location = new Point(25, 334);
            checkBoxEnglish.Name = "checkBoxEnglish";
            checkBoxEnglish.Size = new Size(99, 34);
            checkBoxEnglish.TabIndex = 2;
            checkBoxEnglish.Text = "English";
            checkBoxEnglish.UseVisualStyleBackColor = true;
            checkBoxEnglish.CheckedChanged += checkBoxRussian_CheckedChanged;
            // 
            // checkBoxFrance
            // 
            checkBoxFrance.AutoSize = true;
            checkBoxFrance.Font = new Font("Segoe UI", 16F);
            checkBoxFrance.Location = new Point(25, 374);
            checkBoxFrance.Name = "checkBoxFrance";
            checkBoxFrance.Size = new Size(96, 34);
            checkBoxFrance.TabIndex = 2;
            checkBoxFrance.Text = "France";
            checkBoxFrance.UseVisualStyleBackColor = true;
            checkBoxFrance.CheckedChanged += checkBoxRussian_CheckedChanged;
            // 
            // labelLanguage
            // 
            labelLanguage.AutoSize = true;
            labelLanguage.Font = new Font("Segoe UI", 16F);
            labelLanguage.Location = new Point(25, 248);
            labelLanguage.Name = "labelLanguage";
            labelLanguage.Size = new Size(71, 30);
            labelLanguage.TabIndex = 3;
            labelLanguage.Text = "label1";
            // 
            // radioButtonMale
            // 
            radioButtonMale.AutoSize = true;
            radioButtonMale.Font = new Font("Segoe UI", 16F);
            radioButtonMale.Location = new Point(224, 294);
            radioButtonMale.Name = "radioButtonMale";
            radioButtonMale.Size = new Size(79, 34);
            radioButtonMale.TabIndex = 4;
            radioButtonMale.TabStop = true;
            radioButtonMale.Text = "Male";
            radioButtonMale.UseVisualStyleBackColor = true;
            radioButtonMale.CheckedChanged += radioButtonMale_CheckedChanged;
            // 
            // radioButtonFemale
            // 
            radioButtonFemale.AutoSize = true;
            radioButtonFemale.Font = new Font("Segoe UI", 16F);
            radioButtonFemale.Location = new Point(224, 334);
            radioButtonFemale.Name = "radioButtonFemale";
            radioButtonFemale.Size = new Size(101, 34);
            radioButtonFemale.TabIndex = 4;
            radioButtonFemale.TabStop = true;
            radioButtonFemale.Text = "Female";
            radioButtonFemale.UseVisualStyleBackColor = true;
            radioButtonFemale.CheckedChanged += radioButtonMale_CheckedChanged;
            // 
            // labelGender
            // 
            labelGender.AutoSize = true;
            labelGender.Font = new Font("Segoe UI", 16F);
            labelGender.Location = new Point(224, 248);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(71, 30);
            labelGender.TabIndex = 3;
            labelGender.Text = "label1";
            // 
            // listBoxCities
            // 
            listBoxCities.Font = new Font("Segoe UI", 16F);
            listBoxCities.FormattingEnabled = true;
            listBoxCities.ItemHeight = 30;
            listBoxCities.Location = new Point(384, 115);
            listBoxCities.Name = "listBoxCities";
            listBoxCities.SelectionMode = SelectionMode.MultiExtended;
            listBoxCities.Size = new Size(226, 184);
            listBoxCities.TabIndex = 5;
            listBoxCities.SelectedIndexChanged += listBoxCities_SelectedIndexChanged;
            // 
            // labelSelectedCity
            // 
            labelSelectedCity.AutoSize = true;
            labelSelectedCity.Font = new Font("Segoe UI", 16F);
            labelSelectedCity.Location = new Point(384, 24);
            labelSelectedCity.Name = "labelSelectedCity";
            labelSelectedCity.Size = new Size(71, 30);
            labelSelectedCity.TabIndex = 3;
            labelSelectedCity.Text = "label1";
            // 
            // textBoxNewCity
            // 
            textBoxNewCity.Font = new Font("Segoe UI", 16F);
            textBoxNewCity.Location = new Point(384, 73);
            textBoxNewCity.Name = "textBoxNewCity";
            textBoxNewCity.Size = new Size(226, 36);
            textBoxNewCity.TabIndex = 0;
            textBoxNewCity.TextChanged += textBoxNewCity_TextChanged;
            // 
            // buttonAddCity
            // 
            buttonAddCity.Font = new Font("Segoe UI", 16F);
            buttonAddCity.Location = new Point(632, 73);
            buttonAddCity.Name = "buttonAddCity";
            buttonAddCity.Size = new Size(156, 36);
            buttonAddCity.TabIndex = 6;
            buttonAddCity.Text = "Add City";
            buttonAddCity.UseVisualStyleBackColor = true;
            buttonAddCity.Click += buttonAddCity_Click;
            // 
            // buttonRemoveCity
            // 
            buttonRemoveCity.Font = new Font("Segoe UI", 16F);
            buttonRemoveCity.Location = new Point(632, 129);
            buttonRemoveCity.Name = "buttonRemoveCity";
            buttonRemoveCity.Size = new Size(156, 36);
            buttonRemoveCity.TabIndex = 6;
            buttonRemoveCity.Text = "Remove City";
            buttonRemoveCity.UseVisualStyleBackColor = true;
            buttonRemoveCity.Click += buttonRemoveCity_Click;
            // 
            // comboBoxCities
            // 
            comboBoxCities.Font = new Font("Segoe UI", 16F);
            comboBoxCities.FormattingEnabled = true;
            comboBoxCities.Location = new Point(384, 321);
            comboBoxCities.Name = "comboBoxCities";
            comboBoxCities.Size = new Size(226, 38);
            comboBoxCities.TabIndex = 7;
            // 
            // numericUpDown
            // 
            numericUpDown.Font = new Font("Segoe UI", 16F);
            numericUpDown.Increment = new decimal(new int[] { 3, 0, 0, 0 });
            numericUpDown.Location = new Point(384, 385);
            numericUpDown.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numericUpDown.Minimum = new decimal(new int[] { 10, 0, 0, int.MinValue });
            numericUpDown.Name = "numericUpDown";
            numericUpDown.Size = new Size(226, 36);
            numericUpDown.TabIndex = 8;
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(384, 441);
            trackBar1.Maximum = 50;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(226, 45);
            trackBar1.TabIndex = 9;
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // labelTrackBar
            // 
            labelTrackBar.AutoSize = true;
            labelTrackBar.Font = new Font("Segoe UI", 16F);
            labelTrackBar.Location = new Point(632, 441);
            labelTrackBar.Name = "labelTrackBar";
            labelTrackBar.Size = new Size(71, 30);
            labelTrackBar.TabIndex = 3;
            labelTrackBar.Text = "label1";
            // 
            // progressBar
            // 
            progressBar.Location = new Point(384, 500);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(226, 43);
            progressBar.TabIndex = 10;
            // 
            // buttonStartProgress
            // 
            buttonStartProgress.Font = new Font("Segoe UI", 16F);
            buttonStartProgress.Location = new Point(643, 500);
            buttonStartProgress.Name = "buttonStartProgress";
            buttonStartProgress.Size = new Size(190, 43);
            buttonStartProgress.TabIndex = 11;
            buttonStartProgress.Text = "Start Progress";
            buttonStartProgress.UseVisualStyleBackColor = true;
            buttonStartProgress.Click += buttonStartProgress_Click;
            // 
            // timerProgress
            // 
            timerProgress.Interval = 1000;
            timerProgress.Tick += timerProgress_Tick;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Segoe UI", 16F);
            dateTimePicker1.Location = new Point(643, 210);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(231, 36);
            dateTimePicker1.TabIndex = 12;
            // 
            // monthCalendar1
            // 
            monthCalendar1.Location = new Point(669, 259);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 13;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1095, 595);
            Controls.Add(monthCalendar1);
            Controls.Add(dateTimePicker1);
            Controls.Add(buttonStartProgress);
            Controls.Add(progressBar);
            Controls.Add(trackBar1);
            Controls.Add(numericUpDown);
            Controls.Add(comboBoxCities);
            Controls.Add(buttonRemoveCity);
            Controls.Add(buttonAddCity);
            Controls.Add(listBoxCities);
            Controls.Add(radioButtonFemale);
            Controls.Add(radioButtonMale);
            Controls.Add(labelSelectedCity);
            Controls.Add(labelTrackBar);
            Controls.Add(labelGender);
            Controls.Add(labelLanguage);
            Controls.Add(checkBoxFrance);
            Controls.Add(checkBoxEnglish);
            Controls.Add(checkBoxRussian);
            Controls.Add(textBoxMultiLines);
            Controls.Add(textBoxNewCity);
            Controls.Add(textBoxSingleLine);
            Name = "MainForm";
            Text = "Controls Form";
            ((System.ComponentModel.ISupportInitialize)numericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxSingleLine;
        private TextBox textBoxMultiLines;
        private CheckBox checkBoxRussian;
        private CheckBox checkBoxEnglish;
        private CheckBox checkBoxFrance;
        private Label labelLanguage;
        private RadioButton radioButtonMale;
        private RadioButton radioButtonFemale;
        private Label labelGender;
        private ListBox listBoxCities;
        private Label labelSelectedCity;
        private TextBox textBoxNewCity;
        private Button buttonAddCity;
        private Button buttonRemoveCity;
        private ComboBox comboBoxCities;
        private NumericUpDown numericUpDown;
        private TrackBar trackBar1;
        private Label labelTrackBar;
        private ProgressBar progressBar;
        private Button buttonStartProgress;
        private System.Windows.Forms.Timer timerProgress;
        private DateTimePicker dateTimePicker1;
        private MonthCalendar monthCalendar1;
    }
}
