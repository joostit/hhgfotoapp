using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace HHGFotoApp
{
	public partial class MainForm : Form
	{

		private const string XslFileName = "HtmlView.xslt";
		public MainForm()
		{
			InitializeComponent();
		}

		private void scanButton_Click(object sender, EventArgs e)
		{
			using(FolderBrowserDialog diag = new FolderBrowserDialog())
			{
				DialogResult res = diag.ShowDialog();
				string path = diag.SelectedPath;
				diag.Dispose();
				if (res == System.Windows.Forms.DialogResult.OK)
				{
					Archive arch = analyzeFolders(path);
					saveArchive(arch);
					fillTreeView(arch);
				}
			}
		}


		private void saveArchive(Archive arch)
		{
			SaveFileDialog diag = new SaveFileDialog();
			diag.Filter = "xml files (*.xml)|*.xml|All files (*.*)|*.*";
			diag.CheckPathExists = true;
			diag.OverwritePrompt = true;
			DialogResult res = diag.ShowDialog();
			String path = diag.FileName;
			diag.Dispose();
			if (res == System.Windows.Forms.DialogResult.OK)
			{
				string xslSourcepath = Path.GetDirectoryName(Application.ExecutablePath) + "\\" + XslFileName;
				string xslDestPath = Path.GetDirectoryName(path) + "\\" + XslFileName;
				arch.saveAsXml(path);
				File.Copy(xslSourcepath, xslDestPath,true); 
			}

		}


		private Archive analyzeFolders(string rootPath)
		{
			ArchiveAnalyzer analyzer = new ArchiveAnalyzer();
			Archive arch = analyzer.analyze(rootPath);
			return arch;
		}


		private void fillTreeView(Archive arch)
		{
			mainTree.Nodes.Clear();
			mainTree.BeginUpdate();
			TreeNode node;

			foreach (ArchivedYear year in arch.Years)
			{
				node = createYearTreeNode(year);
				mainTree.Nodes.Add(node);
			}

			mainTree.EndUpdate();
		}


		private TreeNode createYearTreeNode(ArchivedYear year)
		{
			TreeNode yearNode;
			TreeNode groupNode;
			yearNode = new TreeNode(year.ToString());
			yearNode.Tag = year;

			foreach (ArchivedGroup group in year.Groups)
			{
				groupNode = createGroupNode(group);
				yearNode.Nodes.Add(groupNode);
			}

			return yearNode;
		}

		private TreeNode createGroupNode(ArchivedGroup group)
		{
			TreeNode groupNode;
			TreeNode activityNode;
			groupNode = new TreeNode(group.ToString());
			groupNode.Tag = group;

			foreach (ArchivedActivity activity in group.Activities)
			{
				activityNode = createActivityNode(activity);
				groupNode.Nodes.Add(activityNode);
			}

			return groupNode;
		}


		private TreeNode createActivityNode(ArchivedActivity activity)
		{
			TreeNode activityNode = new TreeNode(activity.ToString());
			activityNode.Tag = activity;
			TreeNode albumNode;

			if (activity.Albums.Count == 0)
			{
				activityNode.Text += " (Empty)";
			}
			else
			{
				foreach (ArchivedAlbum album in activity.Albums)
				{
					if (album.IsRootAlbum)
					{
						activityNode.Text += " (" + album.PictureCount.ToString() + " items)";
					}
					else
					{
						albumNode = new TreeNode(album.ToString() + "( " + album.PictureCount.ToString() + " items)");
						albumNode.Tag = album.FolderPath;
						activityNode.Nodes.Add(albumNode);
					}
				}
			}
			return activityNode;
		}
	
	}
}
