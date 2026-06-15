namespace WinFormsControlsApp
{
    public partial class MainForm : Form
    {
        List<CheckBox> checkBoxes = new List<CheckBox>();
        public MainForm()
        {
            InitializeComponent();

            labelLanguage.Text = "";
            checkBoxes.Add(checkBoxRussian);
            checkBoxes.Add(checkBoxEnglish);
            checkBoxes.Add(checkBoxFrance);
        }

        private void checkBoxRussian_CheckedChanged(object sender, EventArgs e)
        {
            //if(sender is CheckBox checkBox)
            //{
            //    labelLanguage.Text = checkBox.Text;
            //}

            string checkeds = "";
            checkBoxes.ForEach(cb =>
            {
                if (cb.Checked)
                    checkeds += cb.Text + " ";
            });
            labelLanguage.Text = checkeds;
        }
    }
}

