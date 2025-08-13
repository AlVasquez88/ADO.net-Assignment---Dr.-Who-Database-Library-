namespace Lab5bW257238
{
    partial class ArchiveForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ArchiveForm));
            this.DoctorGroupBox = new System.Windows.Forms.GroupBox();
            this.DoctorComboBox = new System.Windows.Forms.ComboBox();
            this.InformationGroupBox = new System.Windows.Forms.GroupBox();
            this.InformationListBox = new System.Windows.Forms.ListBox();
            this.StatusLabel = new System.Windows.Forms.Label();
            this.SeriesArchivesLabel = new System.Windows.Forms.Label();
            this.DoctorPictureBox = new System.Windows.Forms.PictureBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.OptionToolStripDropDownButton = new System.Windows.Forms.ToolStripDropDownButton();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DoctorGroupBox.SuspendLayout();
            this.InformationGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DoctorPictureBox)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // DoctorGroupBox
            // 
            this.DoctorGroupBox.Controls.Add(this.DoctorComboBox);
            this.DoctorGroupBox.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.DoctorGroupBox.ForeColor = System.Drawing.Color.MediumTurquoise;
            this.DoctorGroupBox.Location = new System.Drawing.Point(40, 223);
            this.DoctorGroupBox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.DoctorGroupBox.Name = "DoctorGroupBox";
            this.DoctorGroupBox.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.DoctorGroupBox.Size = new System.Drawing.Size(221, 457);
            this.DoctorGroupBox.TabIndex = 0;
            this.DoctorGroupBox.TabStop = false;
            this.DoctorGroupBox.Text = "Select Doctor:";
            // 
            // DoctorComboBox
            // 
            this.DoctorComboBox.BackColor = System.Drawing.Color.SteelBlue;
            this.DoctorComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.DoctorComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DoctorComboBox.ForeColor = System.Drawing.Color.MediumTurquoise;
            this.DoctorComboBox.FormattingEnabled = true;
            this.DoctorComboBox.Location = new System.Drawing.Point(34, 24);
            this.DoctorComboBox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.DoctorComboBox.Name = "DoctorComboBox";
            this.DoctorComboBox.Size = new System.Drawing.Size(150, 33);
            this.DoctorComboBox.TabIndex = 0;
            this.DoctorComboBox.SelectedIndexChanged += new System.EventHandler(this.DoctorComboBox_SelectedIndexChanged);
            // 
            // InformationGroupBox
            // 
            this.InformationGroupBox.Controls.Add(this.InformationListBox);
            this.InformationGroupBox.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.InformationGroupBox.ForeColor = System.Drawing.Color.MediumTurquoise;
            this.InformationGroupBox.Location = new System.Drawing.Point(356, 223);
            this.InformationGroupBox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.InformationGroupBox.Name = "InformationGroupBox";
            this.InformationGroupBox.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.InformationGroupBox.Size = new System.Drawing.Size(1096, 457);
            this.InformationGroupBox.TabIndex = 0;
            this.InformationGroupBox.TabStop = false;
            this.InformationGroupBox.Text = "Selected Doctor\'s Information:";
            // 
            // InformationListBox
            // 
            this.InformationListBox.BackColor = System.Drawing.Color.SteelBlue;
            this.InformationListBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.InformationListBox.ForeColor = System.Drawing.Color.Gold;
            this.InformationListBox.FormattingEnabled = true;
            this.InformationListBox.ItemHeight = 25;
            this.InformationListBox.Location = new System.Drawing.Point(26, 24);
            this.InformationListBox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.InformationListBox.Name = "InformationListBox";
            this.InformationListBox.Size = new System.Drawing.Size(1046, 404);
            this.InformationListBox.TabIndex = 2;
            // 
            // StatusLabel
            // 
            this.StatusLabel.AutoSize = true;
            this.StatusLabel.ForeColor = System.Drawing.Color.MediumTurquoise;
            this.StatusLabel.Location = new System.Drawing.Point(36, 728);
            this.StatusLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.StatusLabel.Name = "StatusLabel";
            this.StatusLabel.Size = new System.Drawing.Size(399, 18);
            this.StatusLabel.TabIndex = 2;
            this.StatusLabel.Text = "Connecting to COMP10204W25_LAB5\'s Database...";
            // 
            // SeriesArchivesLabel
            // 
            this.SeriesArchivesLabel.AutoSize = true;
            this.SeriesArchivesLabel.Font = new System.Drawing.Font("Old English Text MT", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SeriesArchivesLabel.ForeColor = System.Drawing.Color.MediumTurquoise;
            this.SeriesArchivesLabel.Location = new System.Drawing.Point(158, 79);
            this.SeriesArchivesLabel.Name = "SeriesArchivesLabel";
            this.SeriesArchivesLabel.Size = new System.Drawing.Size(990, 95);
            this.SeriesArchivesLabel.TabIndex = 1;
            this.SeriesArchivesLabel.Text = "Doctor Who Series Archives";
            // 
            // DoctorPictureBox
            // 
            this.DoctorPictureBox.Image = global::Lab5bW257238.Properties.Resources.DoctorWho;
            this.DoctorPictureBox.Location = new System.Drawing.Point(1209, 35);
            this.DoctorPictureBox.Name = "DoctorPictureBox";
            this.DoctorPictureBox.Size = new System.Drawing.Size(243, 182);
            this.DoctorPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.DoctorPictureBox.TabIndex = 3;
            this.DoctorPictureBox.TabStop = false;
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.OptionToolStripDropDownButton});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1493, 27);
            this.toolStrip1.TabIndex = 4;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // OptionToolStripDropDownButton
            // 
            this.OptionToolStripDropDownButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.OptionToolStripDropDownButton.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem});
            this.OptionToolStripDropDownButton.Image = ((System.Drawing.Image)(resources.GetObject("OptionToolStripDropDownButton.Image")));
            this.OptionToolStripDropDownButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.OptionToolStripDropDownButton.Name = "OptionToolStripDropDownButton";
            this.OptionToolStripDropDownButton.Size = new System.Drawing.Size(34, 24);
            this.OptionToolStripDropDownButton.Text = "Options";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // ArchiveForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(1493, 777);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.DoctorPictureBox);
            this.Controls.Add(this.SeriesArchivesLabel);
            this.Controls.Add(this.StatusLabel);
            this.Controls.Add(this.InformationGroupBox);
            this.Controls.Add(this.DoctorGroupBox);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "ArchiveForm";
            this.Text = "Doctor Who Archives";
            this.Load += new System.EventHandler(this.ArchiveForm_Load);
            this.DoctorGroupBox.ResumeLayout(false);
            this.InformationGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DoctorPictureBox)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox DoctorGroupBox;
        private System.Windows.Forms.ComboBox DoctorComboBox;
        private System.Windows.Forms.GroupBox InformationGroupBox;
        private System.Windows.Forms.ListBox InformationListBox;
        private System.Windows.Forms.Label StatusLabel;
        private System.Windows.Forms.Label SeriesArchivesLabel;
        private System.Windows.Forms.PictureBox DoctorPictureBox;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripDropDownButton OptionToolStripDropDownButton;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
    }
}

