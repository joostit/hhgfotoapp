using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace HHGFotoApp
{
	public static class Utils
	{

		/// <summary>
		/// Returns all direcories in the current folder
		/// </summary>
		/// <param name="root">The folder to search in</param>
		/// <returns>a list of directories</returns>
		public static List<String> getDirs(String root)
		{
			string[] dirs = Directory.GetDirectories(root, "*", SearchOption.TopDirectoryOnly);
			return new List<string>(dirs);
		}

		public static string getDirName(String path)
		{
			string[] dirNames = path.Split(Path.DirectorySeparatorChar);
			string dirName = dirNames[dirNames.Length - 1];
			return dirName;
		}

		/// <summary>
		/// Returns a list of files in the current directory
		/// </summary>
		/// <param name="root">The directory</param>
		/// <param name="pattern">The search pattern. Use wildcard '*' for all files</param>
		/// <returns></returns>
		public static List<String> getFiles(String root, String pattern)
		{
			string[] fileNames = Directory.GetFiles(root, pattern, SearchOption.TopDirectoryOnly);
			return new List<String>(fileNames);
		}
			
	}
}
