// -----------------------------------------------------------------------
// <copyright file="TestRESTSdmxObjectRetrievalManager.cs" company="EUROSTAT">
//   Date Created : 2015-05-20
//   Copyright (c) 2015 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------

namespace SdmxStructureRetrievalTests
{
    using System.Collections.Generic;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Builder;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util.Io;

    /// <summary>
    /// Test unit for <see cref="RESTSdmxObjectRetrievalManager"/>
    /// </summary>
    [TestFixture]
    public class TestRESTSdmxObjectRetrievalManager
    {

        /// <summary>
        /// Test unit for <see cref="RESTSdmxObjectRetrievalManager.GetMaintainableObjects(Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.IMaintainableRefObject,bool,bool)"/> 
        /// </summary>
        [Test]
        public void TestGetMaintainableObjects()
        {
            ISdmxObjectRetrievalManager retrievalManager = new RESTSdmxObjectRetrievalManager("https://registry.sdmx.org/ws/rest", new StructureQueryBuilderRest(), new StructureParsingManager(), new ReadableDataLocationFactory());
            ISet<ICodelistObject> maintainableObjects = retrievalManager.GetMaintainableObjects<ICodelistObject>(new MaintainableRefObjectImpl(null, "CL_FREQ", null), false, true);
            Assert.IsNotEmpty(maintainableObjects);
        }
    }
}