// -----------------------------------------------------------------------
// <copyright file="IConstrainableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     A constrainable @object is one which can have constraints associated with it.
    ///     <p />
    ///     Constraints are not `by composition` but `by reference` therefore a constraint can only reference a constrainable
    ///     artifact,
    ///     a constrainable artifact does not contain the constraint.
    /// </summary>
    public interface IConstrainableObject : IIdentifiableObject
    {
        /// <summary>
        ///     Gets the cross referenced constrains.
        ///     <li>Registration would return reference to a provision agreement</li>
        ///     <li>Provision Agreement would return a reference to a dataflow and a Data Provider</li>
        ///     <li>Dataflow would return a reference to a data structure</li>
        ///     <li>Data Structure would return null</li>
        ///     (example a provision agreement would return a reference to a dataflow)
        /// </summary>
        IList<ICrossReference> CrossReferencedConstrainables { get; }
    }
}