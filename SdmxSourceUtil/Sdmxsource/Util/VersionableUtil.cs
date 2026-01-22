// -----------------------------------------------------------------------
// <copyright file="VersionableUtil.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxSourceUtil.
//     SdmxSourceUtil is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxSourceUtil is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtil.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------


using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

namespace Org.Sdmxsource.Util
{
    /// <summary>
    ///     Utility class providing helper methods to determine if a String is a valid version1.
    /// </summary>
    public static class VersionableUtil
    {
        //semantic version taken from https://sdmx.org/wp-content/uploads/SDMX_3-0-0_SECTION_6_FINAL-1_0.pdf "ANNEX Semantic Versioning" section. Also is the same at https://semver.org/
        //note that json schema regex is different however https://github.com/sdmx-twg/sdmx-json/blob/master/structure-message/tools/schemas/2.0.0/sdmx-json-structure-schema.json#L1837
        //private static readonly Regex _semanticVersionRegex = new Regex("^(0|[1-9]\\d*)\\.(0|[1-9]\\d*)\\.(0|[1-9]\\d*)(?:-((?:0|[1-9]\\d*|\\d*[a-zA-Z-][0-9a-zA-Z-]*)(?:\\.(?:0|[1-9]\\d*|\\d*[a-zA-Z-][0-9a-zA-Z-]*))*))?(?:\\+([0-9a-zA-Z-]+(?:\\.[0-9a-zA-Z-]+)*))?$");
        // The following is semantic versioning with wildcards
        private static readonly Regex _semanticVersionRegex = new Regex(@"^(\+|~(\.0){0,2}|\*(\.0){0,2}|(0|[1-9]\d*)(\.(0|[1-9]\d*))?|(0|[1-9]\d*)(\.(0|[1-9]\d*)){2}(-(([A-Za-z-][A-Za-z0-9-]*)|([A-Za-z0-9-]+[A-Za-z-][A-Za-z0-9-]*)|(0|[1-9][0-9]*))(\.(([A-Za-z-][A-Za-z0-9-]*)|([A-Za-z0-9-]+[A-Za-z-][A-Za-z0-9-]*)|(0|[1-9][0-9]*)))*)?|\+\.0\.0|[1-9]\d*(\.\+\.0|\+(\.(0|[1-9]\d*)){2}|\.(0|[1-9]\d*)(\.\+|\+\.(0|[1-9]\d*)|\.(0|[1-9]\d*)\+))|(0|[1-9]\d*)((\*|~)(\.(0|[1-9]\d*)){1,2}|\.(\*|~)(\.0)?|\.(0|[1-9]\d*)((\*|~)(\.(0|[1-9]\d*))?|\.(0|[1-9]\d*)?(\*|~))))$");

        private static readonly Regex _unsupportedSyntax = new Regex(@"^(?:"
                                                                     // +.2(.3)  OR  ~.2(.3)  OR  *.2(.3)  -> must be .0/.0.0
                                                                     + @"[+~*]\.(?:[1-9]\d*)(?:\.(?:0|[1-9]\d*))?$"
                                                                     + @"|"
                                                                     // 1.+.3  OR  1.~.3  OR  1.*.3 -> patch must be 0
                                                                     + @"(?:0|[1-9]\d*)\.[+~*]\.(?:[1-9]\d*)$"
                                                                     + @"|"
                                                                     // 1.0~.3 -> equivalent to 1.~.3 -> patch must be 0
                                                                     + @"(?:0|[1-9]\d*)\.0~\.(?:[1-9]\d*)$"
                                                                     + @"|"
                                                                     // 2.0*.2 -> equivalent to 2.*.2 -> patch must be 0
                                                                     + @"(?:0|[1-9]\d*)\.0\*\.(?:[1-9]\d*)$"
                                                                     + @"|"
                                                                     // 0*.2.4 -> equivalent to *.2.4 -> positive after fully wildcarded major
                                                                     + @"0\*\.(?:[1-9]\d*)\.(?:0|[1-9]\d*)$"
                                                                     + @")$",
                                                                     RegexOptions.Compiled);



