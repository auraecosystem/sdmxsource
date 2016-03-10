// -----------------------------------------------------------------------
// <copyright file="SubmitSubscriptionResponseImpl.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.SubmissionResponse
{
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.SubmissionResponse;

    /// <summary>
    ///     The submit subscription response impl.
    /// </summary>
    public class SubmitSubscriptionResponseImpl : SubmitStructureResponseImpl, ISubmitSubscriptionResponse
    {
        /// <summary>
        ///     The _subscriber id.
        /// </summary>
        private readonly string _subscriberId;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SubmitSubscriptionResponseImpl" /> class.
        /// </summary>
        /// <param name="structureReference">
        ///     The structure reference.
        /// </param>
        /// <param name="errorList">
        ///     The error list.
        /// </param>
        /// <param name="subscriberId">
        ///     The subscriber id.
        /// </param>
        public SubmitSubscriptionResponseImpl(
            IStructureReference structureReference, 
            IErrorList errorList, 
            string subscriberId)
            : base(structureReference, errorList)
        {
            this._subscriberId = subscriberId;
        }

        /// <summary>
        ///     Gets the subscriber assigned id.
        /// </summary>
        public virtual string SubscriberAssignedId
        {
            get
            {
                return this._subscriberId;
            }
        }
    }
}