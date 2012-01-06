using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HHGFotoApp
{
	public abstract class ArchivedItem
	{

		public String FolderPath { get; set; }

		public ArchivedItem(String path)
		{
			FolderPath = path;
		}
	}
}
