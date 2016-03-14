// -----------------------------------------------------------------------
// <copyright file="AttachmentConstraintMutableObjectCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry
{
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Registry;

    /// <summary>
    /// The attachement constraint class
    /// </summary>
    public class AttachmentConstraintMutableObjectCore : ConstraintMutableCore<IAttachmentConstraintObject>, 
                                                         IAttachmentConstraintMutableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AttachmentConstraintMutableObjectCore"/> class.
        /// </summary>
        /// <param name="objTarget">The object target.</param>
        public AttachmentConstraintMutableObjectCore(IAttachmentConstraintObject objTarget)
            : base(objTarget)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AttachmentConstraintMutableObjectCore"/> class.
        /// </summary>
        public AttachmentConstraintMutableObjectCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.AttachmentConstraint))
        {
        }

        /// <summary>
        /// Gets ImmutableInstance
        /// </summary>
        public override IAttachmentConstraintObject ImmutableInstance
        {
            get
            {
                return new AttachmentConstraintObjectCore(this);
            }
        }
    }
}