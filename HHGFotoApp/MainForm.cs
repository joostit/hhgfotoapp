using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HHGFotoApp
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}

		private void scanButton_Click(object sender, EventArgs e)
		{
			using(FolderBrowserDialog diag = new FolderBrowserDialog())
			{
				DialogResult res = diag.ShowDialog();

				if (res == System.Windows.Forms.DialogResult.OK)
				{
					analyzeFolders(diag.SelectedPath);
				}
			}
		}


		private Archive analyzeFolders(string rootPath)
		{
			ArchiveAnalyzer analyzer = new ArchiveAnalyzer();
			Archive arch = analyzer.analyze(rootPath);
			return arch;
		}




	
	}
}
