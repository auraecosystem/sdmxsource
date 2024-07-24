using System;
using System.Collections.Generic;
using System.Text;

namespace SdmxCore.Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3.Util
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Org.Sdmxsource.Sdmx.Util.Date;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ValidityPeriod;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Util;

    public static class ValidityPeriodUtil
    {
        /**
         * Determines whether the supplied concept has any Annotations which determine if this Scheme needs to
         * have ValidityPeriods applied to it. If there are, then these Annotations are processed and then removed.
         * @param bean
         */
        public static void ProcessValidityAnnotations(IValidityPeriodMutableObject bean)
        {
            if (bean is CodelistMutableCore)
            {
                ProcessValidityAnnotations((ICodelistMutableObject)bean);
            }
            else
            {
                var validityAnnotations = ((AnnotableMutableCore)bean).GetAnnotationsByType("FR_VALIDITY_PERIOD");
                if (!validityAnnotations.Any())
                {
                    return;
                }

                foreach (var annotationMutableBean in validityAnnotations)
                {
                    SetValidityDates(bean, annotationMutableBean);
                }

                ((AnnotableMutableCore)bean).RemoveAnnotationsByType("FR_VALIDITY_PERIOD");
            }
        }

        private class CompareValidityPeriods : IComparer<IAnnotationMutableObject>
        {
            public int Compare(IAnnotationMutableObject o1, IAnnotationMutableObject o2)
            {
                var thisTitle = o1.Title;
                var thatTitle = o2.Title;

                var thisTitleSplit = thisTitle.Split('/');
                var thisStartDate = thisTitleSplit[0];
                var thisEndDate = thisTitleSplit.Length == 1 ? null : thisTitleSplit[1];

                var thatTitleSplit = thatTitle.Split('/');
                var thatStartDate = thatTitleSplit[0];
                var thatEndDate = thatTitleSplit.Length == 1 ? null : thatTitleSplit[1];

                var thisLowest = GetLowest(thisStartDate, thisEndDate);
                var thatLowest = GetLowest(thatStartDate, thatEndDate);

                return thisLowest.CompareTo(thatLowest);
            }

            private static string GetLowest(string startDate, string endDate)
            {
                if (ObjectUtil.ValidString(startDate) && !ObjectUtil.ValidString(endDate))
                {
                    return startDate;
                }
                if (!ObjectUtil.ValidString(startDate) && ObjectUtil.ValidString(endDate))
                {
                    return endDate;
                }
                var res = startDate.CompareTo(endDate);
                return res < 0 ? startDate : endDate;
            }
        }

        /**
         * Given a Codelist processes the Validity Annotations on that Codelist, setting Validity Periods on the items.
         * @param aCodelist
         */
        public static void ProcessValidityAnnotations(IItemSchemeMutableObject<ICodeMutableObject> aCodelist)
        {
            var hasItemValidity = false;
            var retItems = new List<IItemMutableObject>();
            foreach (var aCode in aCodelist.Items)
            {
                var validityAnnotations = aCode.GetAnnotationsByType("FR_VALIDITY_PERIOD");
                if (!validityAnnotations.Any())
                {
                    retItems.Add(aCode);
                    continue;
                }
                hasItemValidity = true;
                if (validityAnnotations.Count() == 1)
                {
                    var anAnnotation = validityAnnotations.First();
                    aCode.RemoveAnnotationsByType("FR_VALIDITY_PERIOD");
                    SetValidityDates(aCode, anAnnotation);
                    SetCodelistValues(aCode, anAnnotation);
                    retItems.Add(aCode);
                    continue;
                }
                var sortedList = validityAnnotations.ToList();
                sortedList.Sort(new CompareValidityPeriods());
                foreach (var anAnnotation in sortedList)
                {
                    var codeClone = aCode.DeepClone();
                    codeClone.RemoveAnnotationsByType("FR_VALIDITY_PERIOD");
                    SetValidityDates(codeClone, anAnnotation);
                    SetCodelistValues(codeClone, anAnnotation);
                    retItems.Add(codeClone);
                }
            }

            var annotationsByType = aCodelist.GetAnnotationsByType("FR_VALIDITY_TYPE");
            foreach (var anAnnotation in annotationsByType)
            {
                var title = anAnnotation.Title;
                aCodelist.ValidityType = ValidityType.GetValidityType(title);
            }
            aCodelist.RemoveAnnotationsByType("FR_VALIDITY_TYPE");

            aCodelist.ClearItems();

            foreach(var item in retItems)
            {
                aCodelist.AddItem(item);
            }
            if (hasItemValidity)
            {
                if (aCodelist.ValidityType == null || aCodelist.ValidityType == ValidityType.STANDARD)
                {
                    aCodelist.ValidityType = ValidityType.ITEM_VALIDITY;
                }
            }
        }

        private static void SetCodelistValues(ICodeMutableObject codeClone, IAnnotationMutableObject annotationMutableBean)
        {
            var list = annotationMutableBean.Text;
            if (ObjectUtil.ValidCollection(list))
            {
                foreach (var text in list)
                {
                    var value = text.Value;
                    var locale = text.Locale;
                    if (ObjectUtil.ValidString(value))
                    {
                        if (value.Length < 2 || !value.Substring(0, 2).Equals("N:"))
                        {
                            if (!value.Substring(0, 2).Equals("N:"))
                            {
                                var otherNames = list.Where(tt => tt.Value.Substring(0, 2).Equals("N:")).ToList();
                                if (!ObjectUtil.ValidCollection<ITextTypeWrapperMutableObject>(otherNames))
                                {
                                    throw new ArgumentException("There are no names on any of the locales provided, there must be at least one name per item/locale combination");
                                }
                            }
                            else
                            {
                                throw new ArgumentException("The name / description was not specified correctly!");
                            }
                        }

                        string name = null;
                        string desc = null;

                        var first2Chars = value.Substring(0, 2);
                        if (first2Chars.Equals("D:"))
                        {
                            name = null;
                            desc = value.Substring(2);
                        }
                        else if (first2Chars.Equals("N:"))
                        {
                            var loc = value.IndexOf("\n");
                            var modifier = 3;
                            if (loc == -1)
                            {
                                loc = value.IndexOf("\r\n");
                                modifier = 4;
                            }
                            if (loc == -1)
                            {
                                name = value.Substring(2);
                                desc = null;
                            }
                            else
                            {
                                name = value.Substring(2, loc);
                                desc = value.Substring(loc + modifier);
                            }
                        }
                        if (ObjectUtil.ValidString(name))
                        {
                            codeClone.AddName(locale, name);
                        }
                        else
                        {
                            codeClone.RemoveName(locale);
                        }
                        if (ObjectUtil.ValidString(desc))
                        {
                            codeClone.AddDescription(locale, desc);
                        }
                        else
                        {
                            codeClone.RemoveDescription(locale);
                        }
                    }
                }
            }

            if (ObjectUtil.ValidString(annotationMutableBean.Uri))
            {
                codeClone.ParentCode = annotationMutableBean.Uri.ToString();
            }
        }

        private static void SetValidityDates(IValidityPeriodMutableObject anItem, IAnnotationMutableObject anAnnotation)
        {
            var title = anAnnotation.Title;
            if (!ObjectUtil.ValidString(title))
            {
                throw new ArgumentException("Validity Period Annotation does not have a title. This is not permitted.");
            }
            if (!title.Contains('/'))
            {
                throw new ArgumentException("The specified Validity period is not of the correct format. The two dates should be in ISO-8601 format and separated by a Forward Slash.");
            }
            var titleSplit = title.Split('/');
            var startDate = titleSplit[0];
            var endDate = titleSplit.Length == 1 ? null : titleSplit[1];

            if (ObjectUtil.ValidString(startDate))
            {
                anItem.SetStartDate(DateUtil.FormatDate(startDate, true));
            }

            if (ObjectUtil.ValidString(endDate))
            {
                var isStartOfPeriod = false;
                if (endDate.Contains("T") && endDate[endDate.Length - 1] != 'T')
                {
                    isStartOfPeriod = true;
                }
                anItem.SetEndDate(DateUtil.FormatDate(endDate, isStartOfPeriod));
            }
        }
    }

}
