using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HHGFotoApp
{
	public class Archive
	{
		public List<ArchivedYear> Years { get; set; }
		public String FolderPath { get; set; }

		public Archive(String path)
		{
			FolderPath = path;
			Years = new List<ArchivedYear>();
		}

		public override string ToString()
		{
			return "Archive containing " + Years.Count.ToString() + " years.";
		}
	}
}
