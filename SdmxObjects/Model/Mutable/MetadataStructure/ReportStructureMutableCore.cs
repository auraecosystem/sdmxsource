// -----------------------------------------------------------------------
// <copyright file="ReportStructureMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The report structure mutable core.
    /// </summary>
    [Serializable]
    public class ReportStructureMutableCore : IdentifiableMutableCore, IReportStructureMutableObject
    {
        /// <summary>
        ///     The metadata attributes.
        /// </summary>
        private readonly IList<IMetadataAttributeMutableObject> _metadataAttributes;

        /// <summary>
        ///     The target metadatas.
        /// </summary>
        private readonly IList<string> _targetMetadatas;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReportStructureMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The agencySchemeMutable target.
        /// </param>
        public ReportStructureMutableCore(IReportStructure objTarget)
            : base(objTarget)
        {
            this._metadataAttributes = new List<IMetadataAttributeMutableObject>();
            if (objTarget.MetadataAttributes != null)
            {
                foreach (IMetadataAttributeObject metadataAttribute in objTarget.MetadataAttributes)
                {
                    this._metadataAttributes.Add(new MetadataAttributeMutableCore(metadataAttribute));
                }
            }

            this._targetMetadatas = objTarget.TargetMetadatas;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReportStructureMutableCore" /> class.
        /// </summary>
        public ReportStructureMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ReportStructure))
        {
            this._metadataAttributes = new List<IMetadataAttributeMutableObject>();
            this._targetMetadatas = new List<string>();
        }

        /// <summary>
        ///     Gets the metadata attributes.
        /// </summary>
        public IList<IMetadataAttributeMutableObject> MetadataAttributes
        {
            get
            {
                return this._metadataAttributes;
            }
        }

        /// <summary>
        ///     Gets the target metadata.
        /// </summary>
        public IList<string> TargetMetadatas
        {
            get
            {
                return this._targetMetadatas;
            }
        }
    }
}