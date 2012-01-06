using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HHGFotoApp
{
	public class ArchivedActivity : ArchivedItem
	{
		public Boolean HasDate
		{
			get
			{
				return (Date != default(DateTime));
			}
		}

		public String GroupName { get; set; }
		public String ActivityName { get; set; }
		public DateTime Date { get; set; }

		public List<ArchivedAlbum> Albums { get; set; }

		public ArchivedActivity(String path)
			: base(path)
		{
			Albums = new List<ArchivedAlbum>();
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
