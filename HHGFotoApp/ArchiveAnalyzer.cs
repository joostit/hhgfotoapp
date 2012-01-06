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
			ArchivedAlbum album;
			
			// Determine Activity name and date
			String dirName = Utils.getDirName(activity.FolderPath);
			string[] nameParts = dirName.Split(' ');
			string datePart = nameParts[0];
			try
			{
				activity.Date = DateTime.Parse(datePart);
				activity.ActivityName = dirName.Replace(datePart + " ", "");
			}
			catch
			{
				activity.Date = default(DateTime);
				activity.ActivityName = dirName;
			}

			// Parse the root album
			List<String> images = Utils.getFiles(activity.FolderPath, "*");
			if (images.Count > 0)
			{
				album = new ArchivedAlbum(activity.FolderPath);
				album.albumName = activity.ActivityName;
				album.IsRootAlbum = true;
				album.Files = new List<string>(images);
				activity.Albums.Add(album);
			}

			// Parse sub albums
			List<String> albums = Utils.getDirs(activity.FolderPath);
			if (albums.Count > 0)
			{
				foreach (String aPath in albums)
				{
					album = new ArchivedAlbum(aPath);
					album.albumName = activity.ActivityName + " (" + Utils.getDirName(aPath) + ")";
					album.IsRootAlbum = false;
					album.Files = Utils.getFiles(album.FolderPath, "*");
					activity.Albums.Add(album);
				}
			}
		}


		


		


	}
}
