// -----------------------------------------------------------------------
// <copyright file="ContentConstraintAttachmentMutableCore.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The content constraint attachment mutable core.
    /// </summary>
    [Serializable]
    public class ContentConstraintAttachmentMutableCore : MutableCore, IConstraintAttachmentMutableObject
    {
        /// <summary>
        ///     The _data sources.
        /// </summary>
        private readonly IList<IDataSourceMutableObject> _dataSources;

        /// <summary>
        ///     The _data or metadata set reference.
        /// </summary>
        private IDataAndMetadataSetMutableReference _dataOrMetadataSetReference;

        /// <summary>
        ///     The _structure reference.
        /// </summary>
        private ISet<IStructureReference> _structureReference;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ContentConstraintAttachmentMutableCore" /> class.
        /// </summary>
        public ContentConstraintAttachmentMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ContentConstraintAttachment))
        {
            this._structureReference = new HashSet<IStructureReference>();
            this._dataSources = new List<IDataSourceMutableObject>();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM IMMUTABLE OBJECT                 //////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="ContentConstraintAttachmentMutableCore" /> class.
        /// </summary>
        /// <param name="immutable">
        ///     The immutable.
        /// </param>
        public ContentConstraintAttachmentMutableCore(IConstraintAttachment immutable)
            : base(immutable)
        {
            this._structureReference = new HashSet<IStructureReference>();
            this._dataSources = new List<IDataSourceMutableObject>();
            if (immutable.DataOrMetadataSetReference != null)
            {
                this._dataOrMetadataSetReference = immutable.DataOrMetadataSetReference.CreateMutableInstance();
            }

            if (immutable.StructureReference != null)
            {
                foreach (ICrossReference xsRef in immutable.StructureReference)
                {
                    this._structureReference.Add(xsRef.CreateMutableInstance());
                }
            }

            if (ObjectUtil.ValidCollection(immutable.DataSources))
            {
                foreach (IDataSource d in immutable.DataSources)
                {
                    this._dataSources.Add(d.CreateMutableInstance());
                }
            }
        }

        /// <summary>
        ///     Gets or sets the data or metadata set reference.
        /// </summary>
        public virtual IDataAndMetadataSetMutableReference DataOrMetadataSetReference
        {
            get
            {
                return this._dataOrMetadataSetReference;
            }

            set
            {
                this._dataOrMetadataSetReference = value;
            }
        }

        /// <summary>
        ///     Gets the data sources.
        /// </summary>
        public virtual IList<IDataSourceMutableObject> DataSources
        {
            get
            {
                return this._dataSources;
            }
        }

        /// <summary>
        ///     Gets the structure reference.
        /// </summary>
        public virtual ISet<IStructureReference> StructureReference
        {
            get
            {
                return this._structureReference;
            }
        }

        /// <summary>
        ///     The add data sources.
        /// </summary>
        /// <param name="dataSourceMutableObject">
        ///     The dataSourceMutableObject.
        /// </param>
        public virtual void AddDataSources(IDataSourceMutableObject dataSourceMutableObject)
        {
            if (dataSourceMutableObject != null)
            {
                this._dataSources.Add(dataSourceMutableObject);
            }
        }

        /// <summary>
        ///   Add Url to data sources
        /// </summary>
        /// <param name="url"></param>
        public virtual void AddDataSources(string url)
        {           
            if (url != null)
            {
                IDataSourceMutableObject simpleDs = new DataSourceMutableCore();
                simpleDs.DataUrl = new Uri(url);
                simpleDs.SimpleDatasource = true; 
                _dataSources.Add(simpleDs);
            }
        }

        /// <summary>
        ///     The add structure reference.
        /// </summary>
        /// <param name="structureReference">
        ///     The dataSourceMutableObject.
        /// </param>
        public virtual void AddStructureReference(IStructureReference structureReference)
        {
            if (this._structureReference == null)
            {
                this._structureReference = new HashSet<IStructureReference>();
            }

            this._structureReference.Add(structureReference);
        }
    }
}