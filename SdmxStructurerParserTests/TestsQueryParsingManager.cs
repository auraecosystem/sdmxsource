// -----------------------------------------------------------------------
// <copyright file="TestsQueryParsingManager.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureParserTests.
//     SdmxStructureParserTests is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureParserTests is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParserTests.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using System;

namespace SdmxStructureParserTests
{
    using System.Collections.Generic;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Sdmx.Structureparser.Workspace;
    using Org.Sdmxsource.Sdmx.Util.Exception;
    using Org.Sdmxsource.Util.Io;

    /// <summary>
    /// The tests query parsing manager.
    /// </summary>
    [TestFixture]
    public class TestsQueryParsingManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Tests the query parser manager V21.
        /// </summary>
        /// <param name="file">The file.</param>
        [TestCase("tests/v21/query_cl_all.xml")]
        [TestCase("tests/v21/query_cl_regions.xml")]
        [TestCase("tests/v21/query_demo_stub.xml")]
        [TestCase("tests/v21/query_esms_children.xml")]
        [TestCase("tests/v21/query_esms_descendants.xml")]
        public void TestQueryParserManagerV21(string file)
        {
            using (var fileReadableDataLocation = new FileReadableDataLocation(file))
            {
                IQueryParsingManager queryParsingManager = new QueryParsingManager();
                var queryWorkspace = queryParsingManager.ParseQueries(fileReadableDataLocation);
                Assert.IsNotNull(queryWorkspace);
                Assert.IsNotNull(queryWorkspace.ComplexStructureQuery);
            }
        }

        [TestCase("tests/v21/query_dataflow_nodataflowwhere.xml", typeof(SdmxSyntaxException))]
        [TestCase("tests/v21/query_structure_nostructurewhere.xml", typeof(SdmxSyntaxException))]
        public void TestQueryParserManagerV21Exception(string file,Type type)
        {
            Assert.Throws(type, ()=> TestQueryParserManagerV21(file));
        }

        /// <summary>
        /// The test query parser manager v 20.
        /// </summary>
        /// <param name="file">
        /// The file.
        /// </param>
        [Test]
        [TestCase("tests/v20/QueryStructureRequest.xml")]
        [TestCase("tests/v20/QueryStructureRequestDataflowCodelist.xml")]
        [TestCase("tests/v20/StructureRequest/get a category with resolve ref.xml")]
        [TestCase("tests/v20/StructureRequest/get a category.xml")]
        [TestCase("tests/v20/StructureRequest/get a codelist failure.xml")]
        [TestCase("tests/v20/StructureRequest/get a codelist.xml")]
        [TestCase("tests/v20/StructureRequest/get a concept scheme.xml")]
        [TestCase("tests/v20/StructureRequest/get a dataflow resolve ref.xml")]
        [TestCase("tests/v20/StructureRequest/get a keyfamily resolve ref.xml")]
        
        [TestCase("tests/v20/StructureRequest/get all codelist.xml")]
        [TestCase("tests/v20/StructureRequest/get all concept schemes.xml")]
        [TestCase("tests/v20/StructureRequest/get all concept schemes resolve ref.xml")]
        [TestCase("tests/v20/StructureRequest/get available data ADJUSTMENT  with REF AREA FREQ constrains.xml")]
        [TestCase("tests/v20/StructureRequest/get available data STS ACTIVITY with ADJUSTMENT   REF AREA FREQ constrains.xml")]
        [TestCase("tests/v20/StructureRequest/get available data with TIME constrain.xml")]
        public void TestQueryParserManagerV20(string file)
        {
            using (var fileReadableDataLocation = new FileReadableDataLocation(file))
            {
                IQueryParsingManager queryParsingManager = new QueryParsingManager(SdmxSchemaEnumType.VersionTwo);
                IQueryWorkspace queryWorkspace = queryParsingManager.ParseQueries(fileReadableDataLocation);
                Assert.IsNotNull(queryWorkspace);
                Assert.IsNotEmpty(queryWorkspace.SimpleStructureQueries);
            }
        }

        [TestCase("tests/v20/StructureRequest/get a syntax error.xml", typeof(SdmxSyntaxException))]
        public void TestQueryParserManagerV20Exception(string file,Type type)
        {
            Assert.Throws(type, (() => TestQueryParserManagerV20(file)));
        }



