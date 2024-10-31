/*******************************************************************************
 *  This software and the accompanying materials of the FMR tools are licensed under the
 *  Apache Licence, version 2.0 (the “Licence”) which accompanies the distribution and is
 *  available at: http://www.apache.org/licenses/LICENSE-2.0
 *  You may not use this file except in compliance with the Licence.
 *  This file is part of the FMR tools and source code libraries.
 *  The software is distributed on an “AS IS” BASIS, WITHOUT WARRANTIES OR
 *  CONDITIONS OF ANY KIND, either express or implied. See the Apache 2.0 Licence for
 *  more details regarding permissions and limitations under the Licence.
 * Copyright © 2022, Bank for International Settlements
 ******************************************************************************/

namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2
{
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2.Util;

    public abstract class SdmxJsonOrganisationSchemeReaderEngineV2<T, Y, F, P> : SdmxJsonItemSchemeReaderEngineV2<T, Y, F>
        where T : IOrganisationScheme<P>
        where Y : IOrganisationMutableObject
        where F : IOrganisationSchemeMutableObject<T, Y>
        where P : IOrganisation
    {

        protected SdmxJsonOrganisationSchemeReaderEngineV2(SdmxStructureEnumType supportedType)
            : base(supportedType)
        {
        }

        protected void PopulateOrganisationMutableObject(JsonReader jReader, Y IorgMutableObject)
        {
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }

                if (SdmxJsonNameableUtil.ProcessBean(IorgMutableObject, jReader))
                {
                    continue;
                }
                IList<IContactMutableObject> contacts = SdmxJsonContactUtil.ReadContacts(jReader);
                IorgMutableObject.Contacts = contacts;
            }
        }
    }

}