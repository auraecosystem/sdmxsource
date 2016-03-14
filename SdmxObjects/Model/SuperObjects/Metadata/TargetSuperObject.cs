// -----------------------------------------------------------------------
// <copyright file="TargetSuperObject.cs" company="EUROSTAT">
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

 /**
 * Target contains a set of target reference values which when taken together,
 * identify the object or objects to which the reported metadata apply.
 */

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Metadata
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Metadata;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Metadata;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     TargetSuperObject class
    /// </summary>
    public class TargetSuperObject : SuperObject, ITargetSuperObject
    {
        /// <summary>
        ///     The built from
        /// </summary>
        private readonly ITarget _builtFrom;

        /// <summary>
        ///     The reference values
        /// </summary>
        private readonly IList<IReferenceValueSuperObject> _referenceValues = new List<IReferenceValueSuperObject>();

        /// <summary>
        ///     Initializes a new instance of the <see cref="TargetSuperObject" /> class.
        /// </summary>
        /// <param name="builtFrom">The built from.</param>
        /// <param name="retrievalManager">The retrieval manager.</param>
        public TargetSuperObject(ITarget builtFrom, IIdentifiableRetrievalManager retrievalManager)
            : base(builtFrom)
        {
            this._builtFrom = builtFrom;
            foreach (IReferenceValue rvbean in builtFrom.ReferenceValues)
            {
                _referenceValues.Add(new ReferenceValueSuperObject(rvbean, retrievalManager));
            }
        }

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        /// <value>
        ///     The built from.
        /// </value>
        public new ITarget BuiltFrom
        {
            get
            {
                return _builtFrom;
            }
        }

        /// <summary>
        ///     Gets the composite objects.
        /// </summary>
        /// <value>
        ///     The composite objects.
        /// </value>
        public new ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                ISet<IMaintainableObject> returnSet = base.CompositeObjects;

                if (_referenceValues != null)
                {
                    foreach (IReferenceValueSuperObject referenceValue in _referenceValues)
                    {
                        foreach (IMaintainableObject co in referenceValue.CompositeObjects)
                        {
                            returnSet.Add(co);
                        }
                    }
                }

                return returnSet;
            }
        }

        /// <summary>
        ///     Gets the id.
        /// </summary>
        public string Id
        {
            get
            {
                return _builtFrom.Id;
            }
        }

        /// <summary>
        ///     Gets the reference values.
        /// </summary>
        public IList<IReferenceValueSuperObject> ReferenceValues
        {
            get
            {
                return new List<IReferenceValueSuperObject>(_referenceValues);
            }
        }
    }
}