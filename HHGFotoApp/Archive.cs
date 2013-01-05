using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using System.IO;
using System.Xml;

namespace HHGFotoApp
{
	[XmlRoot]
	public class Archive : ArchivedItem
	{
		public List<String> Errors { get; set; }

		[XmlArray(IsNullable = false)]
		public List<ArchivedYear> Years { get; set; }

		/// <summary>
		/// Gets the total number of yeas in this archive
		/// </summary>
		[XmlElement]
		public int YearCount
		{
			get
			{
				return Years.Count;
			}
			set { }
		}

		private DateTime creationDate = default(DateTime);

		/// <summary>
		/// Gets the archive overview creationDate
		/// </summary>
		[XmlElement]
		public DateTime CreationDate
		{
			get
			{
				return creationDate;
			}
			set { }
		}


		/// <summary>
		/// Gets the total number of groups
		/// </summary>
		[XmlElement]
		public int GroupCount
		{
			get
			{
				int total = 0;
				foreach (ArchivedYear year in Years)
				{
					total += year.GroupCount;
				}
				return total;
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
				foreach (ArchivedYear year in Years)
				{
					total += year.ActivityCount;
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
				foreach (ArchivedYear year in Years)
				{
					total += year.AlbumCount;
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
				foreach (ArchivedYear year in Years)
				{
					total += year.PictureCount;
				}
				return total;
			}
			set { }
		}


		public Archive()
			: base("")
		{
			Years = new List<ArchivedYear>();
			creationDate = DateTime.Now;
		}

		public Archive(String path)
			: base(path)
		{
			Errors = new List<string>();
			Years = new List<ArchivedYear>();
			creationDate = DateTime.Now;
		}

		public override string ToString()
		{
			return "Archive containing " + Years.Count.ToString() + " years.";
		}

		public void saveAsXml(string path)
		{

			XmlWriterSettings sets = new XmlWriterSettings();
			sets.CheckCharacters = true;
			sets.ConformanceLevel = ConformanceLevel.Auto;
			sets.Indent = true;
			sets.OmitXmlDeclaration = false;

			XmlSerializer serializer = new XmlSerializer(typeof(Archive));
			FileStream stream = new FileStream(path, FileMode.Create);
			XmlWriter writer = XmlWriter.Create(stream, sets);
			
			writer.WriteStartDocument();
			writer.WriteProcessingInstruction("xml-stylesheet", "type=\"text/xsl\" href=\"HtmlView.xslt\"");
			serializer.Serialize(writer, this);
			
			writer.WriteEndDocument();
			writer.Flush();
			writer.Close();
			stream.Dispose();


		}
	}
}
