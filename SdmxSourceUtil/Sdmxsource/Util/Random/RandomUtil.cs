// -----------------------------------------------------------------------
// <copyright file="RandomUtil.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Util.Random
{
    using System;
    using System.Text;
    using System.Threading;

    /// <summary>
    ///     The random util.
    /// </summary>
    public class RandomUtil
    {
        /// <summary>
        ///     The password set.
        /// </summary>
        private const string PasswordSet = "1234567890qwertyuiopasdfghjklzxcvbnmQWERTYUIOPASDFGHJKLZXCVBNM";

        /// <summary>
        ///     The <see cref="RandomGenerator" />, one object per thread.
        /// </summary>
        [ThreadStatic]
        private static Random _random;

        /// <summary>
        ///     Seed counter
        /// </summary>
        private static int _seedCounter = new Random().Next();

        /// <summary>
        ///     Gets the <see cref="RandomGenerator" />, one object per thread.
        /// </summary>
        private static Random RandomGenerator
        {
            get
            {
                if (_random == null)
                {
                    int seed = Interlocked.Increment(ref _seedCounter);
                    _random = new Random(seed);
                }

                return _random;
            }
        }

        /// <summary>
        ///     The generate random password.
        /// </summary>
        /// <param name="length">
        ///     The length.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string GenerateRandomPassword(int length)
        {
            var b = new StringBuilder();
            for (int i = 0; i < length; i++)
            {
                b.Append(PasswordSet[RandomGenerator.Next(PasswordSet.Length)]);
            }

            return b.ToString();
        }

        /// <summary>
        ///     The generate random string.
        /// </summary>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string GenerateRandomString()
        {
            int r1 = RandomGenerator.Next();
            int r2 = RandomGenerator.Next();
            string hash1 = string.Format("{0:x}", r1);
            string hash2 = string.Format("{0:x}", r2);
            return hash1 + hash2;
        }
    }
}