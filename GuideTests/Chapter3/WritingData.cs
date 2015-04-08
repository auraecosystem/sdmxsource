/*
 * Created by SharpDevelop.
 * User: sli
 * Date: 16/4/2013
 * Time: 6:30 μμ
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.IO;
using System.Xml;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Engine;
using Org.Sdmxsource.Sdmx.Api.Factory;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Util;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Util.Io;

namespace Chapter3WritingData
{
    using Org.Sdmxsource.Sdmx.DataParser.Engine;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;

    class WritingData
	{
		public void writeData(String structureFile) {
			
			XmlWriter xmlWriter = getXmlWriter();
			IDataWriterEngine compactWriter = 
				new CompactDataWriterEngine(xmlWriter, SdmxSchema.GetFromEnum(SdmxSchemaEnumType.VersionTwoPointOne));
			
			IReadableDataLocation structureRdl = new FileReadableDataLocation(structureFile);
			IStructureParsingManager spm = new StructureParsingManager();
			ISdmxObjectRetrievalManager retManager = new InMemoryRetrievalManager(structureRdl, spm, null);
			
			String agencyId = "SDMXSOURCE";
			String version = MaintainableObject.DefaultVersion; // 1.0
			
			IMaintainableRefObject dsdRef = new MaintainableRefObjectImpl(agencyId, "WDI", version);
			IMaintainableRefObject flowRef = new MaintainableRefObjectImpl(agencyId, "DF_WDI", version);
			
			IDataStructureObject dsd = retManager.GetMaintainableObject<IDataStructureObject>(dsdRef);
			IDataflowObject dataflow = retManager.GetMaintainableObject<IDataflowObject>(flowRef);
			
			SampleDataWriter sampleDataWriter = new SampleDataWriter();
			sampleDataWriter.WriteSampleData(dsd, dataflow, compactWriter);
			
			xmlWriter.Close();
		}
		
		private XmlWriter getXmlWriter() {
			Stream stream = new FileStream("output/compact_data.xml", FileMode.Create);
			return XmlWriter.Create(stream, new XmlWriterSettings { Indent = true });
		}
		
		public static void Main(string[] args)
		{
			WritingData wd = new WritingData();
			wd.writeData("structures/structures.xml");
			
			Console.Write("Press any key to continue . . . ");
			Console.ReadKey(true);
		}
	}
}