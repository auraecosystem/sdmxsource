using System;
using System.Collections.Generic;
using System.Text;
using Io.Sdmx.Api.Xml;
using Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3.Util;
using Io.Sdmx.Format.Ml.Util;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

namespace SdmxCore.Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3.OrgScheme
{
    public abstract class StaxAbstractOrgansiationReaderV3
    {
        protected void ProcessOrganisation(IOrganisationMutableObject org, IStaxReader reader)
        {
            StaxNameableUtilV3.ProcessObject(org, reader);
            if (reader.IsStartElement)
            {
                ProcessStartElement(org, reader);
            }
        }

        protected void ProcessStartElement(IOrganisationMutableObject org, IStaxReader reader)
        {
            while (reader.IsStartElement)
            {
                if (reader.ElementName.Equals("Contact"))
                {
                    IContactMutableObject contact = new ContactMutableObjectCore();
                    org.AddContact(contact);
                    StaxContactUtilV3.ProcessObject(contact, reader);
                }
                else
                {
                    StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                }
                reader.MoveNextNode();
            }

        }
    }
}
