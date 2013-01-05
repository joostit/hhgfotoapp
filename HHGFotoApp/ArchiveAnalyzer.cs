using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace HHGFotoApp
{
	public class ArchiveAnalyzer
	{
		public Archive AnalysisResult { get; private set; }

		public event EventHandler ProgressChanged;

		public int progressPercentage { get; private set; }

		public List<String> AnalyzerErrors { get; private set; }

		public Archive analyze(string rootPath)
		{
			Archive retVal = new Archive(rootPath);
			AnalyzerErrors = parseRoot(retVal);
			AnalysisResult = retVal;
			return retVal;
		}


		private List<string> parseRoot(Archive archive)
		{
			List<string> errors = new List<string>();
			List<String> years = Utils.getDirs(archive.FolderPath);
			ArchivedYear year;

			double maxYears = years.Count;
			double percentage;
			double yearsPassed = 0;

			foreach (String yearPath in years)
			{
				year = new ArchivedYear(yearPath);
				errors.AddRange(parseYear(year));

				archive.Years.Add(year);
				yearsPassed++;

				percentage = (yearsPassed / maxYears) * 100.0;
				progressPercentage = (int)Math.Round(percentage);
				raiseProgressChanged();
			}

			return errors;
		}



		private void raiseProgressChanged()
		{
			if (ProgressChanged != null)
			{
				ProgressChanged.Invoke(this, new EventArgs());
			}

		}


		private List<string> parseYear(ArchivedYear year)
		{
			List<string> errors = new List<string>();
			List<String> groups = Utils.getDirs(year.FolderPath);
			ArchivedGroup group;

			string dirName = Utils.getDirName(year.FolderPath);
			year.Year = Convert.ToInt32(dirName);

			foreach (String groupPath in groups)
			{
				group = new ArchivedGroup(groupPath);
				errors.AddRange(parseGroup(group));
				year.Groups.Add(group);
			}

			return errors;
		}

		private List<string> parseGroup(ArchivedGroup group)
		{
			List<string> errors = new List<string>();
			List<String> activities = Utils.getDirs(group.FolderPath);
			group.GroupName = Utils.getDirName(group.FolderPath);

			ArchivedActivity activity;
			foreach (String activityPath in activities)
			{
				activity = new ArchivedActivity(activityPath);
				errors.AddRange(parseActivity(activity));
				group.Activities.Add(activity);
			}

			if (group.ActivityCount == 0)
			{
				errors.Add("No activities for group: " + group.FolderPath);
			}

			return errors;
		}

		private List<string> parseActivity(ArchivedActivity activity)
		{
			List<string> errors = new List<string>();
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
				errors.Add("Date/Name parsing error: " + activity.FolderPath);
				activity.Date = default(DateTime);
				activity.ActivityName = dirName;
			}

			// Parse the root album
			List<String> images = Utils.getFiles(activity.FolderPath, "*");
			if (images.Count > 0)
			{
				album = new ArchivedAlbum(activity.FolderPath);
				album.AlbumName = activity.ActivityName;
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
					album.AlbumName = Utils.getDirName(aPath);
					album.IsRootAlbum = false;
					album.Files = Utils.getFiles(album.FolderPath, "*");
					activity.Albums.Add(album);

					if (album.Files.Count == 0)
					{
						errors.Add("Empty activity album: " + aPath);
					}
				}
			}

			return errors;
		}


		


		


	}
}