        /// <summary>
        /// The test query parser manager v 20 deep.
        /// </summary>
        /// <param name="file">
        /// The file.
        /// </param>
        /// <param name="requests">
        /// The requests.
        /// </param>
        /// <param name="resolveRefs">
        /// The resolve refs.
        /// </param>
        [TestCase("tests/v20/QueryStructureRequest.xml", new[] { SdmxStructureEnumType.CodeList }, false)]
        [TestCase("tests/v20/QueryStructureRequestDataflowCodelist.xml", new[] { SdmxStructureEnumType.CodeList, SdmxStructureEnumType.Dataflow }, false)]
        [TestCase("tests/v20/StructureRequest/get a category with resolve ref.xml", new[] { SdmxStructureEnumType.CategoryScheme }, true)]
        [TestCase("tests/v20/StructureRequest/get a category.xml", new[] { SdmxStructureEnumType.CategoryScheme }, false)]
        [TestCase("tests/v20/StructureRequest/get a codelist failure.xml", new[] { SdmxStructureEnumType.CodeList }, false)]
        [TestCase("tests/v20/StructureRequest/get a codelist.xml", new[] { SdmxStructureEnumType.CodeList }, false)]
        [TestCase("tests/v20/StructureRequest/get a concept scheme.xml", new[] { SdmxStructureEnumType.ConceptScheme }, false)]
        [TestCase("tests/v20/StructureRequest/get a dataflow resolve ref.xml", new[] { SdmxStructureEnumType.Dataflow }, true)]
        [TestCase("tests/v20/StructureRequest/get a keyfamily resolve ref.xml", new[] { SdmxStructureEnumType.Dsd }, true)]
        
        [TestCase("tests/v20/StructureRequest/get all codelist.xml", new[] { SdmxStructureEnumType.CodeList }, false)]
        [TestCase("tests/v20/StructureRequest/get all concept schemes.xml", new[] { SdmxStructureEnumType.ConceptScheme }, false)]
        [TestCase("tests/v20/StructureRequest/get all concept schemes resolve ref.xml", new[] { SdmxStructureEnumType.ConceptScheme }, true)]
        [TestCase("tests/v20/StructureRequest/get available data ADJUSTMENT  with REF AREA FREQ constrains.xml", 
            new[] { SdmxStructureEnumType.Dataflow, SdmxStructureEnumType.CodeList }, false)]
        [TestCase("tests/v20/StructureRequest/get available data STS ACTIVITY with ADJUSTMENT   REF AREA FREQ constrains.xml", 
            new[] {  SdmxStructureEnumType.Dataflow, SdmxStructureEnumType.CodeList }, false)]
        [TestCase("tests/v20/StructureRequest/get available data with TIME constrain.xml", new[] { SdmxStructureEnumType.Dataflow, SdmxStructureEnumType.CodeList }, 
            false)]
        public void TestQueryParserManagerV20Deep(string file, SdmxStructureEnumType[] requests, bool resolveRefs)
        {
            using (var fileReadableDataLocation = new FileReadableDataLocation(file))
            {
                IQueryParsingManager queryParsingManager = new QueryParsingManager(SdmxSchemaEnumType.VersionTwo);
                IQueryWorkspace queryWorkspace = queryParsingManager.ParseQueries(fileReadableDataLocation);
                Assert.IsNotNull(queryWorkspace);
                Assert.IsTrue(queryWorkspace.HasStructureQueries());
                Assert.IsNotEmpty(queryWorkspace.SimpleStructureQueries);
                Assert.AreEqual(requests.Length, queryWorkspace.SimpleStructureQueries.Count);
                var expectedRequests = new LinkedList<SdmxStructureEnumType>(requests);
                Assert.AreEqual(resolveRefs, queryWorkspace.ResolveReferences);
                foreach (IStructureReference query in queryWorkspace.SimpleStructureQueries)
                {
                    Assert.IsTrue(expectedRequests.Remove(query.MaintainableStructureEnumType.EnumType));
                }
            }
        }


        [TestCase("tests/v20/StructureRequest/get a syntax error.xml", new[] { SdmxStructureEnumType.CodeList }, false, typeof(SdmxSyntaxException))]
        public void TestQueryParserManagerV20DeepException(string file, SdmxStructureEnumType[] requests, bool resolveRefs, Type type)
        {
            Assert.Throws(type, (() => TestQueryParserManagerV20Deep(file,requests,resolveRefs)));
        }
        #endregion
    }
}