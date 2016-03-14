// -----------------------------------------------------------------------
// <copyright file="InputOutputSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Process
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Process;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     InputOutputSuperObject class
    /// </summary>
    public class InputOutputSuperObject : AnnotableSuperObject, IInputOutputSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="InputOutputSuperObject" /> class.
        /// </summary>
        /// <param name="inputOutputBean">The input output bean.</param>
        /// <param name="structure">The structure.</param>
        public InputOutputSuperObject(IInputOutputObject inputOutputBean, IIdentifiableObject structure)
            : base(inputOutputBean)
        {
            BuiltFrom = inputOutputBean;
            LocalId = inputOutputBean.LocalId;
            Structure = structure;
        }

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        /// <value>
        ///     The built from.
        /// </value>
        public IInputOutputObject BuiltFrom { get; private set; }

        /// <summary>
        /// Gets the composite objects that were used to build this object base.
        /// </summary>
        /// <value>
        /// The composite objects.
        /// </value>
        public override ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                var returnSet = base.CompositeObjects;
                if (Structure != null)
                {
                    returnSet.Add(Structure.MaintainableParent);
                }

                return returnSet;
            }
        }

        /// <summary>
        /// Gets the localID attribute is an optional identification for the input or output within the process.
        /// </summary>
        public string LocalId { get; private set; }

        /// <summary>
        /// Gets the structure.
        /// </summary>
        public IIdentifiableObject Structure { get; private set; }
    }
}