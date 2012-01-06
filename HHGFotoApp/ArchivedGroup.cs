using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HHGFotoApp
{
	public class ArchivedGroup
	{
		
		public String GroupName { get; set; }

		public List<ArchivedActivity> Activities { get; set; }

		public String FolderPath { get; set; }

		public ArchivedGroup(string path)
		{
			Activities = new List<ArchivedActivity>();
			this.FolderPath = path;
			GroupName = "UnNamed";
		}

		public override string ToString()
		{
			return GroupName;
		}
	}
}
