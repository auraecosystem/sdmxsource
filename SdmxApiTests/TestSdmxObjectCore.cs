// -----------------------------------------------------------------------
// <copyright file="TestSdmxObjectCore.cs" company="Eurostat">
//   Date Created : 2013-01-22
//   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------

namespace SdmxApiTests
{
    using System.Collections.Generic;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Util.Io;

    /// <summary>
    /// Test unit for <see cref="SdmxObjectCore"/>
    /// </summary>
    [TestFixture]
    public class TestSdmxObjectCore
    {

        /// <summary>
        /// Test unit for <see cref="SdmxObjectCore.Composites"/> 
        /// </summary>
        [TestCase("tests/v20/ESTAT+DEMOGRAPHY+2.1.xml")]
        public void TestComposites(string file)
        {
            var structureParsing = new StructureParsingManager(SdmxSchemaEnumType.VersionTwo);
            using (var readable = new FileReadableDataLocation(file))
            {
                IStructureWorkspace structureWorkspace = structureParsing.ParseStructures(readable);
                var objects = structureWorkspace.GetStructureObjects(false);
                foreach (var maintainableObject in objects.GetAllMaintinables())
                {
                    ISet<ISdmxObject> sdmxObjects = maintainableObject.Composites;
                    Assert.IsNotEmpty(sdmxObjects);
                }
            }
        }
    }
}