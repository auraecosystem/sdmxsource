using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;

namespace SdmxObjectsTests
{
    internal class BenchmarkTextWrapper
    {
        private static readonly int size = 10000000;
        [Test]
        public void UsingImmutableTextWrapper()
        {
            for (int i = 0; i < size; i++)
            {
                var mutable = new TextTypeWrapperMutableCore();
                mutable.Locale = "en";
                mutable.Value = "test " + i.ToString(CultureInfo.InvariantCulture);
                new TextTypeWrapperImpl(mutable, null);
            }
        }
        [Test]
        public void UsingSingleTextWrapper()
        {
            for (int i = 0; i < size; i++)
            {
                var mutable = new TextTypeWrapperMutableCore();
                mutable.Locale = "en";
                mutable.Value = "test " + i.ToString(CultureInfo.InvariantCulture);
                mutable.CreateImmutable(null);
            }
        }

    }
}
