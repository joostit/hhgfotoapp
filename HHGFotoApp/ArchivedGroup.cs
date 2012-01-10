using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace HHGFotoApp
{
	[XmlRoot]
	public class ArchivedGroup : ArchivedItem
	{
		[XmlAttribute]
		public String GroupName { get; set; }

		[XmlArray(IsNullable = false)]
		public List<ArchivedActivity> Activities { get; set; }

		public ArchivedGroup()
			: this("")
		{

		}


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
