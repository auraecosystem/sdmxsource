// -----------------------------------------------------------------------
// <copyright file="RestStructureQueryManager.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Manager.Rest
{
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Manager.Output;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Rest;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    public class RestStructureQueryManager : IRestStructureQueryManager
    {
        /// <summary>
        ///     The structure writing manager.
        /// </summary>
        private readonly IStructureWriterManager _structureWritingManager; // = new StructureWritingManager();

        /// <summary>
        ///     The sdmx objects retrieval manager.
        /// </summary>
        private ISdmxObjectRetrievalManager _beanRetrievalManager;

        /// <summary>
        ///     Initializes a new instance of the <see cref="RestStructureQueryManager" /> class.
        /// </summary>
        /// <param name="structureWritingManager">
        ///     The structure writer manager.
        /// </param>
        /// ///
        /// <param name="structureSearchManager">
        ///     The structure search manager.
        /// </param>
        public RestStructureQueryManager(
            IStructureWriterManager structureWritingManager, 
            ISdmxObjectRetrievalManager beanRetrievalManager)
        {
            _structureWritingManager = structureWritingManager;
            _beanRetrievalManager = beanRetrievalManager;
        }

        // <summary>
        // sets the sdmxobjects retrieval manager
        // </summary>
        public ISdmxObjectRetrievalManager BeanRetrievalManager
        {
            set
            {
                _beanRetrievalManager = value;
            }
        }

        /// <summary>
        ///     Gets the structures into an output stream
        /// </summary>
        /// <param name="query">
        ///     The rest structures query
        /// </param>
        /// <param name="outputStream">
        ///     The output stream
        /// </param>
        /// <param name="outputFormat">
        ///     The output fromat
        /// </param>
        public void GetStructures(IRestStructureQuery query, Stream outputStream, IStructureFormat outputFormat)
        {
            ISdmxObjects beans = _beanRetrievalManager.GetMaintainables(query);
            _structureWritingManager.WriteStructures(beans, outputFormat, outputStream);
        }
    }
}