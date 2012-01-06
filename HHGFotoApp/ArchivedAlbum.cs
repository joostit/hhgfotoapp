using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HHGFotoApp
{
	public class ArchivedAlbum : ArchivedItem
	{

		public Boolean IsRootAlbum { get; set; }

		public int ItemCount
		{
			get
			{
				return Files.Count;
			}
		}

		public List<String> Files { get; set; }

		public String albumName { get; set; }

		public ArchivedAlbum(String path)
			: base(path)
		{
			FolderPath = path;
			IsRootAlbum = false;
			Files = new List<string>();
		}

		public override string ToString()
		{
			string tmp = "Album: " + albumName + " containing " + ItemCount.ToString() + " files.";
			if (IsRootAlbum)
			{
				tmp += " (activityRootAlbum)";
			}
			return tmp;
		}

	}
}
