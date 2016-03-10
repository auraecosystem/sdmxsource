// -----------------------------------------------------------------------
// <copyright file="HeaderXmlsBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V1
{
    using System;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V10.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V10.message;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;

    /// <summary>
    ///     The header xml beans builder.
    /// </summary>
    public class HeaderXmlsBuilder : AbstractBuilder, IBuilder<HeaderType, IHeader>
    {
        /// <summary>
        ///     The unassigned id.
        /// </summary>
        private const string UnassignedId = "unassigned";

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="buildFrom">
        ///     The build from.
        /// </param>
        /// <returns>
        ///     The <see cref="HeaderType" />.
        /// </returns>
        public virtual HeaderType Build(IHeader buildFrom)
        {
            var headerType = new HeaderType();

            string value = buildFrom.Id;
            if (buildFrom != null && !string.IsNullOrWhiteSpace(value))
            {
                headerType.ID = buildFrom.Id;
            }
            else
            {
                headerType.ID = UnassignedId;
            }

            if (buildFrom != null && buildFrom.Prepared != null)
            {
                headerType.Prepared = buildFrom.Prepared;
            }
            else
            {
                headerType.Prepared = DateTime.Now;
            }

            if (buildFrom != null && buildFrom.Action != null)
            {
                switch (buildFrom.Action.EnumType)
                {
                    case DatasetActionEnumType.Append:
                        headerType.DataSetAction = ActionTypeConstants.Update;
                        break;
                    case DatasetActionEnumType.Replace:
                        headerType.DataSetAction = ActionTypeConstants.Update;
                        break;
                    case DatasetActionEnumType.Delete:
                        headerType.DataSetAction = ActionTypeConstants.Delete;
                        break;
                    default:
                        headerType.DataSetAction = ActionTypeConstants.Update;
                        break;
                }
            }
            else
            {
                headerType.DataSetAction = ActionTypeConstants.Update;
            }

            if (buildFrom != null && buildFrom.Sender != null)
            {
                SetSenderInfo(headerType, buildFrom.Sender);
            }
            else
            {
                var sender = new PartyType();
                headerType.Sender = sender;
                sender.id = "unknown";
            }

            return headerType;
        }

        /// <summary>
        ///     The set sender info.
        /// </summary>
        /// <param name="headerType">
        ///     The header type.
        /// </param>
        /// <param name="party">
        ///     The party.
        /// </param>
        private static void SetSenderInfo(HeaderType headerType, IParty party)
        {
            var sender = new PartyType();
            headerType.Sender = sender;

            string value = party.Id;
            if (!string.IsNullOrWhiteSpace(value))
            {
                sender.id = party.Id;
            }
        }
    }
}