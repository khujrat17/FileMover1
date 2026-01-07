namespace FileMover
{
    partial class Form1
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

        private void InitializeComponent()
        {
            this.txtSourceFolder = new System.Windows.Forms.TextBox();
            this.btnSelectSource = new System.Windows.Forms.Button();
            this.btnMoveFiles = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txthours = new System.Windows.Forms.TextBox();
            this.lblHours = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtSourceFolder
            // 
            this.txtSourceFolder.Location = new System.Drawing.Point(12, 12);
            this.txtSourceFolder.Multiline = true;
            this.txtSourceFolder.Name = "txtSourceFolder";
            this.txtSourceFolder.Size = new System.Drawing.Size(400, 60);
            this.txtSourceFolder.TabIndex = 0;
            // 
            // btnSelectSource
            // 
            this.btnSelectSource.BackColor = System.Drawing.SystemColors.Info;
            this.btnSelectSource.Location = new System.Drawing.Point(12, 78);
            this.btnSelectSource.Name = "btnSelectSource";
            this.btnSelectSource.Size = new System.Drawing.Size(120, 30);
            this.btnSelectSource.TabIndex = 1;
            this.btnSelectSource.Text = "Select Source Folder";
            this.btnSelectSource.UseVisualStyleBackColor = false;
            this.btnSelectSource.Click += new System.EventHandler(this.btnSelectSource_Click);
            // 
            // btnMoveFiles
            // 
            this.btnMoveFiles.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnMoveFiles.Location = new System.Drawing.Point(142, 122);
            this.btnMoveFiles.Name = "btnMoveFiles";
            this.btnMoveFiles.Size = new System.Drawing.Size(120, 30);
            this.btnMoveFiles.TabIndex = 2;
            this.btnMoveFiles.Text = "Watch Files";
            this.btnMoveFiles.UseVisualStyleBackColor = false;
            this.btnMoveFiles.Click += new System.EventHandler(this.btnMoveFiles_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.Red;
            this.lblStatus.Location = new System.Drawing.Point(50, 180);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 13);
            this.lblStatus.TabIndex = 3;
            // 
            // txthours
            // 
            this.txthours.Location = new System.Drawing.Point(290, 87);
            this.txthours.Name = "txthours";
            this.txthours.Size = new System.Drawing.Size(100, 20);
            this.txthours.TabIndex = 4;
            // 
            // lblHours
            // 
            this.lblHours.AutoSize = true;
            this.lblHours.Location = new System.Drawing.Point(153, 90);
            this.lblHours.Name = "lblHours";
            this.lblHours.Size = new System.Drawing.Size(137, 13);
            this.lblHours.TabIndex = 5;
            this.lblHours.Text = "Add Hours To Check Files:-";
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.LightCoral;
            this.btnReset.Location = new System.Drawing.Point(290, 122);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(120, 30);
            this.btnReset.TabIndex = 6;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(424, 220);
            this.Controls.Add(this.lblHours);
            this.Controls.Add(this.txthours);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnMoveFiles);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnSelectSource);
            this.Controls.Add(this.txtSourceFolder);
            this.Name = "Form1";
            this.Text = "File Watcher";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.TextBox txtSourceFolder;
        private System.Windows.Forms.Button btnSelectSource;
        private System.Windows.Forms.Button btnMoveFiles;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txthours;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.Button btnReset;
    }
}

