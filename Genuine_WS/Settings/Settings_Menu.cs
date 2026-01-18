using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Other_Transaction
{
    public partial class Settings_Menu : Form
    {
        public Settings_Menu()
        {
            InitializeComponent();
        }

        private Form activeForm = null;
        private void openSettingsForm(Form ChildForm)
        {
            if (activeForm != null)
                activeForm.Close();
            activeForm = ChildForm;
            ChildForm.TopLevel = false;
            ChildForm.FormBorderStyle = FormBorderStyle.None;
            ChildForm.Dock = DockStyle.Fill;
            panel_Settings.Controls.Add(ChildForm);
            panel_Settings.Tag = ChildForm;
            ChildForm.BringToFront();
            ChildForm.Show();

        }

        private void Merger_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "MEREGR";
            openSettingsForm(new Settings.Master_Merger());

            Sidepanel_Setting.Height = Merger.Height;
            Sidepanel_Setting.Top = Merger.Top;
            Sidepanel_Setting.BringToFront();
        }

        private void User_Master_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "USER MASTER";
            openSettingsForm(new Settings.User_Master());

            Sidepanel_Setting.Height = User_Master.Height;
            Sidepanel_Setting.Top = User_Master.Top;
            Sidepanel_Setting.BringToFront();
        }

        private void Rights_Master_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "RIGHTS MASTER";
            openSettingsForm(new Settings.Rights_Master());

            Sidepanel_Setting.Height = Rights_Master.Height;
            Sidepanel_Setting.Top = Rights_Master.Top;
            Sidepanel_Setting.BringToFront();
        }

        private void Branch_Master_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "BRANCH MASTER";
            openSettingsForm(new Settings.Branch_Master());

            Sidepanel_Setting.Height = Branch_Master.Height;
            Sidepanel_Setting.Top = Branch_Master.Top;
            Sidepanel_Setting.BringToFront();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "DATABASE BACKUP";
            openSettingsForm(new Common.Backup());

            Sidepanel_Setting.Height = BACKUP.Height;
            Sidepanel_Setting.Top = BACKUP.Top;
            Sidepanel_Setting.BringToFront();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "STICKER MASTER";
            openSettingsForm(new Genuine_WS.Settings.Sticker_Master());

            Sidepanel_Setting.Height = STICER_MASTER.Height;
            Sidepanel_Setting.Top = STICER_MASTER.Top;
            Sidepanel_Setting.BringToFront();
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "COLOR SETTINGS";
            openSettingsForm(new Genuine_WS.Settings.Color_settings());

            Sidepanel_Setting.Height = COLOR_SETTINGS.Height;
            Sidepanel_Setting.Top = COLOR_SETTINGS.Top;
            Sidepanel_Setting.BringToFront();
        }

        private void Settings_Menu_Load(object sender, EventArgs e)
        {
            Mainpanel.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["Panel_Color"].ToString());
   
        }

        private void button1_Click_3(object sender, EventArgs e)
        {

        }
    }
}
