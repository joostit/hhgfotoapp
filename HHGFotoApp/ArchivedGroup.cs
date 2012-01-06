using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HHGFotoApp
{
	public class ArchivedGroup : ArchivedItem
	{
		
		public String GroupName { get; set; }

		public List<ArchivedActivity> Activities { get; set; }

		public ArchivedGroup(string path)
			: base(path)
		{
			Activities = new List<ArchivedActivity>();
			GroupName = "UnNamed";
		}

		public override string ToString()
		{
			return GroupName;
		}
	}
}