        /// <summary>
        /// The regex from SDMX-JSON for artefact semantic version only ( no wildcards). 
        /// </summary>
        private static readonly Regex _artefactSemanticVersion = new Regex("^(0|[1-9]\\d*)(\\.(0|[1-9]\\d*)){2}(-(([A-Za-z-]|([A-Za-z-][A-Za-z0-9-]+)|([A-Za-z0-9-]+[A-Za-z-][A-Za-z0-9-]*))|(0|[1-9][0-9]*))(\\.(([A-Za-z-]|([A-Za-z-][A-Za-z0-9-]+)|([A-Za-z0-9-]+[A-Za-z-][A-Za-z0-9-]*))|(0|[1-9][0-9]*)))*)?$");

        /// <summary>
        ///     The version regex matching.
        /// </summary>
        private static readonly Regex _versionRegex = new Regex("^([0-9])+(\\.([0-9])+)*$", RegexOptions.Compiled);

        /// <summary>
        ///     The regex matching for version valid only in 2.x schemas (THIS IS NOT CORRECT OR CHANGE NAME)
        /// 
        ///   X.Y is valid in 3.0.0
        ///   X.Y.Z is valid in 2.x
        ///  What is not valid in 2.1 is X.Y.Z-extension
        /// </summary>
        private static readonly Regex _valid2xOnly = new Regex("^[0-9]\\.[0-9]$", RegexOptions.Compiled);

        /// <summary>
        /// The version regex matching for wildcards.
        /// https://github.com/sdmx-twg/sdmx-rest/blob/master/doc/querying_versions.md
        /// "The following version query syntax cannot be correctly interpreted and is not supported.
        /// Using a positive number in version parts after a part that is fully wildcarded with +, ~or *:"
        /// </summary>
        private static readonly Regex _wildcardVersion = new Regex(
                                                                    // major wildcard: X[+~*].0.0
                                                                    @"^(0|[1-9]\d*)[+~*]\.0\.0$" +
                                                                    "|" +
                                                                    // minor wildcard: X.Y[+~*].0
                                                                    @"^(0|[1-9]\d*)\.(0|[1-9]\d*)[+~*]\.0$" +
                                                                    "|" +
                                                                    // patch wildcard: X.Y.Z[+~*]
                                                                    @"^(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)[+~*]$",
                                                                    RegexOptions.Compiled);


        private static readonly string _draftVersionFormat = "{0}-draft";

        /// <summary>
        ///     Formats the supplied version1 String.
        ///     TODO: Review whether this method is actually required any more.
        /// </summary>
        /// <param name="version">
        ///     The version1 string to format.
        /// </param>
        /// <returns>
        ///     The formatted version1 of the input.
        /// </returns>
        public static string FormatVersion(string version)
        {
            if (version == null)
            {
                return null;
            }

            VerifyVersion(version);
            return version;
        }

        /// <summary>
        ///   Removes any '+' characters from the given version string.
        ///   This is useful when dealing with version strings that contain wildcard characters
        ///   that need to be sanitized for certain operations or comparisons.
        /// </summary>
        /// <param name="version"></param>
        /// <returns></returns>
        public static string CleanVersion(string version)
        {
            if(version != null && version.Contains("+"))
            {
                return version.Replace("+", "");
            }

            return version;
        }

        /// <summary>
        /// Formats the supplied version string.
        /// </summary>
        /// <param name="version">The version string to format.</param>
        /// <returns>The formatted version of the input.</returns>
        public static string FormatWildcardVersion(string version)
        {
            if (version == null)
            {
                return null;
            }

            if (!VerifyWildcardVersion(version) || _unsupportedSyntax.IsMatch(version))
            {
                throw new SdmxSyntaxException("Invalid version string provided");
            }

            return version;
        }

