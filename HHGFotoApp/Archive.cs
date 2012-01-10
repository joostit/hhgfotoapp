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
		[XmlArray(IsNullable = false)]
		public List<ArchivedYear> Years { get; set; }


		public Archive()
			: base("")
		{
			Years = new List<ArchivedYear>();
		}

		public Archive(String path)
			: base(path)
		{
			Years = new List<ArchivedYear>();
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



		}
	}
}
