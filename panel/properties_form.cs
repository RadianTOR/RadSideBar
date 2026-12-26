// Created by Visual Studio 2022
// User: Amirzyanov M. H.( RadianTOR )
// Date: 2026
//
// Copyright (c) Amirzyanov M.H. ( amagsum@gmail.com ) All rights reserved.

using System;
using System.Windows.Forms;

namespace panel
{
    public partial class properties_form : Form
    {
        public SettingsClass props;
        public Form mainForm;
        public properties_form()
        {
            InitializeComponent();
        }

        private void properties_form_Load(object sender, EventArgs e)
        {


        }

        private void propertyGrid1_Click(object sender, EventArgs e)
        {

        }

        private void properties_form_Shown(object sender, EventArgs e)
        {
            //SettingsClass sc = new SettingsClass();
            propertyGrid1.SelectedObject = props;
            propertyGrid1.Refresh();
        }

        private void btnSave_Click(object sender, EventArgs e)
        { // SAVE SETTINGS
            if (mainForm is MainForm)
            {
                MainForm parentForm = (MainForm)mainForm;

                // 1. Сохраняем измененный объект props в XML-файл
                parentForm.SaveSettings(props);

                // 2. Вызываем метод обновления панели (если вы его добавили)
                parentForm.ApplyUpdatedSettings();

                MessageBox.Show("Settings saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Error: Main form reference is missing or invalid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