        /// <summary>
        ///     The increment version1.
        /// </summary>
        /// <param name="version">
        ///     The version1 1.
        /// </param>
        /// <param name="majorIncrement">
        ///     The major increment.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="version"/> is <see langword="null" />.</exception>
        public static string IncrementVersion(string version, bool majorIncrement)
        {
            if (version == null)
            {
                throw new ArgumentNullException("version");
            }

            StringBuilder sb = new StringBuilder();

            string[] parts1 = version.Split(new[] { '-' }, StringSplitOptions.RemoveEmptyEntries);
            string[] itemsV1 = parts1[0].Split(new[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
            int majorVersion = int.Parse(itemsV1[0], CultureInfo.InvariantCulture);
            if (majorIncrement)
            {
                sb.Append(++majorVersion + ".0");
            }
            else
            {
                int minorVersion = 0;
                if (itemsV1.Length > 1)
                {
                    minorVersion = int.Parse(itemsV1[1], CultureInfo.InvariantCulture);
                }

                minorVersion = minorVersion + 1;
                sb.Append(majorVersion + "." + minorVersion);
            }

            // if has tag, add patch version and tag
            if (parts1.Length > 1)
            {
                sb.Append(".0");
                sb.Append("-" + parts1[1]);
            }

            return sb.ToString();
        }

        public static bool IsMatch(string firstVersion, string secondVersion)
        {
            if(_wildcardVersion.IsMatch(firstVersion))
            {
                return HandleWildcardVersion(firstVersion,secondVersion);
            }
            else if (_wildcardVersion.IsMatch(secondVersion))
            {
                return HandleWildcardVersion(secondVersion, firstVersion);
            }
            else
            {
                return VersionsEqual(firstVersion,secondVersion);
            }
        }

        public static bool VersionsEqual(string v1, string v2)
        {
            return BaseVersion(v1) == BaseVersion(v2);
        }

        private static string BaseVersion(string v)
        {
            int dash = v.IndexOf('-');
            return dash >= 0 ? v.Substring(0, dash) : v;
        }

        private static bool HandleWildcardVersion(string wildcardVersion, string versionToMatchString)
        {
            var lowerVersion = new Version(WildcardHelper.ReplaceWildcards(wildcardVersion));
            var upperVersion = new Version(9,9,9);
            var versionElements = wildcardVersion.Split('.');
            var majorVersion = versionElements[0];
            var minorVersion = versionElements[1];
            var patchVersion = string.Empty;
            if (versionElements.Length > 2)
            {
                patchVersion = versionElements[2];
            }
            if (WildcardHelper.ContainsWildcards(patchVersion))
            {
                patchVersion = "0";
                minorVersion = (int.Parse(minorVersion) + 1).ToString();
            }
            if (WildcardHelper.ContainsWildcards(minorVersion))
            {
                minorVersion = "0";
                majorVersion = (int.Parse(majorVersion) + 1).ToString();
            }
            if (!WildcardHelper.ContainsWildcards(majorVersion))
            {
                upperVersion = new Version(int.Parse(majorVersion), int.Parse(minorVersion), int.Parse(patchVersion));
            }
            else
            {
                upperVersion = new Version(9, 9, 9);
            }
            var versionToMatch = new Version(0, 0, 0);
            if (string.IsNullOrEmpty(versionToMatchString))
            {
                versionToMatch = new Version(0, 0, 0);
            }
            else if (_semanticVersionRegex.IsMatch(versionToMatchString))
            {
                var versionUnstableElements = versionToMatchString.Split('-');
                // + should remove unstable versions
                if (versionUnstableElements.Length > 1 && WildcardHelper.ContainsPlus(wildcardVersion))
                {
                    return false;
                }
                else
                {
                    var stableVersion = versionUnstableElements[0];
                    var matches = _semanticVersionRegex.Match(stableVersion);
                    versionToMatch = new Version(matches.Value);
                    //versionToMatch = new Version(int.Parse(matches.Groups[1].Value), int.Parse(matches.Groups[2].Value), int.Parse(matches.Groups[3].Value));
                }
            }
            else
            {
                versionToMatch = new Version(versionToMatchString);
            }
            
            return lowerVersion.CompareTo(versionToMatch) != 1 &&
                        versionToMatch.CompareTo(upperVersion) != 1;
        }

        /// <summary>
        ///     Returns true if <paramref name="version1" /> has a higher version than <paramref name="version2" />
        /// </summary>
        /// <param name="version1">a String representing a valid SDMX version 1</param>
        /// <param name="version2">a String representing a valid SDMX version 2</param>
        /// <returns>
        ///     true if <paramref name="version1" /> has a higher version then <paramref name="version2" />
        /// </returns>
        public static bool IsHigherVersion(string version1, string version2)
        {
            VerifyVersion(version1);
            VerifyVersion(version2);

            string[] parts1 = version1.Split(new[] { '-' }, StringSplitOptions.RemoveEmptyEntries);
            string[] parts2 = version2.Split(new[] { '-' }, StringSplitOptions.RemoveEmptyEntries);

            string[] itemsV1 = parts1[0].Split(new[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
            string[] itemsV2 = parts2[0].Split(new[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
            int limit = (itemsV1.Length > itemsV2.Length) ? itemsV2.Length : itemsV1.Length;

            for (int i = 0; i < limit; i++)
            {
                decimal value1 = decimal.Parse(itemsV1[i], CultureInfo.InvariantCulture);
                decimal value2 = decimal.Parse(itemsV2[i], CultureInfo.InvariantCulture);
                int compare = value1.CompareTo(value2);
                if (compare != 0)
                {
                    return compare > 0;
                }
            }
            
            if (itemsV1.Length == itemsV2.Length)
            {
                return parts1.Length < parts2.Length;
            }

            return itemsV1.Length > itemsV2.Length;
        }

        /// <summary>
        ///     Returns if a version1 String is a valid version1 number for the registry.
        /// </summary>
        /// <param name="version">
        ///     the String to check validity of
        /// </param>
        /// <returns>
        ///     true if the version1 is valid for the registry
        /// </returns>
        public static bool ValidVersion(string version)
        {
            if (version == null || version.Length == 0)
            {
                return false;
            }
            try
            {
                VerifyVersion(version);
            }
            catch (ArgumentException)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        ///     Verifies a version1 is in the correct format.
        ///     The accepted format is a positive integer followed by zero or more sub-values, where a sub-value is
        ///     a period (.) followed by a positive integer. There may only be 10 characters in total.
        ///     Examples of legal values: 1 , 1.1 , 1.2.3.4.5.6.7 . 12341.122423221 .
        ///     <p />
        ///     An ArgumentException is thrown if the String argument cannot be represented as a number.
        /// </summary>
        /// <param name="version">
        ///     The string representation of the version1
        /// </param>
        /// <exception cref="System.ArgumentException">
        ///     If an illegal value was supplied
        /// </exception>
        private static void VerifyVersion(string version)
        {
            if (version == null)
            {
                throw new ArgumentException("Null version1 supplied.");
            }

            if (version.Equals("*"))
            {
                return;
            }

            if (_versionRegex.IsMatch(version))
            {
                return;
            }

            if (_semanticVersionRegex.IsMatch(version))
            {
                return;
            }

            throw new ArgumentException("Illegal in version1 supplied '" + version + "'");
        }

        /// <summary>
        /// Verifies a <b>reference</b> version is in the correct format.
	    /// The accepted format is a positive integer followed by zero or more sub-values, where a sub-value is
	    /// a period (.) followed by a positive integer.
        /// Examples of legal values: 1, 1.1, 1.2.3.4.5, 123.1224., 1.3+.0, 2.4.0-draft
        /// </summary>
        /// <param name="version">The string representation of the version.</param>
        /// <returns>True if the version is a valid for reference.</returns>
        public static bool VerifyWildcardVersion(string version)
        {
            if (version == null)
            {
                return false;
            }

            if (version.Equals("*"))
            {
                return true;
            }

            
            if (_wildcardVersion.IsMatch(version))
            {
                return true;
            }


            if (_versionRegex.IsMatch(version))
            {
                return true;
            }

            if (_semanticVersionRegex.IsMatch(version))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Creates a valid format for a draft version.
        /// Is compatible to SDMX 3.0 schema
        /// </summary>
        /// <param name="version">The version to format.</param>
        /// <returns>The formated version.</returns>
        public static string FormatDraftVersion(string version)
        {
            var draftVersion = string.Format(_draftVersionFormat, version);
            //we need to check if draft version is valid because we can have version 1.1
            //and this method creates 1.1-draft which is not valid
            if (IsSdmxV30Valid(draftVersion))
            {
                return draftVersion;
            }
            return version;
        }

        /// <summary>
        /// Format version for 3.0 writing
        /// </summary>
        /// <param name="structureReference"></param>
        /// <returns></returns>
        public static string FormatFor30(IStructureReference structureReference)
        {
            return structureReference.IsFinal != null && structureReference.IsFinal.IsSet() && !structureReference.IsFinal.IsTrue ?
                            FormatDraftVersion(structureReference.Version) :
                            structureReference.Version;

        }

        /// <summary>
        /// Tests if the specified <paramref name="version"/> is a semantic version compliant to be used as artefact version.
        /// This means major.minor.patch[-extension]  (-extension ) is optional
        /// *NOTE* 
        /// SDMX 2.x support semantic without extension
        /// SDMX 3.x support semantic with an optional extension
        ///
        /// Valid versions
        /// 1.2.0
        /// 1.0.0
        /// 1.0.0-draft
        /// 30000.40004.202
        /// Non-semantic versions
        /// 1.202009
        /// 1.0
        /// 1.4-draft
        /// </summary>
        /// <param name="version">The version to check</param>
        /// <returns></returns>
        public static bool IsSemanticArtefactVersion(string version)
        {
            return _artefactSemanticVersion.IsMatch(version);
        }
        /// <summary>
        /// Tests is the given version is valid against semantic version
        /// If the version is X.Y it returns false ( NOTE THIS IS STILL A VALID SDMX 3.0.0 version otherwise)
        /// Else X.Y.Z, X.Y.Z-draft and with wildcards it returns true
        /// </summary>
        /// <param name="version">The version to validate.</param>
        /// <returns><c>true</c> if is semantic, <c>false</c> otherwise.</returns>
        public static bool IsSdmxV30Valid(string version)
        {
            return VerifyWildcardVersion(version) && !_valid2xOnly.IsMatch(version);
        }

        /// <summary>
        ///     Check if version valid only in 2.x 
        /// 
        ///   X.Y is valid in 3.0.0
        ///   X.Y.Z is valid in 2.x
        ///  What is not valid in 2.1 is X.Y.Z-extension
        /// </summary>
        public static bool IsValid2XOnly(string version)
        {
            return _valid2xOnly.IsMatch(version);
        }

        /// <summary>
        /// Tests if the given version is final according to sdmx 3.0 schema.
        /// </summary>
        /// <param name="version">The version to test.</param>
        /// <returns><c>true</c> if found final, <c>false</c> otherwise.</returns>
        public static bool IsFinal(string version)
        {
            //Final flag is replaced by the -SOMETHING extension in version. When it is present it means that artefact is not final. When it is not present it means that the artefact is final.
            //For consistency this applies also to legacy SDMX 2.1 versioning systems.
            return !version.Contains("-");
        }

        public static string FormatVersionForSdmx21(string version)
        {
            if (version == null)
            {
                return "1.0";
            }

            if (_versionRegex.IsMatch(version))
            {
                return version;
            }
            var extensionIndex = version.IndexOf('-');
            // we assume it is a valid version
            return CleanVersion(extensionIndex > 1 ? version.Remove(extensionIndex) : version);
        }
    }
}