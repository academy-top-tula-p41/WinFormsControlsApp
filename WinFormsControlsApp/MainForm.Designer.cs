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
            textBoxSingleLine = new TextBox();
            textBoxMultiLines = new TextBox();
            checkBoxRussian = new CheckBox();
            checkBoxEnglish = new CheckBox();
            checkBoxFrance = new CheckBox();
            labelLanguage = new Label();
            radioButtonMale = new RadioButton();
            radioButtonFemale = new RadioButton();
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
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(radioButtonFemale);
            Controls.Add(radioButtonMale);
            Controls.Add(labelLanguage);
            Controls.Add(checkBoxFrance);
            Controls.Add(checkBoxEnglish);
            Controls.Add(checkBoxRussian);
            Controls.Add(textBoxMultiLines);
            Controls.Add(textBoxSingleLine);
            Name = "MainForm";
            Text = "Controls Form";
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
    }
}
