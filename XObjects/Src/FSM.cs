// -----------------------------------------------------------------------
// <copyright file="FSM.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of XObjects.
//     XObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     XObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with XObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Xml.Schema.Linq
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml.Linq;

    public class FSM
    {
        internal static int InvalidState = default(int);

        private readonly Set<int> acceptStates;

        private readonly int startState;

        private readonly IDictionary<int, Transitions> trans;

        public FSM(int startState, Set<int> acceptStates, IDictionary<int, Transitions> trans)
        {
            this.startState = startState;
            this.acceptStates = acceptStates;
            this.trans = trans;
        }

        public Set<int> Accept
        {
            get
            {
                return acceptStates;
            }
        }

        public int Start
        {
            get
            {
                return startState;
            }
        }

        public IDictionary<int, Transitions> Trans
        {
            get
            {
                return trans;
            }
        }

        public bool isAccept(int state)
        {
            return this.acceptStates.Contains(state);
        }

        public override string ToString()
        {
            return "DFA start=" + startState + "\naccept=" + acceptStates;
        }

        internal static void CloneTransitions(FSM srcFsm, int srcState, FSM destFsm, int destState)
        {
            // Clone the transitions from srcState to destState
            Transitions srcTrans = null;
            srcFsm.Trans.TryGetValue(srcState, out srcTrans);
            if (srcTrans == null)
            {
                return;
            }

            Transitions destTrans = null;
            destFsm.Trans.TryGetValue(destState, out destTrans);

            if (destTrans == null)
            {
                destTrans = new Transitions();
                destFsm.Trans.Add(destState, destTrans);
            }

            destTrans.CloneTransitions(srcTrans, srcState, destState);
        }

        internal void AddTransitions(FSM otherFSM)
        {
            foreach (KeyValuePair<int, Transitions> pair in otherFSM.Trans)
            {
                this.trans.Add(pair);
            }
        }
    }

    public class SingleTransition
    {
        internal XName nameLabel;

        internal int nextState;

        internal WildCard wcLabel;

        public SingleTransition(XName name, int newState)
        {
            nameLabel = name;
            wcLabel = null;
            nextState = newState;
        }

        public SingleTransition(WildCard wildCard, int newState)
        {
            wcLabel = wildCard;
            nameLabel = null;
            nextState = newState;
        }
    }

    public class Transitions
    {
        internal Dictionary<XName, int> nameTransitions;

        internal Dictionary<WildCard, int> wildCardTransitions;

        public Transitions()
        {
        }

        public Transitions(params SingleTransition[] transitions)
        {
            if (transitions != null)
            {
                foreach (SingleTransition st in transitions)
                {
                    if (st.nameLabel != null)
                    {
                        if (nameTransitions == null)
                        {
                            nameTransitions = new Dictionary<XName, int>();
                        }

                        nameTransitions.Add(st.nameLabel, st.nextState);
                    }
                    else
                    {
                        if (wildCardTransitions == null)
                        {
                            wildCardTransitions = new Dictionary<WildCard, int>();
                        }

                        wildCardTransitions.Add(st.wcLabel, st.nextState);
                    }
                }
            }
        }

        public Transitions(Dictionary<XName, int> nameTrans, Dictionary<WildCard, int> wildCardTrans)
        {
            this.nameTransitions = nameTrans;
            this.wildCardTransitions = wildCardTrans;
        }

        internal int Count
        {
            get
            {
                int count = 0;
                if (nameTransitions != null)
                {
                    count += nameTransitions.Count;
                }

                if (wildCardTransitions != null)
                {
                    count += wildCardTransitions.Count;
                }

                return count;
            }
        }

        internal bool IsEmpty
        {
            get
            {
                return Count == 0;
            }
        }

        internal static void Add<T>(ref Dictionary<T, int> d, T id, int nextState)
        {
            if (d == null)
            {
                d = new Dictionary<T, int>();
            }

            d[id] = nextState;
        }

        internal void Add(XName name, int nextState)
        {
            Add(ref this.nameTransitions, name, nextState);
        }

        internal void Add(WildCard wildCard, int nextState)
        {
            Add(ref this.wildCardTransitions, wildCard, nextState);
        }

        internal void Clear()
        {
            if (nameTransitions != null)
            {
                nameTransitions.Clear();
            }

            if (wildCardTransitions != null)
            {
                wildCardTransitions.Clear();
            }
        }

        internal void CloneTransitions(Transitions otherTransitions, int srcState, int destState)
        {
            bool isEmpty = IsEmpty;
            if (otherTransitions.nameTransitions != null)
            {
                if (nameTransitions == null)
                {
                    nameTransitions = new Dictionary<XName, int>();
                }

                foreach (KeyValuePair<XName, int> pair in otherTransitions.nameTransitions)
                {
                    int nextState = pair.Value;

                    // An optimization: if my transition is empty, even copy self-loop
                    if (isEmpty && (nextState == srcState))
                    {
                        nextState = destState;
                    }

                    // This would silently overwrite the value for an existing key
                    // The assumption is due to UPA, if there are two same transitions
                    // they should lead to the same state
                    nameTransitions[pair.Key] = nextState;
                }
            }

            if (otherTransitions.wildCardTransitions != null)
            {
                if (wildCardTransitions == null)
                {
                    wildCardTransitions = new Dictionary<WildCard, int>();
                }

                foreach (KeyValuePair<WildCard, int> pair in 
                    otherTransitions.wildCardTransitions)
                {
                    int nextState = pair.Value;

                    // An optimization: if my transition is empty, even copy self-loop
                    if (isEmpty && (nextState == srcState))
                    {
                        nextState = destState;
                    }

                    wildCardTransitions[pair.Key] = nextState;
                }
            }
        }

        internal int GetNextState(XName inputSymbol, out XName matchingName, out WildCard matchingWildCard)
        {
            matchingWildCard = null;
            matchingName = null;

            // first try name table, then match any
            int state = FSM.InvalidState;
            if (nameTransitions != null && nameTransitions.TryGetValue(inputSymbol, out state))
            {
                matchingName = inputSymbol;
            }
            else if (wildCardTransitions != null)
            {
                // We need to scan the wildcard dictionary because this is not 
                // "equality" based checking
                foreach (KeyValuePair<WildCard, int> pair in wildCardTransitions)
                {
                    if (pair.Key.Allows(inputSymbol))
                    {
                        matchingWildCard = pair.Key;
                        state = pair.Value;
                    }
                }
            }

            return state;
        }
    }

    public class WildCard
    {
        public static readonly WildCard DefaultWildCard = new WildCard("##any", string.Empty);

        private readonly XObjectsNamespaceList nsList;

        public WildCard(string namespaces, string targetNamespace)
        {
            if (targetNamespace == null)
            {
                targetNamespace = string.Empty;
            }

            if (namespaces == null)
            {
                namespaces = "##any";
            }

            this.nsList = new XObjectsNamespaceList(namespaces, targetNamespace);
        }

        internal XObjectsNamespaceList NsList
        {
            get
            {
                return nsList;
            }
        }

        public override bool Equals(object obj)
        {
            WildCard symbol = obj as WildCard;

            if (symbol != null)
            {
                return symbol.NsList.Equals(this.NsList);
            }

            return false;
        }

        public override int GetHashCode()
        {
            return NsList.GetHashCode();
        }

        public override string ToString()
        {
            return "<ANY> : " + this.NsList;
        }

        internal bool Allows(XName symbol)
        {
            return this.NsList.Allows(symbol.Namespace.ToString());
        }
    }

    public class Set<T> : ICollection<T>
    {
        // Only the keys matter; the type bool used for the value is arbitrary
        private readonly Dictionary<T, bool> dictionary;

        public Set()
        {
            dictionary = new Dictionary<T, bool>();
        }

        public Set(T x)
            : this()
        {
            Add(x);
        }

        public Set(IEnumerable<T> collection)
            : this()
        {
            foreach (T x in collection)
            {
                Add(x);
            }
        }

        public Set(T[] array)
            : this()
        {
            foreach (T x in array)
            {
                Add(x);
            }
        }

        public int Count
        {
            get
            {
                return dictionary.Count;
            }
        }

        public bool IsReadOnly
        {
            get
            {
                return false;
            }
        }

        public void Add(T x)
        {
            if (!Contains(x))
            {
                dictionary.Add(x, false);
            }
        }

        public void Clear()
        {
            dictionary.Clear();
        }

        public bool Contains(T x)
        {
            return dictionary.ContainsKey(x);
        }

        public void CopyTo(T[] arr, int i)
        {
            dictionary.Keys.CopyTo(arr, i);
        }

        public IEnumerator<T> GetEnumerator()
        {
            return dictionary.Keys.GetEnumerator();
        }

        public bool Remove(T x)
        {
            return dictionary.Remove(x);
        }

        public override string ToString()
        {
            StringBuilder str = new StringBuilder();
            str.Append("{ ");
            bool first = true;
            foreach (T x in this)
            {
                if (!first)
                {
                    str.Append(", ");
                }

                str.Append(x);
                first = false;
            }

            str.Append(" }");
            return str.ToString();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}