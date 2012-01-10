using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace HHGFotoApp
{
	[XmlRoot]
	public class ArchivedActivity : ArchivedItem
	{
		[XmlIgnore]
		public Boolean HasDate
		{
			get
			{
				return (Date != default(DateTime));
			}
		}

		[XmlAttribute]
		public string FullName
		{
			get
			{
				return Utils.getDirName(FolderPath);
			}
		}

		[XmlAttribute]
		public String ActivityName { get; set; }

		[XmlAttribute]
		public DateTime Date { get; set; }

		[XmlArray(IsNullable = false)]
		public List<ArchivedAlbum> Albums { get; set; }

		public ArchivedActivity(String path)
			: base(path)
		{
			Albums = new List<ArchivedAlbum>();
		}

		public ArchivedActivity()
			: this("")
		{

		}

		public override string ToString()
		{
			String tmp = ActivityName;
			if (HasDate)
			{
				tmp += " " + Date.ToShortDateString();
			}
			return tmp;
		}
	}
}
