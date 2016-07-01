namespace Org.Sdmxsource.Translator
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    /// 
    /// </summary>
    public class PreferedLanguageTranslator : ITranslator
    {
        private readonly IList<CultureInfo> _languages;
        private CultureInfo _selectedLanguage;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="languages"></param>
        public PreferedLanguageTranslator(IList<CultureInfo> languages)
        {
            if (languages == null)
            {
                throw new ArgumentNullException("languages");
            }

            if (languages.Count == 0)
            {
                throw new ArgumentException("The language list should contain at least the default language!", "languages");
            }

            _languages = languages;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="textTypeWrapperList"></param>
        /// <returns></returns>
        public string GetTranslation(IList<ITextTypeWrapper> textTypeWrapperList)
        {
            return textTypeWrapperList == null
                ? string.Empty
                : GetTranslation(textTypeWrapperList.ToDictionary(x => CultureInfo.CreateSpecificCulture(x.Locale), y => y.Value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cultureInfoDictionary"></param>
        /// <returns></returns>
        public string GetTranslation(IDictionary<CultureInfo, string> cultureInfoDictionary)
        {
            if (cultureInfoDictionary == null || !cultureInfoDictionary.Any())
            {
                return string.Empty;
            }

            if (_selectedLanguage == null)
            {
                _selectedLanguage = GetSelectedLanguage(cultureInfoDictionary.Keys);
            }

            var cultureInfo = cultureInfoDictionary.Keys.FirstOrDefault(x => x.TwoLetterISOLanguageName == _selectedLanguage.TwoLetterISOLanguageName) ??
                cultureInfoDictionary.Keys.FirstOrDefault(x => x.TwoLetterISOLanguageName == _languages.Last().TwoLetterISOLanguageName);

            return cultureInfo != null ? cultureInfoDictionary[cultureInfo] : string.Empty;
        }

        private CultureInfo GetSelectedLanguage(ICollection<CultureInfo> availableLanguages)
        {
            foreach (var language in _languages)
            {
                var selectedLanguage = availableLanguages.FirstOrDefault(x => x.TwoLetterISOLanguageName.Equals(language.TwoLetterISOLanguageName));

                if (selectedLanguage != null)
                {
                    return selectedLanguage;
                }
            }

            return _languages.Last();
        }
    }
}
