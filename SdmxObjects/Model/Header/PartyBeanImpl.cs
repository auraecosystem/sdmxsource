// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PartyBeanImpl.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The party core.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text.RegularExpressions;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Util;

    using TextType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.common.TextType;

    /// <summary>
    ///   The party core.
    /// </summary>
    [Serializable]
    public class PartyCore : IParty
    {
        #region Fields

        /// <summary>
        ///   The _name.
        /// </summary>
        private readonly IDictionary<string, string> _name;

        /// <summary>
        ///   The contacts.
        /// </summary>
        private readonly IList<IContact> contacts;

        /// <summary>
        ///   The id.
        /// </summary>
        private readonly string id;

        /// <summary>
        ///   The time zone.
        /// </summary>
        private readonly string timeZone;

        private static readonly Regex _timeZoneRegex = new Regex("^(\\+|\\-)(14:00|((0[0-9]|1[0-3]):[0-5][0-9]))$", RegexOptions.Compiled);

        #endregion

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM ATTRIBUTES               ////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="PartyCore"/> class.
        /// </summary>
        /// <param name="name0">
        /// The name 0. 
        /// </param>
        /// <param name="id1">
        /// The id 1. 
        /// </param>
        /// <param name="contacts2">
        /// The contacts 2. 
        /// </param>
        /// <param name="timeZone3">
        /// The time zone 3. 
        /// </param>
        public PartyCore(IDictionary<string, string> name0, string id1, IList<IContact> contacts2, string timeZone3)
            : this()
        {
            if (name0 != null)
            {
                this._name = new Dictionary<string, string>(name0, StringComparer.Ordinal);
            }

            this.id = id1;
            if (contacts2 != null)
            {
                this.contacts = new List<IContact>(contacts2);
            }

            this.timeZone = timeZone3;
            this.Validate();
        }

        /////////////////////////////////////////////////////////////////////////////////////////////////
        //////////BUILD FROM V2.1 SCHEMA        /////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Initializes a new instance of the <see cref="PartyCore"/> class.
        /// </summary>
        /// <param name="partyType">
        /// The party type. 
        /// </param>
        public PartyCore(PartyType partyType)
            : this()
        {
            this.id = partyType.id;
            if (ObjectUtil.ValidCollection(partyType.Name))
            {
                foreach (Name tt in partyType.Name)
                {
                    this._name.Add(tt.lang, tt.TypedValue);
                }
            }

            if (ObjectUtil.ValidCollection(partyType.Contact))
            {
                foreach (ContactType contactType in partyType.Contact)
                {
                    this.contacts.Add(new ContactImpl(contactType));
                }
            }

            this.Validate();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PartyCore"/> class.
        /// </summary>
        /// <param name="senderType">
        /// The sender type. 
        /// </param>
        public PartyCore(SenderType senderType)
            : this()
        {
            this.id = senderType.id;
            if (ObjectUtil.ValidCollection(senderType.Name))
            {
                foreach (Name tt in senderType.Name)
                {
                    this._name.Add(tt.lang, tt.TypedValue);
                }
            }

            if (ObjectUtil.ValidCollection(senderType.Contact))
            {
                foreach (ContactType contactType in senderType.Contact)
                {
                    this.contacts.Add(new ContactImpl(contactType));
                }
            }

            this.timeZone = senderType.Timezone;
            this.Validate();
        }

        /////////////////////////////////////////////////////////////////////////////////////////////////
        //////////BUILD FROM V2.0 SCHEMA        /////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Initializes a new instance of the <see cref="PartyCore"/> class.
        /// </summary>
        /// <param name="partyType">
        /// The party type. 
        /// </param>
        public PartyCore(Org.Sdmx.Resources.SdmxMl.Schemas.V20.message.PartyType partyType)
            : this()
        {
            this.id = partyType.id;
            if (ObjectUtil.ValidCollection(partyType.Name))
            {
                foreach (TextType tt in partyType.Name)
                {
                    // Default to English if lang is missing
                    string lang = tt.lang ?? CultureInfo.CreateSpecificCulture("en").TwoLetterISOLanguageName;
                    this._name.Add(lang, tt.TypedValue);
                }
            }

            if (ObjectUtil.ValidCollection(partyType.Contact))
            {
                foreach (Org.Sdmx.Resources.SdmxMl.Schemas.V20.message.ContactType contactType in partyType.Contact)
                {
                    this.contacts.Add(new ContactImpl(contactType));
                }
            }

            this.Validate();
        }

        /////////////////////////////////////////////////////////////////////////////////////////////////
        //////////BUILD FROM V1.0 SCHEMA        /////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Initializes a new instance of the <see cref="PartyCore"/> class.
        /// </summary>
        /// <param name="partyType">
        /// The party type. 
        /// </param>
        public PartyCore(Org.Sdmx.Resources.SdmxMl.Schemas.V10.message.PartyType partyType)
            : this()
        {
            this.id = partyType.id;
            if (ObjectUtil.ValidCollection(partyType.Name))
            {
                foreach (Org.Sdmx.Resources.SdmxMl.Schemas.V10.common.TextType tt in partyType.Name)
                {
                    // Default to English if lang is missing
                    string lang = tt.lang ?? CultureInfo.CreateSpecificCulture("en").TwoLetterISOLanguageName;
                    this._name.Add(lang, tt.TypedValue);
                }
            }

            if (ObjectUtil.ValidCollection(partyType.Contact))
            {
                foreach (Org.Sdmx.Resources.SdmxMl.Schemas.V10.message.ContactType contactType in partyType.Contact)
                {
                    this.contacts.Add(new ContactImpl(contactType));
                }
            }

            this.Validate();
        }

        /// <summary>
        ///   Prevents a default instance of the <see cref="PartyCore" /> class from being created.
        /// </summary>
        private PartyCore()
        {
            this._name = new Dictionary<string, string>(StringComparer.Ordinal);
            this.contacts = new List<IContact>();
        }

        #endregion

        /////////////////////////////////////////////////////////////////////////////////////////////////
        //////////VALIDATE                        /////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////
        #region Public Properties

        /// <summary>
        ///   Gets the contacts.
        /// </summary>
        public virtual IList<IContact> Contacts
        {
            get
            {
                return new List<IContact>(this.contacts);
            }
        }

        /// <summary>
        ///   Gets the id.
        /// </summary>
        public virtual string Id
        {
            get
            {
                return this.id;
            }
        }

        /// <summary>
        ///   Gets the name.
        /// </summary>
        public virtual IDictionary<string, string> Name
        {
            get
            {
                return new Dictionary<string, string>(this._name);
            }
        }

        /// <summary>
        ///   Gets the time zone.
        /// </summary>
        public virtual string TimeZone
        {
            get
            {
                return this.timeZone;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        ///   The validate.
        /// </summary>
        /// <exception cref="ValidationException">Throws Validate exception.</exception>
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(this.id))
            {
                throw new ValidationException("Party missing mandatory id");
            }

            if (this.timeZone != null)
            {
                // Pattern idPattern = ILOG.J2CsMapping.Text.Pattern.Compile("(\\+|\\-)(14:00|((0[0-9]|1[0-3]):[0-5][0-9]))");
                if (!_timeZoneRegex.IsMatch(this.timeZone))
                {
                    throw new ValidationException(
                        "Time zone '" + this.timeZone
                        +
                        "' is in an invalid format. please ensure the format matches the patttern (\\+|\\-)(14:00|((0[0-9]|1[0-3]):[0-5][0-9]) example +12:30");
                }
            }

            ReplaceNullKeyWithDefaultLocale(this._name);
        }

        #endregion

        #region Methods

        /// <summary>
        /// For a map containing locale,value.  Replaces any null keys and replaces them with Locale.ENGLISH.getLanguage()
        /// </summary>
        /// <param name="map">Map dictionary
        /// </param>
        private static void ReplaceNullKeyWithDefaultLocale(IDictionary<string, string> map)
        {
            //// in .NET Dictionary<TKey,TValue> you cannot use null as a key. TODO remove this.
            ////if (map.ContainsKey(null))
            ////{
            ////    string defaultName = map[null];
            ////    map.Remove(null);
            ////    map.Add(System.Globalization.CultureInfo.CreateSpecificCulture("en").TwoLetterISOLanguageName, defaultName);
            ////}
        }

        #endregion

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////CONTACTS - INNER CLASS            ///////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///   The contact impl.
        /// </summary>
        [Serializable]
        public class ContactImpl : IContact
        {
            #region Fields

            /// <summary>
            ///   The departments.
            /// </summary>
            private readonly IDictionary<string, string> departments;

            /// <summary>
            ///   The email.
            /// </summary>
            private readonly IList<string> email;

            /// <summary>
            ///   The fax.
            /// </summary>
            private readonly IList<string> fax;

            /// <summary>
            ///   The name.
            /// </summary>
            private readonly IDictionary<string, string> name;

            /// <summary>
            ///   The role.
            /// </summary>
            private readonly IDictionary<string, string> role;

            /// <summary>
            ///   The telephone.
            /// </summary>
            private readonly IList<string> telephone;

            /// <summary>
            ///   The uri.
            /// </summary>
            private readonly IList<string> uri;

            /// <summary>
            ///   The x 400.
            /// </summary>
            private readonly IList<string> x400;

            #endregion

            ///////////////////////////////////////////////////////////////////////////////////////////////////
            ////////////BUILD FROM ATTRIBUTES               ////////////////////////////////////////////////////
            ///////////////////////////////////////////////////////////////////////////////////////////////////
            #region Constructors and Destructors

            /// <summary>
            /// Initializes a new instance of the <see cref="ContactImpl"/> class.
            /// </summary>
            /// <param name="name0">
            /// The name 0. 
            /// </param>
            /// <param name="role1">
            /// The role 1. 
            /// </param>
            /// <param name="departments2">
            /// The departments 2. 
            /// </param>
            /// <param name="email3">
            /// The email 3. 
            /// </param>
            /// <param name="fax4">
            /// The fax 4. 
            /// </param>
            /// <param name="telephone5">
            /// The telephone 5. 
            /// </param>
            /// <param name="uri6">
            /// The uri 6. 
            /// </param>
            /// <param name="x4007">
            /// The x 4007. 
            /// </param>
            public ContactImpl(
                IDictionary<string, string> name0, 
                IDictionary<string, string> role1, 
                IDictionary<string, string> departments2, 
                IList<string> email3, 
                IList<string> fax4, 
                IList<string> telephone5, 
                IList<string> uri6, 
                IList<string> x4007)
                : this()
            {
                if (name0 != null)
                {
                    this.name = new Dictionary<string, string>(name0, StringComparer.Ordinal);
                }

                if (role1 != null)
                {
                    this.role = new Dictionary<string, string>(role1);
                }

                if (departments2 != null)
                {
                    this.departments = new Dictionary<string, string>(departments2);
                }

                if (email3 != null)
                {
                    this.email = new List<string>(email3);
                }

                if (fax4 != null)
                {
                    this.fax = new List<string>(fax4);
                }

                if (telephone5 != null)
                {
                    this.telephone = new List<string>(telephone5);
                }

                if (uri6 != null)
                {
                    this.uri = new List<string>(uri6);
                }

                if (x4007 != null)
                {
                    this.x400 = new List<string>(x4007);
                }
            }

            ///////////////////////////////////////////////////////////////////////////////////////////////////
            ////////////BUILD FROM V2.1 SCHEMA            ///////////////////////////////////////////////////////
            ///////////////////////////////////////////////////////////////////////////////////////////////////

            /// <summary>
            /// Initializes a new instance of the <see cref="ContactImpl"/> class.
            /// </summary>
            /// <param name="contactType">
            /// The contact type. 
            /// </param>
            public ContactImpl(ContactType contactType)
                : this()
            {
                if (ObjectUtil.ValidCollection(contactType.Department))
                {
                    foreach (Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common.TextType tt in contactType.Department)
                    {
                        this.departments.Add(tt.lang, tt.TypedValue);
                    }
                }

                if (ObjectUtil.ValidCollection(contactType.Email))
                {
                    this.email = new List<string>(contactType.Email);
                }

                if (ObjectUtil.ValidCollection(contactType.Fax))
                {
                    this.fax = new List<string>(contactType.Fax);
                }

                if (ObjectUtil.ValidCollection(contactType.Name))
                {
                    foreach (Name tt0 in contactType.Name)
                    {
                        this.name.Add(tt0.lang, tt0.TypedValue);
                    }
                }

                if (ObjectUtil.ValidCollection(contactType.Role))
                {
                    foreach (Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common.TextType tt1 in contactType.Role)
                    {
                        this.role.Add(tt1.lang, tt1.TypedValue);
                    }
                }

                if (ObjectUtil.ValidCollection(contactType.Telephone))
                {
                    this.telephone = new List<string>(contactType.Telephone);
                }

                if (ObjectUtil.ValidCollection(contactType.URI))
                {
                    this.uri = new List<string>(contactType.URI.Select(x => this.uri.ToString()).ToList());
                }

                if (ObjectUtil.ValidCollection(contactType.X400))
                {
                    this.x400 = new List<string>(contactType.X400);
                }

                this.Validate();
            }

            ///////////////////////////////////////////////////////////////////////////////////////////////////
            ////////////BUILD FROM V2.0 SCHEMA            ///////////////////////////////////////////////////////
            ///////////////////////////////////////////////////////////////////////////////////////////////////

            /// <summary>
            /// Initializes a new instance of the <see cref="ContactImpl"/> class.
            /// </summary>
            /// <param name="contactType">
            /// The contact type. 
            /// </param>
            public ContactImpl(Org.Sdmx.Resources.SdmxMl.Schemas.V20.message.ContactType contactType)
                : this()
            {
                if (ObjectUtil.ValidCollection(contactType.Department))
                {
                    foreach (TextType tt in contactType.Department)
                    {
                        this.departments.Add(tt.lang, tt.TypedValue);
                    }
                }

                if (ObjectUtil.ValidCollection(contactType.Email))
                {
                    this.email = new List<string>(contactType.Email);
                }

                if (ObjectUtil.ValidCollection(contactType.Fax))
                {
                    this.fax = new List<string>(contactType.Fax);
                }

                if (ObjectUtil.ValidCollection(contactType.Name))
                {
                    foreach (TextType tt0 in contactType.Name)
                    {
                        // Default to English if lang is missing
                        string lang = tt0.lang ?? CultureInfo.CreateSpecificCulture("en").TwoLetterISOLanguageName;
                        this.name.Add(lang, tt0.TypedValue);
                    }
                }

                if (ObjectUtil.ValidCollection(contactType.Role))
                {
                    foreach (TextType tt1 in contactType.Role)
                    {
                        // Default to English if lang is missing
                        string lang2 = tt1.lang ?? CultureInfo.CreateSpecificCulture("en").TwoLetterISOLanguageName;
                        this.role.Add(lang2, tt1.TypedValue);
                    }
                }

                if (ObjectUtil.ValidCollection(contactType.Telephone))
                {
                    this.telephone = new List<string>(contactType.Telephone);
                }

                if (ObjectUtil.ValidCollection(contactType.URI))
                {
                    this.uri = new List<string>(contactType.URI.Select(x => this.uri.ToString()).ToList());
                }

                if (ObjectUtil.ValidCollection(contactType.X400))
                {
                    this.x400 = new List<string>(contactType.X400);
                }

                this.Validate();
            }

            ///////////////////////////////////////////////////////////////////////////////////////////////////
            ////////////BUILD FROM V1.0 SCHEMA            ///////////////////////////////////////////////////////
            ///////////////////////////////////////////////////////////////////////////////////////////////////

            /// <summary>
            /// Initializes a new instance of the <see cref="ContactImpl"/> class.
            /// </summary>
            /// <param name="contactType">
            /// The contact type. 
            /// </param>
            public ContactImpl(Org.Sdmx.Resources.SdmxMl.Schemas.V10.message.ContactType contactType)
                : this()
            {
                if (ObjectUtil.ValidCollection(contactType.Department))
                {
                    foreach (Org.Sdmx.Resources.SdmxMl.Schemas.V10.common.TextType tt in contactType.Department)
                    {
                        this.departments.Add(tt.lang, tt.TypedValue);
                    }
                }

                if (ObjectUtil.ValidCollection(contactType.Email))
                {
                    this.email = new List<string>(contactType.Email);
                }

                if (ObjectUtil.ValidCollection(contactType.Fax))
                {
                    this.fax = new List<string>(contactType.Fax);
                }

                if (ObjectUtil.ValidCollection(contactType.Name))
                {
                    foreach (Org.Sdmx.Resources.SdmxMl.Schemas.V10.common.TextType tt0 in contactType.Name)
                    {
                        // Default to English if lang is missing
                        string lang = tt0.lang ?? CultureInfo.CreateSpecificCulture("en").TwoLetterISOLanguageName;
                        this.name.Add(lang, tt0.TypedValue);
                    }
                }

                if (ObjectUtil.ValidCollection(contactType.Role))
                {
                    foreach (Org.Sdmx.Resources.SdmxMl.Schemas.V10.common.TextType tt1 in contactType.Role)
                    {
                        // Default to English if lang is missing
                        string lang2 = tt1.lang ?? CultureInfo.CreateSpecificCulture("en").TwoLetterISOLanguageName;
                        this.role.Add(lang2, tt1.TypedValue);
                    }
                }

                if (ObjectUtil.ValidCollection(contactType.Telephone))
                {
                    this.telephone = new List<string>(contactType.Telephone);
                }

                if (ObjectUtil.ValidCollection(contactType.URI))
                {
                    this.uri = new List<string>(contactType.URI.Select(x => this.uri.ToString()).ToList());
                }

                if (ObjectUtil.ValidCollection(contactType.X400))
                {
                    this.x400 = new List<string>(contactType.X400);
                }

                this.Validate();
            }

            /// <summary>
            ///   Prevents a default instance of the <see cref="ContactImpl" /> class from being created.
            /// </summary>
            private ContactImpl()
            {
                this.name = new Dictionary<string, string>(StringComparer.Ordinal);
                this.role = new Dictionary<string, string>(StringComparer.Ordinal);
                this.departments = new Dictionary<string, string>(StringComparer.Ordinal);
                this.email = new List<string>();
                this.fax = new List<string>();
                this.telephone = new List<string>();
                this.uri = new List<string>();
                this.x400 = new List<string>();
            }

            #endregion

            #region Public Properties

            /// <summary>
            ///   Gets the departments.
            /// </summary>
            public virtual IDictionary<string, string> Departments
            {
                get
                {
                    return new Dictionary<string, string>(this.departments);
                }
            }

            /// <summary>
            ///   Gets the email.
            /// </summary>
            public virtual IList<string> Email
            {
                get
                {
                    return new List<string>(this.email);
                }
            }

            /// <summary>
            ///   Gets the fax.
            /// </summary>
            public virtual IList<string> Fax
            {
                get
                {
                    return new List<string>(this.fax);
                }
            }

            /// <summary>
            ///   Gets the name.
            /// </summary>
            public virtual IDictionary<string, string> Name
            {
                get
                {
                    return new Dictionary<string, string>(this.name);
                }
            }

            /// <summary>
            ///   Gets the role.
            /// </summary>
            public virtual IDictionary<string, string> Role
            {
                get
                {
                    return new Dictionary<string, string>(this.role);
                }
            }

            /// <summary>
            ///   Gets the telephone.
            /// </summary>
            public virtual IList<string> Telephone
            {
                get
                {
                    return new List<string>(this.telephone);
                }
            }

            /// <summary>
            ///   Gets the uri.
            /// </summary>
            public virtual IList<string> Uri
            {
                get
                {
                    return new List<string>(this.uri);
                }
            }

            /// <summary>
            ///   Gets the x 400.
            /// </summary>
            public virtual IList<string> X400
            {
                get
                {
                    return new List<string>(this.x400);
                }
            }

            #endregion

            #region Public Methods and Operators

            /// <summary>
            ///   The validate.
            /// </summary>
            public void Validate()
            {
                ReplaceNullKeyWithDefaultLocale(this.name);
                ReplaceNullKeyWithDefaultLocale(this.role);
                ReplaceNullKeyWithDefaultLocale(this.departments);
            }

            #endregion
        }
    }
}