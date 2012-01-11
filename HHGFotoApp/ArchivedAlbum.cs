using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace HHGFotoApp
{
	[XmlRoot]
	public class ArchivedAlbum : ArchivedItem
	{
		[XmlElement]
		public Boolean IsRootAlbum { get; set; }

		[XmlElement]
		public int PictureCount
		{
			get
			{
				return Files.Count;
			}
			set
			{

			}
		}

		[XmlIgnore]
		public List<String> Files { get; set; }

		[XmlAttribute]
		public String AlbumName { get; set; }

		public ArchivedAlbum()
			: this("")
		{
			AlbumName = "";
			Files = new List<string>();
		}

		public ArchivedAlbum(String path)
			: base(path)
		{
			FolderPath = path;
			IsRootAlbum = false;
			Files = new List<string>();
		}

		public override string ToString()
		{
			string tmp = AlbumName;// +" containing " + ItemCount.ToString() + " files.";
			//if (IsRootAlbum)
			//{
			//    tmp += " (activityRootAlbum)";
			//}
			return tmp;
		}
	}
}
