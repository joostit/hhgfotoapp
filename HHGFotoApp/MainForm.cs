using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Xml.XPath;
using System.Xml.Xsl;
using System.Xml;

namespace HHGFotoApp
{
	public partial class MainForm : Form
	{

		Archive lastArchive = null;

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
					analyzeFolders(path);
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
			String xmlPath = diag.FileName;
			diag.Dispose();
			if (res == System.Windows.Forms.DialogResult.OK)
			{
				string htmlFilename = Path.GetFileNameWithoutExtension(xmlPath) + ".html";
				string htmlPath = Path.GetDirectoryName(xmlPath) + Path.DirectorySeparatorChar + htmlFilename;
				string xslSourcepath = Path.GetDirectoryName(Application.ExecutablePath) + "\\" + XslFileName;
				arch.saveAsXml(xmlPath);
				applystylesheet(xmlPath, htmlPath, xslSourcepath);
			}

		}


		private void analyzeFolders(string rootPath)
		{
			progressBar1.Enabled = true;
			progressBar1.Value = 0;
			ArchiveAnalyzer analyzer = new ArchiveAnalyzer();
			analyzer.ProgressChanged += new EventHandler(analyzer_ProgressChanged);

			MethodInvoker inv = new MethodInvoker(delegate()
			{
				Archive arch = analyzer.analyze(rootPath);
			});

			inv.BeginInvoke(endAnalysisCallback, analyzer);	
		}


		private void endAnalysisCallback(Object analyzer)
		{
			this.Invoke(new MethodInvoker(delegate()
			{
				
				IAsyncResult res = (IAsyncResult) analyzer;

				ArchiveAnalyzer an = (ArchiveAnalyzer)res.AsyncState;
				Archive arch = an.AnalysisResult;

				if (an.AnalyzerErrors.Count > 0)
				{
					fillErrorBox(an.AnalyzerErrors);
				}

				fillTreeView(arch);
				lastArchive = arch;
				saveButton.Enabled = true;
				progressBar1.Enabled = false;
				progressBar1.Value = 0;
			}));
		}



		void analyzer_ProgressChanged(object sender, EventArgs e)
		{
			this.Invoke(new MethodInvoker(delegate()
			{
				progressBar1.Value = ((ArchiveAnalyzer)sender).progressPercentage;
			}));
		}


		private void fillErrorBox(List<String> errors)
		{
			StringBuilder sb = new StringBuilder();
			foreach (String err in errors)
			{
				sb.Append(err);
				sb.Append(Environment.NewLine);
			}
			errorTextBox.Text = sb.ToString();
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

		private void saveButton_Click(object sender, EventArgs e)
		{
			saveArchive(lastArchive);
		}


		private void applystylesheet(string xmlInput, string processedOutput, string styleSheet)
		{
			XslCompiledTransform transform = new XslCompiledTransform();
			transform.Load(styleSheet);

			XmlWriterSettings sets = new XmlWriterSettings();
			sets.CheckCharacters = true;
			sets.ConformanceLevel = ConformanceLevel.Auto;
			sets.Indent = true;
			sets.OmitXmlDeclaration = false;

			using (XmlReader xReader = XmlReader.Create(xmlInput))
			using (XmlWriter xWriter = XmlWriter.Create(processedOutput, sets))
			{
				transform.Transform(xReader, xWriter);
			}
		}

	}
}
