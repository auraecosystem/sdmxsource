// -----------------------------------------------------------------------
// <copyright file="ReportingCategoryMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.CategoryScheme
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The reporting category mutable core.
    /// </summary>
    [Serializable]
    public class ReportingCategoryMutableCore : ItemMutableCore, IReportingCategoryMutableObject
    {
        /// <summary>
        ///     The reporting categories.
        /// </summary>
        private readonly IList<IReportingCategoryMutableObject> _reportingCategories;

        /// <summary>
        ///     The provisioning metadata.
        /// </summary>
        private IList<IStructureReference> _provisioningMetadata;

        /// <summary>
        ///     The structural metadata.
        /// </summary>
        private IList<IStructureReference> _structuralMetadata;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReportingCategoryMutableCore" /> class.
        ///     Default Constructor
        /// </summary>
        public ReportingCategoryMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ReportingCategory))
        {
            this._structuralMetadata = new List<IStructureReference>();
            this._provisioningMetadata = new List<IStructureReference>();
            this._reportingCategories = new List<IReportingCategoryMutableObject>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReportingCategoryMutableCore" /> class.
        ///     Construct from IReportingCategoryObject Bean
        /// </summary>
        /// <param name="objTarget">
        ///     The Reporting CategoryObject
        /// </param>
        public ReportingCategoryMutableCore(IReportingCategoryObject objTarget)
            : base(objTarget)
        {
            this._structuralMetadata = new List<IStructureReference>();
            this._provisioningMetadata = new List<IStructureReference>();
            this._reportingCategories = new List<IReportingCategoryMutableObject>();

            if (objTarget.StructuralMetadata != null)
            {
                foreach (ICrossReference crossReference in objTarget.StructuralMetadata)
                {
                    this._structuralMetadata.Add(crossReference.CreateMutableInstance());
                }
            }

            if (objTarget.ProvisioningMetadata != null)
            {
                foreach (ICrossReference p in objTarget.ProvisioningMetadata)
                {
                    this._provisioningMetadata.Add(p.CreateMutableInstance());
                }
            }

            if (objTarget.Items != null)
            {
                foreach (IReportingCategoryObject reportingCategoryObject in objTarget.Items)
                {
                    this._reportingCategories.Add(new ReportingCategoryMutableCore(reportingCategoryObject));
                }
            }
        }

        /// <summary>
        ///     Gets the items.
        /// </summary>
        public IList<IReportingCategoryMutableObject> Items
        {
            get
            {
                return this._reportingCategories;
            }
        }

        /// <summary>
        /// Gets or sets the provisioning metadata.
        /// </summary>
        public IList<IStructureReference> ProvisioningMetadata
        {
            get
            {
                return this._provisioningMetadata;
            }

            set
            {
                this._provisioningMetadata = value;
            }
        }

        /// <summary>
        ///     Gets or sets the structural metadata.
        /// </summary>
        public IList<IStructureReference> StructuralMetadata
        {
            get
            {
                return this._structuralMetadata;
            }

            set
            {
                this._structuralMetadata = value;
            }
        }

        /// <summary>
        ///     The add item.
        /// </summary>
        /// <param name="item">
        ///     The reporting category.
        /// </param>
        public void AddItem(IReportingCategoryMutableObject item)
        {
            this._reportingCategories.Add(item);
        }
    }
}