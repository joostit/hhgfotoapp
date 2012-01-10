using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace HHGFotoApp
{
	[XmlRoot]
	public abstract class ArchivedItem
	{

		public String FolderPath { get; set; }

		public ArchivedItem()
		{

		}

		public ArchivedItem(String path)
		{
			FolderPath = path;
		}
	}
}
