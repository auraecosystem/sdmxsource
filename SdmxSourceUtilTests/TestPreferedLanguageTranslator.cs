namespace SdmxSourceUtilTests
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Translator;

    [TestFixture]
    public class TestPreferedLanguageTranslator
    {
        private readonly CultureInfo _itCultureInfo = CultureInfo.GetCultureInfo("it");
        private readonly CultureInfo _frCultureInfo = CultureInfo.GetCultureInfo("fr");
        private readonly CultureInfo _enCultureInfo = CultureInfo.GetCultureInfo("en");
        private const string ItValue = "itValue";
        private const string FrValue = "frValue";
        private const string EnValue = "enValue";

        [Test]
        public void TestPreferedLanguageTranslatorValidation()
        {
            Assert.Throws<ArgumentNullException>(() => new PreferedLanguageTranslator(null));
            Assert.Throws<ArgumentException>(() => new PreferedLanguageTranslator(new List<CultureInfo>()));
        }

        [Test]
        public void TestGetTranslationFromCultureInfoDictionary()
        {
            Assert.AreEqual(string.Empty, new PreferedLanguageTranslator(new List<CultureInfo>() {_itCultureInfo})
                .GetTranslation(new Dictionary<CultureInfo, string>() {{_frCultureInfo, FrValue}}));

            Assert.AreEqual(ItValue, new PreferedLanguageTranslator(new List<CultureInfo>() {_itCultureInfo})
                .GetTranslation(new Dictionary<CultureInfo, string>() {{_itCultureInfo, ItValue}}));

            Assert.AreEqual(FrValue, new PreferedLanguageTranslator(new List<CultureInfo>() {_itCultureInfo, _frCultureInfo, _enCultureInfo})
                .GetTranslation(new Dictionary<CultureInfo, string>() {{_frCultureInfo, FrValue}}));

            Assert.AreEqual(FrValue, new PreferedLanguageTranslator(new List<CultureInfo>() {_itCultureInfo, _frCultureInfo, _enCultureInfo})
                .GetTranslation(new Dictionary<CultureInfo, string>()
                {
                    {_frCultureInfo, FrValue},
                    {_enCultureInfo, EnValue}
                }));

            Assert.AreEqual(ItValue, new PreferedLanguageTranslator(new List<CultureInfo>() {_itCultureInfo, _frCultureInfo, _enCultureInfo})
                .GetTranslation(new Dictionary<CultureInfo, string>()
                {
                    {_frCultureInfo, FrValue},
                    {_enCultureInfo, EnValue},
                    {_itCultureInfo, ItValue}
                }));
        }

        [Test]
        public void TestGetTranslationFromTextTypeWrapperList()
        {
            Assert.AreEqual(string.Empty, new PreferedLanguageTranslator(new List<CultureInfo>() {_itCultureInfo})
                .GetTranslation(new List<ITextTypeWrapper> {new TextTypeWrapperImpl(_frCultureInfo.TwoLetterISOLanguageName, FrValue, null)}));

            Assert.AreEqual(ItValue, new PreferedLanguageTranslator(new List<CultureInfo>() {_itCultureInfo})
                .GetTranslation(new List<ITextTypeWrapper> {new TextTypeWrapperImpl(_itCultureInfo.TwoLetterISOLanguageName, ItValue, null)}));

            Assert.AreEqual(FrValue, new PreferedLanguageTranslator(new List<CultureInfo>() {_itCultureInfo, _frCultureInfo, _enCultureInfo})
                .GetTranslation(new List<ITextTypeWrapper> {new TextTypeWrapperImpl(_frCultureInfo.TwoLetterISOLanguageName, FrValue, null)}));

            Assert.AreEqual(FrValue, new PreferedLanguageTranslator(new List<CultureInfo>() {_itCultureInfo, _frCultureInfo, _enCultureInfo})
                .GetTranslation(new List<ITextTypeWrapper>
                {
                    new TextTypeWrapperImpl(_frCultureInfo.TwoLetterISOLanguageName, FrValue, null),
                    new TextTypeWrapperImpl(_enCultureInfo.TwoLetterISOLanguageName, EnValue, null)
                }));

            Assert.AreEqual(ItValue, new PreferedLanguageTranslator(new List<CultureInfo>() {_itCultureInfo, _frCultureInfo, _enCultureInfo})
                .GetTranslation(new List<ITextTypeWrapper>
                {
                    new TextTypeWrapperImpl(_frCultureInfo.TwoLetterISOLanguageName, FrValue, null),
                    new TextTypeWrapperImpl(_enCultureInfo.TwoLetterISOLanguageName, EnValue, null),
                    new TextTypeWrapperImpl(_itCultureInfo.TwoLetterISOLanguageName, ItValue, null)
                }));
        }
    }
}