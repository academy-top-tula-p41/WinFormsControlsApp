namespace WinFormsControlsApp
{
    public partial class MainForm : Form
    {
        List<CheckBox> checkBoxes = new List<CheckBox>();
        List<string> cities = new()
        {
            "Москва", "Санкт Петербург", "Воронеж", "Тула", "Орел", "Калуга", "Казань", "Новосибирск"
        };
        public MainForm()
        {
            InitializeComponent();

            labelLanguage.Text = "";
            checkBoxes.Add(checkBoxRussian);
            checkBoxes.Add(checkBoxEnglish);
            checkBoxes.Add(checkBoxFrance);

            labelGender.Text = "";
            radioButtonMale.Checked = true;

            //listBoxCities.Items.AddRange(cities.ToArray());
            //comboBoxCities.Items.AddRange(cities.ToArray());

            listBoxCities.DataSource = cities;
            comboBoxCities.DataSource = cities;

            labelSelectedCity.Text = "";
            buttonAddCity.Enabled = false;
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

        private void radioButtonMale_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton radioButton)
            {
                labelGender.Text = radioButton.Text;
            }
        }

        private void listBoxCities_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxCities.SelectionMode == SelectionMode.One)
            {
                //labelSelectedCity.Text = cities[listBoxCities.SelectedIndex];
                labelSelectedCity.Text = listBoxCities.SelectedItem?.ToString();
            }
            else
            {
                string result = "";
                foreach (var cities in listBoxCities.SelectedItems)
                    result += cities.ToString() + " ";
                labelSelectedCity.Text = result;
            }
        }

        private void buttonAddCity_Click(object sender, EventArgs e)
        {
            //if (listBoxCities.SelectedItem is null)
            //{
            //    listBoxCities.Items.Add(textBoxNewCity.Text);
            //    listBoxCities.SelectedIndex = listBoxCities.Items.Count - 1;
            //}
            //else
            //{
            //    listBoxCities.Items
            //                 .Insert(listBoxCities.SelectedIndex + 1,
            //                        textBoxNewCity.Text);
            //    listBoxCities.SelectedIndex++;
            //}

            cities.Add(textBoxNewCity.Text);

            textBoxNewCity.Text = "";
        }

        private void textBoxNewCity_TextChanged(object sender, EventArgs e)
        {
            if (textBoxNewCity.Text.Trim().Length < 3)
                buttonAddCity.Enabled = false;
            else
                buttonAddCity.Enabled = true;
        }

        private void buttonRemoveCity_Click(object sender, EventArgs e)
        {
            if (listBoxCities.SelectedItem is null) return;

            if (listBoxCities.SelectionMode == SelectionMode.One)
                listBoxCities.Items.RemoveAt(listBoxCities.SelectedIndex);
            else
            {
                while (listBoxCities.SelectedItem is not null)
                    listBoxCities.Items.Remove(listBoxCities.SelectedItem);
            }
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            labelTrackBar.Text = trackBar1.Value.ToString();
        }

        private void buttonStartProgress_Click(object sender, EventArgs e)
        {
            //for(int v = 0; v <= 100; v++)
            //    progressBar.Value = v;
            if(!timerProgress.Enabled)
            {
                timerProgress.Start();
                buttonStartProgress.Text = "Stop Progress";
            }
            else
            {
                timerProgress.Stop();
                buttonStartProgress.Text = "Start Progress";
            }
            
        }

        private void timerProgress_Tick(object sender, EventArgs e)
        {
            if (progressBar.Value >= progressBar.Maximum)
                progressBar.Value = 0;

            progressBar.PerformStep();
        }
    }
}

