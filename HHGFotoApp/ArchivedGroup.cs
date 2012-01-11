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

		/// <summary>
		/// Gets the number of activities
		/// </summary>
		[XmlElement]
		public int ActivityCount
		{
			get
			{
				return Activities.Count;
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
				int total = 0;
				foreach (ArchivedActivity act in Activities)
				{
					total += act.AlbumCount;
				}
				return total;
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
				foreach (ArchivedActivity act in Activities)
				{
					total += act.PictureCount;
				}
				return total;
			}
			set { }
		}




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
