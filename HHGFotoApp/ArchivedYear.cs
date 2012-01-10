using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace HHGFotoApp
{
	[XmlRoot]
	public class ArchivedYear : ArchivedItem
	{
		[XmlAttribute]
		public int Year { get; set; }

		[XmlArray(IsNullable = false)]
		public List<ArchivedGroup> Groups { get; set; }

		public ArchivedYear(String path)
			: base(path)
		{
			Groups = new List<ArchivedGroup>();
		}


		public ArchivedYear()
			: this("")
		{

		}


		public override string ToString()
		{
			if (Year != 0)
			{
				return Year.ToString();
			}
			else
			{
				return "Other";
			}
		}

	}
}
