// -----------------------------------------------------------------------
// <copyright file="TestICrossReferenceMutableRetrievalManager.cs" company="Eurostat">
//   Date Created : 2013-03-05
//   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------

namespace MappingStoreRetrieval.Tests
{
    using System.Configuration;

    using Estat.Sri.MappingStoreRetrieval.Manager;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable;

    /// <summary>
    /// Test unit for <see cref="ICrossReferenceMutableRetrievalManager"/>
    /// </summary>
    [TestFixture]
    public class TestICrossReferenceMutableRetrievalManager
    {
        /// <summary>
        /// Test unit for <see cref="ICrossReferenceMutableRetrievalManager.GetCrossReferencedStructures(Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.IStructureReference,Org.Sdmxsource.Sdmx.Api.Constants.SdmxStructureType[])"/> 
        /// </summary>
        [TestCase("sqlserver")]
        [TestCase("odp")]
        [TestCase("msoracle")]
        [TestCase("mysql")]
        public void TestGetCrossReferencedStructures(string name)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings [name];
            ISdmxMutableObjectRetrievalManager oapi = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            ISdmxMutableObjectRetrievalManager api = new CachedRetrievalManager(null, oapi);
            ICrossReferenceMutableRetrievalManager crossReferenceMutableRetrieval = new CrossReferenceRetrievalManager(api, css, null, StructureQueryDetail.Full);

        }
    }
}