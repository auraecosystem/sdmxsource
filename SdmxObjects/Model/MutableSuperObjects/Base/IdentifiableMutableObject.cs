// -----------------------------------------------------------------------
// <copyright file="IdentifiableMutableObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;

    /// <summary>
    ///  The IdentifiableMutableObject class
    /// </summary>
    public class IdentifiableMutableObject : AnnotableMutableSuperObject, IIdentifiableMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="IdentifiableMutableObject" /> class.
        /// </summary>
        /// <param name="identifiable">The identifiable.</param>
        public IdentifiableMutableObject(IIdentifiableSuperObject identifiable)
            : base(identifiable)
        {
            Id = identifiable.Id;
            Urn = identifiable.Urn;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="IdentifiableMutableObject" /> class.
        /// </summary>
        /// <param name="identifiable">The identifiable.</param>
        public IdentifiableMutableObject(IIdentifiableObject identifiable)
            : base(identifiable)
        {
            Id = identifiable.Id;
            Urn = identifiable.Urn;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="IdentifiableMutableObject" /> class.
        /// </summary>
        public IdentifiableMutableObject()
        {
        }

        /// <summary>
        /// Gets or sets the Id of the Identifiable Object
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the URN of the Identifiable Object
        /// </summary>
        public Uri Urn { get; set; }

        /// <summary>
        /// Determines whether the specified <see cref="System.Object" />, is equal to this instance.
        /// </summary>
        /// <param name="obj">The <see cref="System.Object" /> to compare with this instance.</param>
        /// <returns>
        ///   <c>true</c> if the specified <see cref="System.Object" /> is equal to this instance; otherwise, <c>false</c>.
        /// </returns>
        public override bool Equals(object obj)
        {
            if (obj.GetType() == typeof(IdentifiableMutableObject))
            {
                var that = (IdentifiableMutableObject)obj;
                if (Urn == null || that.Urn == null)
                {
                    return false;
                }

                return Urn.Equals(that.Urn);
            }

            return false;
        }

        /// <summary>
        /// Returns a hash code for this instance.
        /// </summary>
        /// <returns>
        /// A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table. 
        /// </returns>
        public override int GetHashCode()
        {
            if (Urn == null)
            {
                return base.GetHashCode();
            }

            return Urn.GetHashCode();
        }
    }
}