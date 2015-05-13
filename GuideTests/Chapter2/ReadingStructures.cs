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
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Util.Io;

    internal class ReadingStructures
    {
        private readonly IStructureParsingManager _structureParsingManager;

        private readonly IReadableDataLocationFactory _dataLocationFactory;

        public ReadingStructures()
        {
            this._structureParsingManager = new StructureParsingManager();
            this._dataLocationFactory = new ReadableDataLocationFactory();
        }

        public void ReadStructures(FileInfo structureFile)
        {
            IStructureWorkspace workspace;
            using (IReadableDataLocation rdl = this._dataLocationFactory.GetReadableDataLocation(structureFile))
            {
                workspace = this._structureParsingManager.ParseStructures(rdl);
            }

            ISdmxObjects sdmxObjects = workspace.GetStructureObjects(false);

            ISet<IMaintainableObject> maintainable = sdmxObjects.GetAllMaintainables();
            foreach (IMaintainableObject m in maintainable)
            {
                Console.WriteLine(m.Urn);
                Console.WriteLine("{0} - {1}", m.StructureType.StructureType, m.Name);
                Console.WriteLine(" --- ");
            }
        }

        public void ReadStructures(Stream stream)
        {
            IStructureWorkspace workspace;
            using (IReadableDataLocation rdl = this._dataLocationFactory.GetReadableDataLocation(stream))
            {
                // ...
            }
        }
    

    /// <summary>
        /// Defines the entry point of the application.
        /// </summary>
        /// <param name="args">The arguments.</param>
        public static void Main(string[] args)
        {
            ReadingStructures rs = new ReadingStructures();

            rs.ReadStructures(new FileInfo("output/structures.xml"));

            Console.Write("Press any key to continue . . . ");
            Console.ReadKey(true);
        }
    }
}