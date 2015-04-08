/*
 * Created by SharpDevelop.
 * User: sli
 * Date: 16/4/2013
 * Time: 1:18 μμ
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */

namespace GuideTests.Chapter2
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Util.Io;

    class ReadingStructures
	{
		private IStructureParsingManager spm;
		
		public ReadingStructures() {
			
		}
		
		public void readStructures(String structureFile) {
			IReadableDataLocation rdl = new FileReadableDataLocation(structureFile);
			this.spm = new StructureParsingManager();
			
			IStructureWorkspace workspace = this.spm.ParseStructures(rdl);
			
			ISdmxObjects sdmxObjects = workspace.GetStructureObjects(false);
			
			ISet<IMaintainableObject> maintainables =  sdmxObjects.GetAllMaintainables();
			foreach (IMaintainableObject m in maintainables) {
				Console.WriteLine(m.Urn);
				Console.WriteLine(m.StructureType.StructureType + " - " + m.Name);
				Console.WriteLine(" --- ");
			}
		}
		
		public static void Main(string[] args)
		{
			ReadingStructures rs = new ReadingStructures();
			
			rs.readStructures("output/structures.xml");
			
			Console.Write("Press any key to continue . . . ");
			Console.ReadKey(true);
		}
	}
}