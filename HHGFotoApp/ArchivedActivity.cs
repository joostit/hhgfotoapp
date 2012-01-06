using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HHGFotoApp
{
	public class ArchivedActivity
	{
		public Boolean HasDate
		{
			get
			{
				return (Date != default(DateTime));
			}
		}

		public String FolderPath { get; set; }
		public String GroupName { get; set; }
		public String ActivityName { get; set; }
		public DateTime Date { get; set; }

		public ArchivedActivity(String path)
		{
			FolderPath = path;
		}

		public override string ToString()
		{
			return ActivityName;
		}
	}
}
