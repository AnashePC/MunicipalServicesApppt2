using System;
using System.Windows.Forms;

namespace MunicipalServicesApp.Forms
{
    public class BaseForm : Form
    {
        protected void NavigateToForm(Form targetForm, Form currentForm)
        {
            try
            {
                targetForm.Show();
                currentForm.Hide();
                targetForm.FormClosed += (s, args) => currentForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Navigation error: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected void ReturnToMainMenu(Form currentForm)
        {
            try
            {
                MainForm mainForm = new MainForm();
                mainForm.Show();
                currentForm.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error returning to main menu: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}