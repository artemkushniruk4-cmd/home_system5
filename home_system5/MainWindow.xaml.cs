using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Win32;

namespace home_system5
{
    public partial class MainWindow : Window
    {
        public MainWindow() => InitializeComponent();

        private void SelectSource_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == true) txtSource.Text = ofd.FileName;
        }

        private void SelectDest_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            if (sfd.ShowDialog() == true) txtDest.Text = sfd.FileName;
        }

        private async void StartCopy_Click(object sender, RoutedEventArgs e)
        {
            string source = txtSource.Text;
            string dest = txtDest.Text;

            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(dest))
            {
                MessageBox.Show("Будь ласка, оберіть обидва шляхи.");
                return;
            }

            btnCopy.IsEnabled = false;
            lblStatus.Text = "Копіювання...";

            try
            {
                await Task.Run(() => CopyFileWithProgress(source, dest));
                lblStatus.Text = "Успішно завершено!";
                MessageBox.Show("Файл успішно скопійовано.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
                lblStatus.Text = "Сталася помилка";
            }
            finally
            {
                btnCopy.IsEnabled = true;
            }
        }

        private void CopyFileWithProgress(string source, string dest)
        {
            using (FileStream fsIn = new FileStream(source, FileMode.Open, FileAccess.Read))
            using (FileStream fsOut = new FileStream(dest, FileMode.Create, FileAccess.Write))
            {
                byte[] buffer = new byte[81920]; 
                int read;
                long totalRead = 0;
                long length = fsIn.Length;

                while ((read = fsIn.Read(buffer, 0, buffer.Length)) > 0)
                {
                    fsOut.Write(buffer, 0, read);
                    totalRead += read;

                    double percentage = (double)totalRead / length * 100;
                    Dispatcher.Invoke(() => pbCopy.Value = percentage);
                }
            }
        }
    }
}
