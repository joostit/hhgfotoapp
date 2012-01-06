using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace HHGFotoApp
{
	public class ArchiveAnalyzer
	{
		public Archive analyze(string rootPath)
		{
			Archive retVal = new Archive(rootPath);
			parseRoot(retVal);

			return retVal;
		}


		private void parseRoot(Archive archive)
		{
			List<String> years = Utils.getDirs(archive.FolderPath);
			ArchivedYear year;

			foreach (String yearPath in years)
			{
				year = new ArchivedYear(yearPath);
				parseYear(year);

				archive.Years.Add(year);
			}

		}



		private void parseYear(ArchivedYear year)
		{
			List<String> groups = Utils.getDirs(year.FolderPath);
			ArchivedGroup group;

			string dirName = Utils.getDirName(year.FolderPath);
			year.Year = Convert.ToInt32(dirName);

			foreach (String groupPath in groups)
			{
				group = new ArchivedGroup(groupPath);
				parseGroup(group);
				year.Groups.Add(group);
			}
		}

		private void parseGroup(ArchivedGroup group)
		{
			List<String> activities = Utils.getDirs(group.FolderPath);
			group.GroupName = Utils.getDirName(group.FolderPath);

			ArchivedActivity activity;
			foreach (String activityPath in activities)
			{
				activity = new ArchivedActivity(activityPath);
				parseActivity(activity);
				group.Activities.Add(activity);
			}
		}

		private void parseActivity(ArchivedActivity activity)
		{
			activity.ActivityName = Utils.getDirName(activity.FolderPath);
		}

	}
}
