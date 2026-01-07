using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FileMover
{
    public partial class Form1 : Form
    {
        private readonly string destinationFolder;

        public Form1()
        {
            InitializeComponent();
            // Set the destination folder to a constant path on the desktop
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            destinationFolder = Path.Combine(desktopPath, "FileMoverModified");

            // Ensure the destination folder exists
            if (!Directory.Exists(destinationFolder))
            {
                Directory.CreateDirectory(destinationFolder);
            }


        }

        private void btnSelectSource_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtSourceFolder.Text = fbd.SelectedPath;
                }
            }
        }

        private void btnMoveFiles_Click(object sender, EventArgs e)
        {
            string sourceFolder = txtSourceFolder.Text;
            int HoursToBecheck = Convert.ToInt32(txthours.Text);

            // Extract the folder name from the source folder path
            string folderName = Path.GetFileName(sourceFolder);
            string destinationFolder = Path.Combine(Path.GetDirectoryName(sourceFolder), $"{folderName.Substring(0, 6)}_{DateTime.Now:dd-MM-yyyy}");

            string logFilePath = Path.Combine(destinationFolder, "recently_modified_files.txt");

            try
            {
                if (!Directory.Exists(sourceFolder))
                {
                    lblStatus.Text = $"Source folder does not exist: {sourceFolder}";
                    return;
                }

                // Create the destination folder if it doesn't exist
                Directory.CreateDirectory(destinationFolder);

                DateTime currentTime = DateTime.Now;


                // Get all files in the source folder and its subdirectories
                var recentlyModifiedFiles = Directory.GetFiles(sourceFolder, "*.*", SearchOption.AllDirectories)
                    .Where(file => (currentTime - File.GetLastWriteTime(file)).TotalHours < HoursToBecheck)
                    .Where(file =>
                        file.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) ||
                        file.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) ||
                        file.EndsWith(".js", StringComparison.OrdinalIgnoreCase) ||
                        file.EndsWith(".cshtml", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                //.pdb,vsidx,.suo,.json
                using (StreamWriter logFile = new StreamWriter(logFilePath, true))
                {
                    logFile.WriteLine("=====================================================");
                    logFile.WriteLine($"{DateTime.Now}: Recently modified files");

                    foreach (var file in recentlyModifiedFiles)
                    {
                        // Determine the destination file path
                        string destFile = Path.Combine(destinationFolder, Path.GetFileName(file));

                        // Copy the file to the destination, overwriting if it already exists
                        File.Copy(file, destFile, true); // 'true' to overwrite

                        // Log the destination file path
                        logFile.WriteLine(file);
                    }

                    logFile.WriteLine("=====================================================");
                }

                lblStatus.Text = $"Files copied successfully At: {destinationFolder}";

                if(!string.IsNullOrEmpty(destinationFolder))
                {
                    // Open the destination folder
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = destinationFolder,
                        UseShellExecute = true // This is important to open the folder in the file explorer
                    });
                }
              
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"An error occurred: {ex.Message}";
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // Clear the text fields
            txtSourceFolder.Clear();
            txthours.Clear();

            // Reset the status label
            lblStatus.Text = string.Empty;
        }
    }

}
