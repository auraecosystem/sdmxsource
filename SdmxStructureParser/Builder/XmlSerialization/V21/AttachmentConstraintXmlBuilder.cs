// -----------------------------------------------------------------------
// <copyright file="AttachmentConstraintXmlBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21
{
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    /// <summary>
    ///     attachments the constraint xml bean builder.
    /// </summary>
    public class AttachmentConstraintXmlBuilder : ConstraintAssembler, 
                                                  IBuilder<AttachmentConstraintType, IAttachmentConstraintObject>
    {
        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="buildFrom">
        ///     builds the from.
        /// </param>
        /// <returns>
        ///     The <see cref="AttachmentConstraintType" />.
        /// </returns>
        public virtual AttachmentConstraintType Build(IAttachmentConstraintObject buildFrom)
        {
            var returnType = new AttachmentConstraintType();

            this.Assemble(returnType, buildFrom);

            return returnType;
        }

        /// <summary>
        ///     Adds a <see cref="DataKeySetType" /> to <paramref name="constraintType" /> and return it.
        /// </summary>
        /// <param name="constraintType">
        ///     constraints the type.
        /// </param>
        /// <returns>
        ///     The <see cref="DataKeySetType" />.
        /// </returns>
        private static DataKeySetType AddDataKeySetType(ConstraintType constraintType)
        {
            var dataKeySetType = new DataKeySetType();
            constraintType.DataKeySet.Add(dataKeySetType);
            return dataKeySetType;
        }

        /// <summary>
        ///     builds the metadata key set.
        /// </summary>
        private void BuildMetadataKeySet()
        {
            // FUNC 2.1 buildMetadataKeySet
        }
    }
}