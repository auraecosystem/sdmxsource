/*
 * Created by SharpDevelop.
 * User: sli
 * Date: 16/4/2013
 * Time: 4:32 μμ
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */

namespace GuideTests.Chapter2
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
    using Org.Sdmxsource.Util.Io;

    /// <summary>
	/// Description of ResolveStructures.
	/// </summary>
	public class ResolveStructures
	{
		private readonly IStructureParsingManager _structureParsingManager;

        private readonly IReadableDataLocationFactory _dataLocationFactory;
		
		public ResolveStructures()
		{
			this._structureParsingManager = new StructureParsingManager();
            this._dataLocationFactory = new ReadableDataLocationFactory();
		}
		
		public void Resolve(FileInfo codelistsConceptsFile, FileInfo dsdFile) 
        {
		    ISdmxObjectRetrievalManager retManager;
		    using (IReadableDataLocation codelistRdl = this._dataLocationFactory.GetReadableDataLocation(codelistsConceptsFile))
		    {
		        retManager = new InMemoryRetrievalManager(codelistRdl, this._structureParsingManager, null);
		    }

		    Console.WriteLine("In memory objects built!!!");

		    IStructureWorkspace workspace;
		    using (IReadableDataLocation dsdRdl = this._dataLocationFactory.GetReadableDataLocation(dsdFile))
		    {
		        ResolutionSettings settings = new ResolutionSettings(ResolveExternalSetting.Resolve, ResolveCrossReferences.ResolveExcludeAgencies);
		        workspace = this._structureParsingManager.ParseStructures(dsdRdl, settings, retManager);
		    }

		    ISdmxObjects sdmxObjects = workspace.GetStructureObjects(true);
			
			ISet<IMaintainableObject> maintainables =  sdmxObjects.GetAllMaintainables();
			foreach (IMaintainableObject m in maintainables) {
				Console.WriteLine(m.Urn);
				Console.WriteLine("{0} - {1}", m.StructureType.StructureType, m.Name);
				Console.WriteLine(" --- ");
			}
		}
	}
}
