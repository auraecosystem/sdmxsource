// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ObservationAction.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   For a 2.1 REST data query, this enum contains a list of the parameters.
//   <p />
//   Observable action; possible options are:
//   <ul>
//    <li>active - Active observations, regardless of when they were added or updated will be returned</li>
//    <li>added - Newly added observations will be returned</li>
//    <li>updated - Only updated observations will be returned</li>
//    <li>deleted - Only deleted observations will be returned</li>
//   </ul>
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    #region Using directives

    using System;
    using System.Collections.Generic;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Exception;

    #endregion


    /// <summary>
    ///     For a 2.1 REST data query, this enum contains a list of the parameters.
    ///     <p />
    ///     Observable action; possible options are:
    ///     <ul>
    ///      <li>active - Active observations, regardless of when they were added or updated will be returned</li>
    ///      <li>added - Newly added observations will be returned</li>
    ///      <li>updated - Only updated observations will be returned</li>
    ///      <li>deleted - Only deleted observations will be returned</li>
    ///     </ul>
    /// </summary>
    public enum ObservableActionEnumType
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0,

        /// <summary>
        ///     Active observations, regardless of when they were added or updated will be returned
        /// </summary>
        Active,

        /// <summary>
        ///     Newly added observations will be returned
        /// </summary>
        Added,

        /// <summary>
        ///     Only updated observations will be returned
        /// </summary>
        Updated,

        /// <summary>
        ///     Only deleted observations will be returned
        /// </summary>
        Deleted
    }

    /// <summary>
    /// The observable action
    /// </summary>
    public class ObservableAction : BaseConstantType<ObservableActionEnumType>
    {

        #region Static Fields

        /// <summary>
        ///     The _instances.
        /// </summary>
        private static readonly Dictionary<ObservableActionEnumType, ObservableAction> Instances =
            new Dictionary<ObservableActionEnumType, ObservableAction>
                {
                    {
                        ObservableActionEnumType.Active, 
                        new ObservableAction(
                        ObservableActionEnumType.Active, 
                        "active")
                    }, 
                    {
                        ObservableActionEnumType.Added, 
                        new ObservableAction(
                        ObservableActionEnumType.Added, 
                        "added")
                    }, 
                    {
                        ObservableActionEnumType.Updated, 
                        new ObservableAction(
                        ObservableActionEnumType.Updated, 
                        "updated")
                    }, 
                    {
                        ObservableActionEnumType.Deleted, 
                        new ObservableAction(
                        ObservableActionEnumType.Deleted, 
                        "deleted")
                    }
                };

        #endregion

        #region Fields

        /// <summary>
        ///     The _obsAction.
        /// </summary>
        private readonly string _obsAction;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservableAction"/> class.
        /// </summary>
        /// <param name="enumType">
        /// The enum type
        /// </param>
        /// <param name="obsAction">
        /// The obsAction
        /// </param>
        private ObservableAction(ObservableActionEnumType enumType, string obsAction)
            : base(enumType)
        {
            this._obsAction = obsAction;
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets the instances of <see cref="ObservableAction" />
        /// </summary>
        public static IEnumerable<ObservableAction> Values
        {
            get
            {
                return Instances.Values;
            }
        }

        /// <summary>
        ///     Gets the obsAction.
        /// </summary>
        public string ObservationAction
        {
            get
            {
                return this._obsAction;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets the instance of <see cref="ObservableAction"/> mapped to <paramref name="enumType"/>
        /// </summary>
        /// <param name="enumType">
        /// The <c>enum</c> type
        /// </param>
        /// <returns>
        /// the instance of <see cref="ObservableAction"/> mapped to <paramref name="enumType"/>
        /// </returns>
        public static ObservableAction GetFromEnum(ObservableActionEnumType enumType)
        {
            ObservableAction output;
            if (Instances.TryGetValue(enumType, out output))
            {
                return output;
            }

            return null;
        }

        /// <summary>
        /// The parse string.
        /// </summary>
        /// <param name="str">
        /// The str.
        /// </param>
        /// <returns>
        /// The <see cref="ObservableAction"/> .
        /// </returns>
        /// <exception cref="SdmxSemmanticException">
        /// Throws Validation Exception
        /// </exception>
        public static ObservableAction ParseString(string str)
        {
            foreach (ObservableAction currentQueryDetail in Values)
            {
                if (currentQueryDetail.ObservationAction.Equals(str, StringComparison.OrdinalIgnoreCase))
                {
                    return currentQueryDetail;
                }
            }

            var sb = new StringBuilder();
            string concat = string.Empty;

            foreach (ObservableAction currentQueryDetail in Values)
            {
                sb.Append(concat + currentQueryDetail.ObservationAction);
                concat = ", ";
            }

            throw new SdmxSemmanticException("Unknown Parameter " + str + " allowed parameters: " + sb.ToString());

        }

        #endregion

    }
}
