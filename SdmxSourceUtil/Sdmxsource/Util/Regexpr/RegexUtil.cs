using System.Text.RegularExpressions;

namespace Org.Sdmxsource.Util.Regexpr
{
    public class RegexUtil
    {
        private static readonly Regex captureGroupPtn = new Regex("\\\\[1-9][0-9]*"); 

        /// <summary></summary>
        /// <returns>
        ///  true if the input string contains a capture group 
        /// </returns> 
        public static bool HasCaptureGroup(string str)
        {
            if (!ObjectUtil.ValidString(str))
            {
                return false;
            }
            return captureGroupPtn.Match(str).Success;
        }


        /// <summary>
        ///  Converts a string with wildcards into a regex pattern
        /// </summary>
        /// <param name=" str"> the string to convert </param>
        /// <param name=" wildcard"> the wildcard in the string to convert to a regex wildcard </param>
        /// <returns>
        /// </returns> 
        public static Regex WildcardToRegEx(string str, string wildcard)
        {           
            if (!wildcard.Equals("."))
            {
                str = Regex.Replace(str, @"\.", "[.]");
            }
            if (!wildcard.Equals("*"))
            {
                str = Regex.Replace(str, @"\*", "[*]");
            }
            str = Regex.Replace(str, Regex.Escape(wildcard), ".*");
            return new Regex(str); 
        }

        /// <summary> 
        ///  Returns a IList of groups from the supplied regex
        /// </summary>
        /// <param name=" str"></param>     
        //public static IList<string> ObtainGroups(string str)
        //{
        //    IList<string> groupList = new List<string>();
        //    // Create an EXP object where blocks are based around bracktes
        //    Exp exp = Exp[).SupportLevels = false).blockCopy(Chars.OpenParenthesis.Char, Chars.CloseParenthesis.Char].parse(str;
        //    for (int j = 0; j < exp.Count; j++)
        //    {
        //        if (exp.GetLevel(j) == 0)
        //        {
        //            // Level 0 is a block so add to the group list
        //            string currentGroup = exp.GetBlock(j);
        //            groupList.Add(currentGroup);
        //        }
        //    }
        //    return groupList;
        //}

        /// <summary>   /// Replaces the captureGroups in the specified regEx with the values supplied   /// </summary>
        /// <param name=" str">   /// </param>
        /// <param name=" captureGroup">   /// </param>
        /// <returns>
        ///   /// </returns> 
        public static string ReplaceCaptureGroups(string str, params string[] captureGroup)
        {
            if (captureGroup != null && str != null)
            {
                for (int grpIdx = captureGroup.Length - 1; grpIdx >= 0; grpIdx--)
                {
                    string groupToReplace = "\\\\" + (grpIdx + 1);
                    str = str.Replace(groupToReplace, captureGroup[grpIdx]);
                }
            }
            return str;
        }
    }

}