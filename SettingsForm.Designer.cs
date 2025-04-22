using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace potion_master
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            comboBoxDifficulty = new System.Windows.Forms.ComboBox();
            numericUpDownSegments = new System.Windows.Forms.NumericUpDown();
            numericUpDownVials = new System.Windows.Forms.NumericUpDown();
            radioButtonLight = new System.Windows.Forms.RadioButton();
            radioButtonDark = new System.Windows.Forms.RadioButton();
            buttonOK = new System.Windows.Forms.Button();
            buttonCancel = new System.Windows.Forms.Button();
            labelDifficulty = new System.Windows.Forms.Label();
            labelSegments = new System.Windows.Forms.Label();
            labelVials = new System.Windows.Forms.Label();
            labelTheme = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDownSegments).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownVials).BeginInit();
            SuspendLayout();
            // 
            // comboBoxDifficulty
            // 
            comboBoxDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxDifficulty.Items.AddRange(new object[] { "Easy", "Medium", "Hard" });
            comboBoxDifficulty.Location = new System.Drawing.Point(150, 30);
            comboBoxDifficulty.Name = "comboBoxDifficulty";
            comboBoxDifficulty.Size = new System.Drawing.Size(288, 28);
            comboBoxDifficulty.TabIndex = 0;
            // 
            // numericUpDownSegments
            // 
            numericUpDownSegments.Location = new System.Drawing.Point(150, 70);
            numericUpDownSegments.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numericUpDownSegments.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDownSegments.Name = "numericUpDownSegments";
            numericUpDownSegments.Size = new System.Drawing.Size(288, 27);
            numericUpDownSegments.TabIndex = 1;
            numericUpDownSegments.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // numericUpDownVials
            // 
            numericUpDownVials.Location = new System.Drawing.Point(150, 110);
            numericUpDownVials.Maximum = new decimal(new int[] { 25, 0, 0, 0 });
            numericUpDownVials.Minimum = new decimal(new int[] { 4, 0, 0, 0 });
            numericUpDownVials.Name = "numericUpDownVials";
            numericUpDownVials.Size = new System.Drawing.Size(288, 27);
            numericUpDownVials.TabIndex = 2;
            numericUpDownVials.Value = new decimal(new int[] { 4, 0, 0, 0 });
            // 
            // radioButtonLight
            // 
            radioButtonLight.Location = new System.Drawing.Point(203, 148);
            radioButtonLight.Name = "radioButtonLight";
            radioButtonLight.Size = new System.Drawing.Size(75, 24);
            radioButtonLight.TabIndex = 3;
            radioButtonLight.Text = "Light";
            radioButtonLight.UseVisualStyleBackColor = true;
            // 
            // radioButtonDark
            // 
            radioButtonDark.Location = new System.Drawing.Point(328, 150);
            radioButtonDark.Name = "radioButtonDark";
            radioButtonDark.Size = new System.Drawing.Size(80, 24);
            radioButtonDark.TabIndex = 4;
            radioButtonDark.Text = "Dark";
            radioButtonDark.UseVisualStyleBackColor = true;
            radioButtonDark.CheckedChanged += radioButtonDark_CheckedChanged;
            // 
            // buttonOK
            // 
            buttonOK.Location = new System.Drawing.Point(271, 200);
            buttonOK.Name = "buttonOK";
            buttonOK.Size = new System.Drawing.Size(75, 30);
            buttonOK.TabIndex = 5;
            buttonOK.Text = "OK";
            buttonOK.UseVisualStyleBackColor = true;
            buttonOK.Click += buttonOK_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new System.Drawing.Point(104, 200);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new System.Drawing.Size(75, 30);
            buttonCancel.TabIndex = 6;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // labelDifficulty
            // 
            labelDifficulty.Location = new System.Drawing.Point(20, 33);
            labelDifficulty.Name = "labelDifficulty";
            labelDifficulty.Size = new System.Drawing.Size(100, 23);
            labelDifficulty.TabIndex = 7;
            labelDifficulty.Text = "Difficulty:";
            // 
            // labelSegments
            // 
            labelSegments.Location = new System.Drawing.Point(20, 70);
            labelSegments.Name = "labelSegments";
            labelSegments.Size = new System.Drawing.Size(100, 23);
            labelSegments.TabIndex = 8;
            labelSegments.Text = "Segments Count:";
            // 
            // labelVials
            // 
            labelVials.Location = new System.Drawing.Point(20, 110);
            labelVials.Name = "labelVials";
            labelVials.Size = new System.Drawing.Size(100, 23);
            labelVials.TabIndex = 9;
            labelVials.Text = "Vials Count:";
            // 
            // labelTheme
            // 
            labelTheme.Location = new System.Drawing.Point(20, 150);
            labelTheme.Name = "labelTheme";
            labelTheme.Size = new System.Drawing.Size(100, 23);
            labelTheme.TabIndex = 10;
            labelTheme.Text = "Color Theme:";
            // 
            // SettingsForm
            // 
            ClientSize = new System.Drawing.Size(482, 253);
            Controls.Add(comboBoxDifficulty);
            Controls.Add(numericUpDownSegments);
            Controls.Add(numericUpDownVials);
            Controls.Add(radioButtonLight);
            Controls.Add(radioButtonDark);
            Controls.Add(buttonOK);
            Controls.Add(buttonCancel);
            Controls.Add(labelDifficulty);
            Controls.Add(labelSegments);
            Controls.Add(labelVials);
            Controls.Add(labelTheme);
            Name = "SettingsForm";
            Text = "Potion Master - Settings";
            TopMost = true;
            ((System.ComponentModel.ISupportInitialize)numericUpDownSegments).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownVials).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxDifficulty;
        private System.Windows.Forms.NumericUpDown numericUpDownSegments;
        private System.Windows.Forms.NumericUpDown numericUpDownVials;
        private System.Windows.Forms.RadioButton radioButtonLight;
        private System.Windows.Forms.RadioButton radioButtonDark;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Label labelDifficulty;
        private System.Windows.Forms.Label labelSegments;
        private System.Windows.Forms.Label labelVials;
        private System.Windows.Forms.Label labelTheme;
    }
}
