using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HHGFotoApp
{
	public class ArchivedYear
	{
		public int Year { get; set; }

		public List<ArchivedGroup> Groups { get; set; }

		public String FolderPath { get; set; }


		public ArchivedYear(String path)
		{
			FolderPath = path;
			Groups = new List<ArchivedGroup>();
		}

		public override string ToString()
		{
			return Year.ToString();
		}

	}
}
