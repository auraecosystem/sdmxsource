// -----------------------------------------------------------------------
// <copyright file="SubscriptionMutableCore.cs" company="EUROSTAT">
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
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Registry;

    /// <summary>
    ///     The subscription mutable core.
    /// </summary>
    [Serializable]
    public class SubscriptionMutableCore : MaintainableMutableCore<ISubscriptionObject>, ISubscriptionMutableObject
    {
        /// <summary>
        ///     The http post to.
        /// </summary>
        private readonly IList<string> httpPostTo;

        /// <summary>
        ///     The mail to.
        /// </summary>
        private readonly IList<string> mailTo;

        /// <summary>
        ///     The owner.
        /// </summary>
        private IStructureReference owner;

        /// <summary>
        ///     The references.
        /// </summary>
        private IList<IStructureReference> references;

        /// <summary>
        ///     The subscription type.
        /// </summary>
        private SubscriptionEnumType subscriptionType;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SubscriptionMutableCore" /> class.
        /// </summary>
        public SubscriptionMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Subscription))
        {
            this.mailTo = new List<string>();
            this.httpPostTo = new List<string>();
            this.references = new List<IStructureReference>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SubscriptionMutableCore" /> class.
        /// </summary>
        /// <param name="subscription">
        ///     The isubscription.
        /// </param>
        public SubscriptionMutableCore(ISubscriptionObject subscription)
            : base(subscription)
        {
            this.mailTo = new List<string>();
            this.httpPostTo = new List<string>();
            this.references = new List<IStructureReference>();
            if (subscription.HTTPPostTo != null)
            {
                this.httpPostTo = new List<string>(subscription.HTTPPostTo);
            }

            if (subscription.MailTo != null)
            {
                this.mailTo = new List<string>(subscription.MailTo);
            }

            if (subscription.References != null)
            {
                foreach (IStructureReference structureReference in subscription.References)
                {
                    this.references.Add(structureReference.CreateCopy());
                }
            }

            this.StructureType = subscription.StructureType;
            this.owner = subscription.Owner.CreateMutableInstance();
            this.subscriptionType = subscription.SubscriptionType;
        }

        /// <summary>
        ///     Gets the http post to.
        /// </summary>
        public virtual IList<string> HttpPostTo
        {
            get
            {
                return this.httpPostTo;
            }
        }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        public override ISubscriptionObject ImmutableInstance
        {
            get
            {
                return new SubscriptionObjectCore(this);
            }
        }

        /// <summary>
        ///     Gets the mail to.
        /// </summary>
        public virtual IList<string> MailTo
        {
            get
            {
                return this.mailTo;
            }
        }

        /// <summary>
        ///     Gets or sets the owner.
        /// </summary>
        public virtual IStructureReference Owner
        {
            get
            {
                return this.owner;
            }

            set
            {
                this.owner = value;
            }
        }

        /// <summary>
        ///     Gets the references.
        /// </summary>
        public virtual IList<IStructureReference> References
        {
            get
            {
                return new ReadOnlyCollection<IStructureReference>(this.references);
            }
        }

        /// <summary>
        ///     Gets or sets the subscription type.
        /// </summary>
        public virtual SubscriptionEnumType SubscriptionType
        {
            get
            {
                return this.subscriptionType;
            }

            set
            {
                this.subscriptionType = value;
            }
        }

        /// <summary>
        ///     The add reference.
        /// </summary>
        /// <param name="reference">
        ///     The reference.
        /// </param>
        public virtual void AddReference(IStructureReference reference)
        {
            if (this.references == null)
            {
                this.references = new List<IStructureReference>();
            }

            this.references.Add(reference);
        }
    }
}