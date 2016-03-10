// -----------------------------------------------------------------------
// <copyright file="DataAndMetadataSetMutableReferenceImpl.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Reference
{
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     The data and metadata set mutable reference impl.
    /// </summary>
    public class DataAndMetadataSetMutableReferenceImpl : IDataAndMetadataSetMutableReference
    {
        /// <summary>
        ///     The _is is data set reference.
        /// </summary>
        private bool _isIsDataSetReference;

        /// <summary>
        ///     The data set reference.
        /// </summary>
        private IStructureReference dataSetReference;

        /// <summary>
        ///     The set id.
        /// </summary>
        private string setId;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataAndMetadataSetMutableReferenceImpl" /> class.
        /// </summary>
        public DataAndMetadataSetMutableReferenceImpl()
        {
            this.dataSetReference = null;
            this.setId = null;
            this._isIsDataSetReference = false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM IMMUTABLE OBJECT                 //////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataAndMetadataSetMutableReferenceImpl" /> class.
        /// </summary>
        /// <param name="immutable">
        ///     The immutable.
        /// </param>
        public DataAndMetadataSetMutableReferenceImpl(IDataAndMetadataSetReference immutable)
        {
            this.dataSetReference = null;
            this.setId = null;
            this._isIsDataSetReference = false;
            if (immutable.DataSetReference != null)
            {
                this.dataSetReference = immutable.DataSetReference.CreateMutableInstance();
            }

            this.setId = immutable.SetId;
            this._isIsDataSetReference = immutable.IsDataSetReference;
        }

        /// <summary>
        ///     Gets or sets the data set reference.
        /// </summary>
        public virtual IStructureReference DataSetReference
        {
            get
            {
                return this.dataSetReference;
            }

            set
            {
                this.dataSetReference = value;
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether is data set reference.
        /// </summary>
        public virtual bool IsDataSetReference
        {
            get
            {
                return this._isIsDataSetReference;
            }

            set
            {
                this._isIsDataSetReference = value;
            }
        }

        /// <summary>
        ///     Gets or sets the set id.
        /// </summary>
        public virtual string SetId
        {
            get
            {
                return this.setId;
            }

            set
            {
                this.setId = value;
            }
        }
    }
}