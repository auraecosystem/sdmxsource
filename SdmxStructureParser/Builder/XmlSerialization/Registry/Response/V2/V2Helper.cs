// -----------------------------------------------------------------------
// <copyright file="V2Helper.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.Registry.Response.V2
{
    using System;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;

    /// <summary>
    ///     The v 2 helper.
    /// </summary>
    public class V2Helper
    {
        /// <summary>
        ///     The ref.
        /// </summary>
        private static int refNumber = 1;

        /// <summary>
        ///     Sets the header.
        /// </summary>
        public static RegistryInterfaceType Header
        {
            set
            {
                SetHeader(value, null);
            }
        }

        /// <summary>
        ///     Sets the header.
        /// </summary>
        /// <param name="regInterface">
        ///     The registry interface.
        /// </param>
        /// <param name="sdmxObjects">
        ///     The beans.
        /// </param>
        public static void SetHeader(RegistryInterfaceType regInterface, ISdmxObjects sdmxObjects)
        {
            var header = new HeaderType();
            regInterface.Header = header;
            SetHeader(header, sdmxObjects);
        }

        /// <summary>
        ///     Sets the header.
        /// </summary>
        /// <param name="header">
        ///     The header.
        /// </param>
        /// <param name="sdmxObjects">
        ///     The beans.
        /// </param>
        public static void SetHeader(HeaderType header, ISdmxObjects sdmxObjects)
        {
            header.ID = "IDREF" + refNumber;
            refNumber++;
            header.Test = false;
            header.Prepared = DateTime.Now;
            var sender = new PartyType();
            header.Sender.Add(sender);

            string senderId;
            if (sdmxObjects != null && sdmxObjects.Header != null && sdmxObjects.Header.Sender != null)
            {
                // Get header information from the supplied beans
                senderId = sdmxObjects.Header.Sender.Id;
            }
            else
            {
                // Get header info from HeaderHelper
                senderId = HeaderHelper.Instance.SenderId;
            }

            sender.id = senderId;

            var receiver = new PartyType();
            header.Receiver.Add(receiver);
            receiver.id = HeaderHelper.Instance.ReceiverId;
        }
    }
}