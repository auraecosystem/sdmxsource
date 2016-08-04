namespace Org.Sdmxsource.Translator
{
    using System.Collections.Generic;
    using System.Globalization;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    /// Translator interface.
    /// </summary>
    public interface ITranslator
    {
        /// <summary>
        /// Gets the selected language.
        /// </summary>
        CultureInfo SelectedLanguage { get; }

        /// <summary>
        /// Gets the translation using the selected or default language.
        /// </summary>
        /// <param name="textTypeWrapperList">The textTypeWrapper list.</param>
        /// <returns>The translation.</returns>
        string GetTranslation(IList<ITextTypeWrapper> textTypeWrapperList);

        /// <summary>
        /// Gets the translation using the selected or default language.
        /// </summary>
        /// <param name="translationDictionary">The translation dictionary.</param>
        /// <returns>The translation.</returns>
        string GetTranslation(IDictionary<CultureInfo, string> translationDictionary);
    }
}
