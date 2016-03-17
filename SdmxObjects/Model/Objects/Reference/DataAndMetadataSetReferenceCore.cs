// -----------------------------------------------------------------------
// <copyright file="DataAndMetadataSetReferenceCore.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Reference;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The data and metadata set reference impl.
    /// </summary>
    public class DataAndMetadataSetReferenceCore : IDataAndMetadataSetReference
    {
        /// <summary>
        ///     The _icross reference.
        /// </summary>
        private readonly ICrossReference _icrossReference;

        /// <summary>
        ///     The _id.
        /// </summary>
        private readonly string _id;

        /// <summary>
        ///     The _is is data set reference.
        /// </summary>
        private readonly bool _isIsDataSetReference;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataAndMetadataSetReferenceCore" /> class.
        /// </summary>
        /// <param name="mutable">
        ///     The mutable.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        /// <exception cref="ArgumentNullException"><paramref name="mutable"/> is <see langword="null" />.</exception>
        public DataAndMetadataSetReferenceCore(IDataAndMetadataSetMutableReference mutable)
        {
            if (mutable == null)
            {
                throw new ArgumentNullException("mutable");
            }

            if (mutable.DataSetReference != null)
            {
                // this.IcrossReference = new CrossReferenceCore(this, mutable.getDataSetReference());
            }

            this._id = mutable.SetId;
            this._isIsDataSetReference = mutable.IsDataSetReference;
            if (this._icrossReference == null)
            {
                throw new SdmxSemmanticException(
                    "DataAndMetadataSetReferenceCore expects IcrossReference (null was provided)");
            }

            if (this._id == null)
            {
                throw new SdmxSemmanticException("DataAndMetadataSetReferenceCore expects id (null was provided)");
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataAndMetadataSetReferenceCore" /> class.
        /// </summary>
        /// <param name="crossReference">
        ///     The cross reference.
        /// </param>
        /// <param name="id1">
        ///     The id 1.
        /// </param>
        /// <param name="isIsDataSetReference2">
        ///     The is is data set reference 2.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public DataAndMetadataSetReferenceCore(ICrossReference crossReference, string id1, bool isIsDataSetReference2)
        {
            this._icrossReference = crossReference;
            this._id = id1;
            this._isIsDataSetReference = isIsDataSetReference2;
            if (crossReference == null)
            {
                throw new SdmxSemmanticException(
                    "DataAndMetadataSetReferenceCore expects IcrossReference (null was provided)");
            }

            if (id1 == null)
            {
                throw new SdmxSemmanticException("DataAndMetadataSetReferenceCore expects id (null was provided)");
            }
        }

        /// <summary>
        ///     Gets the data set reference.
        /// </summary>
        public virtual ICrossReference DataSetReference
        {
            get
            {
                return this._icrossReference;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether is data set reference.
        /// </summary>
        public virtual bool IsDataSetReference
        {
            get
            {
                return this._isIsDataSetReference;
            }
        }

        /// <summary>
        ///     Gets the set id.
        /// </summary>
        public virtual string SetId
        {
            get
            {
                return this._id;
            }
        }

        /// <summary>
        ///     The create mutable instance.
        /// </summary>
        /// <returns> The <see cref="IDataAndMetadataSetMutableReference" /> . </returns>
        public virtual IDataAndMetadataSetMutableReference CreateMutableInstance()
        {
            return new DataAndMetadataSetMutableReferenceImpl(this);
        }

        /// <summary>
        ///     The equals.
        /// </summary>
        /// <param name="obj">
        ///     The obj.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool Equals(object obj)
        {
            var that = obj as IDataAndMetadataSetReference;
            if (that != null)
            {
                if (!ObjectUtil.Equivalent(that.DataSetReference, this.DataSetReference))
                {
                    return false;
                }

                if (!ObjectUtil.Equivalent(that.SetId, this.SetId))
                {
                    return false;
                }

                if (this._isIsDataSetReference != that.IsDataSetReference)
                {
                    return false;
                }

                return true;
            }

            return false;
        }

        /// <summary>
        ///     The get hash code.
        /// </summary>
        /// <returns> The <see cref="int" /> . </returns>
        public override int GetHashCode()
        {
            return (this._icrossReference.TargetUrn + this._id + this._isIsDataSetReference).GetHashCode();
        }
    }
}