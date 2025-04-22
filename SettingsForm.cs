using potion_master.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace potion_master
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
            LoadCurrentSettings();
        }

        private void LoadCurrentSettings()
        {
            comboBoxDifficulty.SelectedItem = Settings.Default.Difficulty;
            numericUpDownSegments.Value = Settings.Default.SegmentsCount;
            numericUpDownVials.Value = Settings.Default.VialsCount;
            radioButtonLight.Checked = Settings.Default.ColorTheme == "Light";
            radioButtonDark.Checked = Settings.Default.ColorTheme == "Dark";
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            bool settingsChanged = false;

            if (Settings.Default.Difficulty != comboBoxDifficulty.SelectedItem.ToString())
            {
                Settings.Default.Difficulty = comboBoxDifficulty.SelectedItem.ToString();
                settingsChanged = true;
            }

            if (Settings.Default.SegmentsCount != (int)numericUpDownSegments.Value)
            {
                Settings.Default.SegmentsCount = (int)numericUpDownSegments.Value;
                settingsChanged = true;
            }

            if (Settings.Default.VialsCount != (int)numericUpDownVials.Value)
            {
                Settings.Default.VialsCount = (int)numericUpDownVials.Value;
                settingsChanged = true;
            }

            string selectedTheme = radioButtonLight.Checked ? "Light" : "Dark";
            if (Settings.Default.ColorTheme != selectedTheme)
            {
                Settings.Default.ColorTheme = selectedTheme;
                settingsChanged = true;
            }

            if (settingsChanged)
                Settings.Default.Save();

            this.DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            Close();
        }

        private void radioButtonDark_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
