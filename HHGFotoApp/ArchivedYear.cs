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

		/// <summary>
		/// Gets the total number of groups
		/// </summary>
		[XmlElement]
		public int GroupCount
		{
			get
			{
				return Groups.Count;
			}
			set { }
		}

		/// <summary>
		/// Gets the number of activities
		/// </summary>
		[XmlElement]
		public int ActivityCount
		{
			get
			{
				int total = 0;
				foreach (ArchivedGroup group in Groups)
				{
					total += group.ActivityCount;
				}
				return total;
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
				foreach (ArchivedGroup group in Groups)
				{
					total += group.AlbumCount;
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
				foreach (ArchivedGroup group in Groups)
				{
					total += group.PictureCount;
				}
				return total;
			}
			set { }
		}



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
