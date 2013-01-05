namespace HHGFotoApp
{
	partial class MainForm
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
			this.scanButton = new System.Windows.Forms.Button();
			this.progressBar1 = new System.Windows.Forms.ProgressBar();
			this.mainTree = new System.Windows.Forms.TreeView();
			this.errorTextBox = new System.Windows.Forms.TextBox();
			this.archiveGroup = new System.Windows.Forms.GroupBox();
			this.errorGroup = new System.Windows.Forms.GroupBox();
			this.saveButton = new System.Windows.Forms.Button();
			this.archiveGroup.SuspendLayout();
			this.errorGroup.SuspendLayout();
			this.SuspendLayout();
			// 
			// scanButton
			// 
			this.scanButton.Location = new System.Drawing.Point(12, 12);
			this.scanButton.Name = "scanButton";
			this.scanButton.Size = new System.Drawing.Size(75, 23);
			this.scanButton.TabIndex = 0;
			this.scanButton.Text = "Scan";
			this.scanButton.UseVisualStyleBackColor = true;
			this.scanButton.Click += new System.EventHandler(this.scanButton_Click);
			// 
			// progressBar1
			// 
			this.progressBar1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.progressBar1.Location = new System.Drawing.Point(93, 12);
			this.progressBar1.Name = "progressBar1";
			this.progressBar1.Size = new System.Drawing.Size(718, 23);
			this.progressBar1.TabIndex = 2;
			// 
			// mainTree
			// 
			this.mainTree.Dock = System.Windows.Forms.DockStyle.Fill;
			this.mainTree.Location = new System.Drawing.Point(3, 16);
			this.mainTree.Name = "mainTree";
			this.mainTree.Size = new System.Drawing.Size(419, 394);
			this.mainTree.TabIndex = 3;
			// 
			// errorTextBox
			// 
			this.errorTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
			this.errorTextBox.Location = new System.Drawing.Point(3, 16);
			this.errorTextBox.Multiline = true;
			this.errorTextBox.Name = "errorTextBox";
			this.errorTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
			this.errorTextBox.Size = new System.Drawing.Size(438, 394);
			this.errorTextBox.TabIndex = 4;
			// 
			// archiveGroup
			// 
			this.archiveGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
			this.archiveGroup.Controls.Add(this.mainTree);
			this.archiveGroup.Location = new System.Drawing.Point(12, 41);
			this.archiveGroup.Name = "archiveGroup";
			this.archiveGroup.Size = new System.Drawing.Size(425, 413);
			this.archiveGroup.TabIndex = 5;
			this.archiveGroup.TabStop = false;
			this.archiveGroup.Text = "Archief";
			// 
			// errorGroup
			// 
			this.errorGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.errorGroup.Controls.Add(this.errorTextBox);
			this.errorGroup.Location = new System.Drawing.Point(443, 41);
			this.errorGroup.Name = "errorGroup";
			this.errorGroup.Size = new System.Drawing.Size(444, 413);
			this.errorGroup.TabIndex = 6;
			this.errorGroup.TabStop = false;
			this.errorGroup.Text = "Fouten";
			// 
			// saveButton
			// 
			this.saveButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.saveButton.Enabled = false;
			this.saveButton.Location = new System.Drawing.Point(817, 12);
			this.saveButton.Name = "saveButton";
			this.saveButton.Size = new System.Drawing.Size(70, 23);
			this.saveButton.TabIndex = 7;
			this.saveButton.Text = "Opslaan";
			this.saveButton.UseVisualStyleBackColor = true;
			this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(899, 466);
			this.Controls.Add(this.saveButton);
			this.Controls.Add(this.errorGroup);
			this.Controls.Add(this.archiveGroup);
			this.Controls.Add(this.progressBar1);
			this.Controls.Add(this.scanButton);
			this.Name = "MainForm";
			this.Text = "Form1";
			this.archiveGroup.ResumeLayout(false);
			this.errorGroup.ResumeLayout(false);
			this.errorGroup.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button scanButton;
		private System.Windows.Forms.ProgressBar progressBar1;
		private System.Windows.Forms.TreeView mainTree;
		private System.Windows.Forms.TextBox errorTextBox;
		private System.Windows.Forms.GroupBox archiveGroup;
		private System.Windows.Forms.GroupBox errorGroup;
		private System.Windows.Forms.Button saveButton;
	}
}

