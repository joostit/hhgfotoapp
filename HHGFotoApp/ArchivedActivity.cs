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
			set { }
		}

		/// <summary>
		/// Gets the total Album count
		/// </summary>
		[XmlElement]
		public int AlbumCount
		{
			get
			{
				return Albums.Count;
			}
			set { }
		}


		/// <summary>
		/// Gets the total picture count
		/// </summary>
		[XmlElement]
		public int PictureCount
		{
			get
			{
				int total = 0;
				foreach (ArchivedAlbum album in Albums)
				{
					total += album.PictureCount;
				}
				return total;
			}
			set { }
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
