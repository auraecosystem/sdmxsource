// -----------------------------------------------------------------------
// <copyright file="SubscriptionObjectCore.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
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
using System;
using System.Collections.Generic;
using System.Linq;

using log4net;

using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Registry;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Util;
using Org.Sdmxsource.Util.Email;

using AgencyScheme = Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant.AgencyScheme;
using SubscriptionType = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Registry.SubscriptionType;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Registry
{
    /// <summary>
    ///     The subscription object core.
    /// </summary>
    [Serializable]
    public class SubscriptionObjectCore : MaintainableObjectCore<ISubscriptionObject, ISubscriptionMutableObject>, 
                                          ISubscriptionObject
    {
        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(SubscriptionObjectCore));

        /// <summary>
        ///     The _http post to.
        /// </summary>
        private readonly IList<string> _httpPostTo;

        /// <summary>
        ///     The _mail to.
        /// </summary>
        private readonly IList<string> _mailTo;

        /// <summary>
        ///     The _owner.
        /// </summary>
        private readonly ICrossReference _owner;

        /// <summary>
        ///     The _references.
        /// </summary>
        private readonly IList<IStructureReference> _references;

        /// <summary>
        ///     The urn.
        /// </summary>
        private readonly Uri _urn;

        /// <summary>
        ///     The _subscription type.
        /// </summary>
        private SubscriptionEnumType _subscriptionType;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SubscriptionObjectCore" /> class.
        /// </summary>
        /// <param name="mutable">
        ///     The mutable.
        /// </param>
        public SubscriptionObjectCore(ISubscriptionMutableObject mutable)
            : base(mutable)
        {
            _mailTo = new List<string>();
            _httpPostTo = new List<string>();
            _references = new List<IStructureReference>();
            _log.Debug("Building Subscription from Mutable Object");
            if (mutable.Owner != null)
            {
                _owner = new CrossReferenceImpl(this, mutable.Owner);
            }

            if (mutable.MailTo != null)
            {
                _mailTo = new List<string>(mutable.MailTo);
            }

            if (mutable.HttpPostTo != null)
            {
                _httpPostTo = new List<string>(mutable.HttpPostTo);
            }

            if (mutable.References != null)
            {
                foreach (IStructureReference structureReference in mutable.References)
                {
                    _references.Add(structureReference.CreateCopy());
                }
            }

            _subscriptionType = mutable.SubscriptionType;
            Validate();
            _urn = new Uri(
                base.Urn, 
                "." + _owner.ChildReference.Id + "." + _owner.TargetReference.UrnClass);
            if (_log.IsDebugEnabled)
            {
                _log.DebugFormat("subscription Built {0}", _urn);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="SubscriptionObjectCore" /> class.
        /// </summary>
        /// <param name="subscription">
        ///     The subscription.
        /// </param>
        public SubscriptionObjectCore(SubscriptionType subscription)
            : base(
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Subscription), 
                null, 
                null, 
                MaintainableObject.DefaultVersion, 
                TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset), 
                GetSubAgencyId(subscription), 
                GetSubId(subscription), 
                null, 
                null, 
                null, 
                null, 
                null)
        {
            if (subscription == null)
            {
                throw new ArgumentNullException("subscription");
            }

            _mailTo = new List<string>();
            _httpPostTo = new List<string>();
            _references = new List<IStructureReference>();
            _log.Debug("Building Subscription from 2.1 SDMX");
            if (subscription.Organisation != null)
            {
                _owner = RefUtil.CreateReference(this, subscription.Organisation);
            }

            if (subscription.ValidityPeriod != null)
            {
                if (subscription.ValidityPeriod.StartDate != default(DateTime))
                {
                    StartDate = new SdmxDateCore(
                        subscription.ValidityPeriod.StartDate, 
                        TimeFormatEnumType.DateTime);
                }

                if (subscription.ValidityPeriod.EndDate != default(DateTime))
                {
                    EndDate = new SdmxDateCore(subscription.ValidityPeriod.EndDate, TimeFormatEnumType.DateTime);
                }
            }

            if (subscription.NotificationHTTP != null)
            {
                foreach (NotificationURLType not in subscription.NotificationHTTP)
                {
                    _httpPostTo.Add(not.TypedValue.ToString());
                }
            }

            if (subscription.NotificationMailTo != null)
            {
                foreach (NotificationURLType not0 in subscription.NotificationMailTo)
                {
                    _mailTo.Add(not0.TypedValue.ToString());
                }
            }

            if (subscription.EventSelector != null)
            {
                EventSelectorType eventSelector = subscription.EventSelector;

                BuildStructureRepositoryEvents(eventSelector);

                BuildDataRegistrationEvents(eventSelector);

                BuildMetadataRegistrationEvents(eventSelector);
            }

            Validate();
            _urn = new Uri(
                base.Urn, 
                "." + _owner.ChildReference.Id + "." + _owner.TargetReference.UrnClass);
            if (_log.IsDebugEnabled)
            {
                _log.DebugFormat("subscription Built {0}", _urn);
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SubscriptionObjectCore" /> class.
        /// </summary>
        /// <param name="agencyScheme">
        ///     The sdmxObject.
        /// </param>
        /// <param name="actualLocation">
        ///     The actual location.
        /// </param>
        /// <param name="isServiceUrl">
        ///     The is service url.
        /// </param>
        private SubscriptionObjectCore(IMaintainableObject agencyScheme, Uri actualLocation, bool isServiceUrl)
            : base(agencyScheme, actualLocation, isServiceUrl)
        {
            _mailTo = new List<string>();
            _httpPostTo = new List<string>();
            _references = new List<IStructureReference>();
            _urn = new Uri(base.Urn, "." + _owner.ChildReference.Id + "." + _owner.TargetReference.UrnClass);
        }

        /// <summary>
        ///     Gets the agency id.
        /// </summary>
        public override string AgencyId => GetAgencyId();

        /// <summary>
        ///     Gets the http post to.
        /// </summary>
        public IList<string> HTTPPostTo
        {
            get
            {
                return new List<string>(_httpPostTo);
            }
        }

        /// <summary>
        ///     Gets the mail to.
        /// </summary>
        public IList<string> MailTo
        {
            get
            {
                return new List<string>(_mailTo);
            }
        }

        /// <summary>
        ///     Gets the mutable instance.
        /// </summary>
        public override ISubscriptionMutableObject MutableInstance
        {
            get
            {
                return new SubscriptionMutableCore(this);
            }
        }

        /// <summary>
        ///     Gets the owner.
        /// </summary>
        public virtual ICrossReference Owner
        {
            get
            {
                return _owner;
            }
        }

        /// <summary>
        ///     Gets the references.
        /// </summary>
        public virtual IList<IStructureReference> References
        {
            get
            {
                return new List<IStructureReference>(_references);
            }
        }

        /// <summary>
        ///     Gets the subscription type.
        /// </summary>
        public virtual SubscriptionEnumType SubscriptionType
        {
            get
            {
                return _subscriptionType;
            }
        }

        /// <summary>
        ///     Gets the urn.
        /// </summary>
        public override Uri Urn
        {
            get
            {
                // if(owner.getTargetReference() == SdmxStructureType.GetFromEnum(SdmxStructureEnumType.AGENCY)) {
                // return super.getUrn();
                // }
                return _urn;
            }
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        /// ///
        /// <exception cref="SdmxNotImplementedException">
        ///     Throws Unsupported Exception.
        /// </exception>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            throw new SdmxNotImplementedException("deepEquals on subscription");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////GETTERS                                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     The get stub.
        /// </summary>
        /// <param name="actualLocation">
        ///     The actual location.
        /// </param>
        /// <param name="isServiceUrl">
        ///     The is service url.
        /// </param>
        /// <returns>
        ///     The <see cref="ISubscriptionObject" /> .
        /// </returns>
        public override ISubscriptionObject GetStub(Uri actualLocation, bool isServiceUrl)
        {
            return new SubscriptionObjectCore(this, actualLocation, isServiceUrl);
        }

        /// <summary>
        ///     The validate agency id.
        /// </summary>
        protected internal override void ValidateAgencyId()
        {
            // Do nothing yet, not yet fully built
        }

        private string GetAgencyId()
        {
            if (_owner.TargetReference == SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Agency))
            {
                if (_owner.MaintainableReference.AgencyId.Equals(AgencyScheme.DefaultScheme))
                {
                    return _owner.ChildReference.Id;
                }

                return _owner.IdentifiableIds.Aggregate(
                    _owner.MaintainableReference.AgencyId,
                    (current, currentIdentId) => current + ("." + currentIdentId));
            }

            return _owner.MaintainableReference.AgencyId;
        }

        /// <summary>
        ///     The get sub agency id.
        /// </summary>
        /// <param name="subscription">
        ///     The subscription.
        /// </param>
        /// <returns>
        ///     The <see cref="string" /> .
        /// </returns>
        private static string GetSubAgencyId(SubscriptionType subscription)
        {
            return RefUtil.CreateReference(subscription.Organisation).MaintainableReference.AgencyId;
        }

        /// <summary>
        ///     The get sub id.
        /// </summary>
        /// <param name="subscription">
        ///     The subscription.
        /// </param>
        /// <returns>
        ///     The <see cref="string" /> .
        /// </returns>
        private static string GetSubId(SubscriptionType subscription)
        {
            if (!string.IsNullOrWhiteSpace(subscription.SubscriberAssignedID))
            {
                return subscription.SubscriberAssignedID;
            }

            return "Generated" + DateTime.Now.Millisecond;
        }

        /// <summary>
        ///     The add event subscriptions.
        /// </summary>
        /// <param name="events">
        ///     The events.
        /// </param>
        /// <param name="agencyIds">
        ///     The agency ids.
        /// </param>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        private void AddEventSubscriptions(
            IEnumerable<VersionableObjectEventType> events, 
            ICollection<string> agencyIds, 
            SdmxStructureType structureType)
        {
            foreach (VersionableObjectEventType vot in events)
            {
                if (vot.URN != null)
                {
                    // FUNC Test the urn is of the correct type?
                    _references.Add(new StructureReferenceImpl(vot.URN));
                }
                else
                {
                    string id = vot.ID != null ? vot.ID.ToString() : null;
                    string version = vot.Version != null ? vot.Version.ToString() : null;
                    if (id != null && id.Equals(SubscriptionObject.Wildcard))
                    {
                        id = null;
                    }

                    if (version != null && version.Equals(SubscriptionObject.Wildcard))
                    {
                        version = null;
                    }

                    if (ObjectUtil.ValidCollection(agencyIds))
                    {
                        foreach (string agencyId in agencyIds)
                        {
                            _references.Add(new StructureReferenceImpl(agencyId, id, version, structureType));
                        }
                    }
                    else
                    {
                        _references.Add(new StructureReferenceImpl(null, id, version, structureType));
                    }
                }
            }
        }

        /// <summary>
        ///     The add event subscriptions.
        /// </summary>
        /// <param name="events">
        ///     The events.
        /// </param>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        private void AddEventSubscriptions(IEnumerable<MaintainableEventType> events, SdmxStructureType structureType)
        {
            foreach (MaintainableEventType evt0 in events)
            {
                if (evt0.URN != null)
                {
                    _references.Add(new StructureReferenceImpl(evt0.URN));
                }
                else
                {
                    MaintainableQueryType queryType = evt0.Ref;
                    _references.Add(
                        new StructureReferenceImpl(
                            queryType.agencyID.ToString(), 
                            queryType.id.ToString(), 
                            queryType.version.ToString(), 
                            structureType));
                }
            }
        }

        /// <summary>
        ///     The add event subscriptions.
        /// </summary>
        /// <param name="events">
        ///     The events.
        /// </param>
        /// <typeparam name="T">
        ///     Generic type param of type ReferenceType
        /// </typeparam>
        private void AddEventSubscriptions<T>(IEnumerable<T> events) where T : ReferenceType
        {
            foreach (T ev in events)
            {
                _references.Add(RefUtil.CreateReference(this, ev));
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION                              //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void Validate()
        {
            if (IsFinal.IsTrue)
            {
                throw new SdmxSemmanticException("Subscription can not be made final");
            }

            if (!Version.Equals(MaintainableObject.DefaultVersion))
            {
                throw new SdmxSemmanticException(
                    "Subscription can not have a version, other then the default version : "
                    + MaintainableObject.DefaultVersion);
            }

            if (_owner == null)
            {
                throw new SdmxSemmanticException(
                    "Subscription must have an owner which must be a data consumer - no owner provided");
            }

            if (_owner.TargetReference != SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DataConsumer)
                && _owner.TargetReference != SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DataProvider)
                && _owner.TargetReference != SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Agency))
            {
                throw new SdmxSemmanticException(
                    "Subscription must have an owner which must be an agency, data provider, or data consumer - "
                    + _owner.TargetReference.StructureType + " was provided");
            }

            if (_mailTo.Count == 0 && HTTPPostTo.Count == 0)
            {
                throw new SdmxSemmanticException(
                    "Subscription must declare at least one HTTP POST to, or mail to address to send notifications to");
            }

            foreach (string currentEmail in _mailTo)
            {
                if (!EmailValidation.ValidateEmail(currentEmail))
                {
                    throw new SdmxSemmanticException("'" + currentEmail + "' is not a valid email address");
                }
            }

            foreach (string currentHttp in HTTPPostTo)
            {
                if (!Uri.IsWellFormedUriString(currentHttp, UriKind.RelativeOrAbsolute))
                {
                    throw new SdmxSemmanticException("'" + currentHttp + "' is not a valid Uri");
                }
            }

            // FUNC Validate email addresses?
            // FUNC Validate POST addresses?
            if (_references.Count == 0)
            {
                // Subscribe to ALL
                _references.Add(
                    new StructureReferenceImpl(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Any)));
            }

            if (_subscriptionType == SubscriptionEnumType.Null)
            {
                throw new SdmxSemmanticException("Subscription type not declared");
            }

            BaseAgencyId = _owner.MaintainableReference.AgencyId;
            base.ValidateAgencyId();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM ITSELF, CREATES STUB OBJECT //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////    

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECTS             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Builds the structure repository events.
        /// </summary>
        /// <param name="eventSelector">The event selector.</param>
        private void BuildStructureRepositoryEvents(EventSelectorType eventSelector)
        {
            foreach (StructuralRepositoryEventsType repositoryEvent in eventSelector.StructuralRepositoryEvents)
            {
                _subscriptionType = SubscriptionEnumType.Structure;

                IList<string> agencies = repositoryEvent.AgencyID.Cast<string>().ToList();

                foreach (string currentAgency in agencies)
                {
                    // If any of the agencies is a wildcard, then make the list null as it is not important
                    if (currentAgency.Equals(SubscriptionObject.Wildcard))
                    {
                        agencies = null;
                        break;
                    }
                }

                if (repositoryEvent.AllEvents != null)
                {
                    if (!(agencies != null && agencies.Count > 0))
                    {
                        _references.Add(new StructureReferenceImpl(null, null, null, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Any)));
                    }
                    else
                    {
                        foreach (string currentAgency1 in agencies)
                        {
                            _references.Add(new StructureReferenceImpl(currentAgency1, null, null, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Any)));
                        }
                    }

                    // No need to process any more information, this is a subscription for everything
                    break;
                }

                AddEventSubscriptions(repositoryEvent.AgencyScheme, agencies, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.AgencyScheme));
                AddEventSubscriptions(repositoryEvent.AttachmentConstraint, agencies, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.AttachmentConstraint));

                // addEventSubscriptions(repositoryEvent.getCategorisationList(), agencies, SdmxStructureType.C);
                AddEventSubscriptions(repositoryEvent.CategoryScheme, agencies, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CategoryScheme));
                AddEventSubscriptions(repositoryEvent.Codelist, agencies, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeList));
                AddEventSubscriptions(repositoryEvent.ConceptScheme, agencies, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ConceptScheme));
                AddEventSubscriptions(repositoryEvent.ContentConstraint, agencies, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ContentConstraint));
                AddEventSubscriptions(repositoryEvent.DataProviderScheme, agencies, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DataProviderScheme));
                AddEventSubscriptions(repositoryEvent.DataConsmerScheme, agencies, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DataConsumerScheme));
                AddEventSubscriptions(repositoryEvent.Dataflow, agencies, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow));
                AddEventSubscriptions(repositoryEvent.HierarchicalCodelist, agencies, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.HierarchicalCodelist));
                AddEventSubscriptions(repositoryEvent.KeyFamily, agencies, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dsd));
                AddEventSubscriptions(repositoryEvent.Metadataflow, agencies, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataFlow));
                AddEventSubscriptions(repositoryEvent.MetadataStructureDefinition, agencies, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Msd));
                AddEventSubscriptions(repositoryEvent.OrganisationUnitScheme, agencies, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.OrganisationUnitScheme));
                AddEventSubscriptions(repositoryEvent.Process, agencies, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Process));
                AddEventSubscriptions(repositoryEvent.ProvisionAgreement, agencies, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ProvisionAgreement));
                AddEventSubscriptions(repositoryEvent.ReportingTaxonomy, agencies, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ReportingTaxonomy));
                AddEventSubscriptions(repositoryEvent.StructureSet, agencies, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.StructureSet));
            }
        }

        /// <summary>
        /// Builds the data registration events.
        /// </summary>
        /// <param name="eventSelector">The event selector.</param>
        private void BuildDataRegistrationEvents(EventSelectorType eventSelector)
        {
            foreach (DataRegistrationEventsType repositoryEvent2 in eventSelector.DataRegistrationEvents)
            {
                _subscriptionType = SubscriptionEnumType.DataRegistration;
                if (repositoryEvent2.AllEvents != null)
                {
                    _references.Add(new StructureReferenceImpl(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Any)));

                    // No need to process any more information, this is a subscription for everything
                    break;
                }

                AddEventSubscriptions(repositoryEvent2.DataflowReference, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow));
                AddEventSubscriptions(repositoryEvent2.KeyFamilyReference, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dsd));
                AddEventSubscriptions(repositoryEvent2.ProvisionAgreement);
                AddEventSubscriptions(repositoryEvent2.Category);
                AddEventSubscriptions(repositoryEvent2.DataProvider);
            }
        }

        /// <summary>
        /// Builds the metadata registration events.
        /// </summary>
        /// <param name="eventSelector">The event selector.</param>
        private void BuildMetadataRegistrationEvents(EventSelectorType eventSelector)
        {
            foreach (MetadataRegistrationEventsType repositoryEvent3 in eventSelector.MetadataRegistrationEvents)
            {
                _subscriptionType = SubscriptionEnumType.MetadataRegistration;
                if (repositoryEvent3.AllEvents != null)
                {
                    _references.Add(new StructureReferenceImpl(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Any)));

                    // No need to process any more information, this is a subscription for everything
                    break;
                }

                AddEventSubscriptions(repositoryEvent3.MetadataflowReference, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataFlow));
                AddEventSubscriptions(repositoryEvent3.MetadataStructureDefinitionReference, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Msd));
                AddEventSubscriptions(repositoryEvent3.ProvisionAgreement);
                AddEventSubscriptions(repositoryEvent3.Category);
                AddEventSubscriptions(repositoryEvent3.DataProvider);
            }
        }
    }
}