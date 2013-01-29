// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TestIdentifiableRefObjetcImpl.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Test unit class for <see cref="IdentifiableRefObjetcImpl" />
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace SdmxApiTests.UtilTests
{
    using System;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    ///     Test unit class for <see cref="IdentifiableRefObjetcImpl" />
    /// </summary>
    [TestFixture]
    public class TestIdentifiableRefObjetcImpl
    {
        #region Public Methods and Operators

        /// <summary>
        ///     Test method for <see cref="IdentifiableRefObjetcImpl" />
        /// </summary>
        [Test]
        public void Test()
        {
            foreach (SdmxStructureType sdmxStructureType in SdmxStructureType.Values)
            {
                if (sdmxStructureType.IsIdentifiable)
                {
                    if (sdmxStructureType.ParentStructureType != null
                        && sdmxStructureType.ParentStructureType.IsMaintainable)
                    {
                        Uri urn = sdmxStructureType.ParentStructureType.GenerateUrn("AGENCY", "ID", "2.2");
                        SdmxStructureType targetObj = sdmxStructureType;
                        var result = new IdentifiableRefObjetcImpl(new StructureReferenceImpl(urn), "TEST", targetObj);
                        Assert.AreEqual(result.StructureEnumType.EnumType, targetObj.EnumType);
                        Assert.AreEqual("TEST", result.Id);
                        Assert.IsNull(result.ChildReference);
                        Assert.IsNull(result.ParentIdentifiableReference);
                        Assert.AreEqual(
                            sdmxStructureType.ParentStructureType, 
                            result.ParentMaintainableReferece.MaintainableStructureEnumType);
                        var ids = new[] { "1", "2", "A", "B" };
                        result = new IdentifiableRefObjetcImpl(new StructureReferenceImpl(urn), ids, targetObj);
                        Assert.AreEqual(result.StructureEnumType.EnumType, targetObj.EnumType);
                        Assert.AreEqual("1", result.Id);
                        Assert.AreEqual("2", result.ChildReference.Id);
                        Assert.IsNotNull(result.ChildReference);
                        Assert.IsNotNull(result.ChildReference.ParentIdentifiableReference);
                        Assert.IsNull(result.ParentIdentifiableReference);
                        Assert.AreEqual(
                            sdmxStructureType.ParentStructureType, 
                            result.ParentMaintainableReferece.MaintainableStructureEnumType);
                        IIdentifiableRefObject child = result;
                        for (int i = 0; i < ids.Length; i++)
                        {
                            string id = ids[i];
                            Assert.AreEqual(id, child.Id);
                            child = child.ChildReference;
                        }
                    }
                }
            }
        }

        #endregion
    }
}