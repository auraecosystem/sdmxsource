// -----------------------------------------------------------------------
// <copyright file="FSMGenerator.cs" company="EUROSTAT">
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
namespace Xml.Schema.Linq.CodeGen
{
    using System;
    using System.CodeDom;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Xml.Linq;
    using System.Xml.Schema;

    internal abstract partial class ContentInfo
    {
        internal FSM ImplementFSMCardinality(FSM origFsm, StateNameSource stateNames)
        {
            // Based on the occurence, add *,+, or ? semantics
            Debug.Assert(origFsm != null);
            FSM fsm = null;
            switch (this.OccursInSchema)
            {
                case Occurs.OneOrMore:
                    fsm = MakePlusFSM(origFsm, stateNames);
                    break;
                case Occurs.ZeroOrMore:
                    fsm = MakeStarFSM(origFsm, stateNames);
                    break;
                case Occurs.ZeroOrOne:
                    fsm = MakeQMarkFSM(origFsm, stateNames);
                    break;
                default:
                    fsm = origFsm;
                    break;
            }

            return fsm;
        }
 // Code for generating FSM

        internal virtual FSM MakeFSM(StateNameSource stateNames)
        {
            throw new InvalidOperationException();
        }

        private bool HasNextStates(int state, FSM fsm)
        {
            Transitions currTrans = null;
            fsm.Trans.TryGetValue(state, out currTrans);
            if (currTrans == null || currTrans.Count == 0)
            {
                return false;
            }

            return true;
        }

        private FSM MakePlusFSM(FSM origFsm, StateNameSource stateNames)
        {
            // Clone transitions in the initial state into each final state
            int origStart = origFsm.Start;
            foreach (int s in origFsm.Accept)
            {
                if (s != origStart)
                {
                    FSM.CloneTransitions(origFsm, origStart, origFsm, s);
                }
            }

            return origFsm;
        }

        private FSM MakeQMarkFSM(FSM origFsm, StateNameSource stateNames)
        {
            // Change the start state to the final states
            origFsm.Accept.Add(origFsm.Start);
            return origFsm;
        }

        private FSM MakeStarFSM(FSM origFsm, StateNameSource stateNames)
        {
            int start = origFsm.Start;
            Set<int> visited = new Set<int>();
            TransformToStar(start, start, origFsm, visited);
            origFsm.Accept.Add(start);

            return origFsm;
        }

        private void SimulatePlusQMark(FSM fsm, int start, int currState)
        {
            // Simulate * using Plus and QMark
            if (currState != start)
            {
                FSM.CloneTransitions(fsm, start, fsm, currState);
            }
        }

        private void TransformToStar<T>(
            Dictionary<T, int> transitions, 
            int startState, 
            int currentState, 
            FSM fsm, 
            Set<int> visited)
        {
            if (transitions != null)
            {
                var toReroute = new List<T>();
                foreach (var transition in transitions)
                {
                    int nextState = transition.Value;
                    bool hasNextStates = currentState != nextState && this.HasNextStates(nextState, fsm);
                    if (fsm.isAccept(nextState))
                    {
                        if (hasNextStates)
                        {
                            // see http://linqtoxsd.codeplex.com/WorkItem/View.aspx?WorkItemId=4083
                            if (!visited.Contains(nextState))
                            {
                                this.SimulatePlusQMark(fsm, startState, nextState);
                            }
                        }
                        else
                        {
                            toReroute.Add(transition.Key);
                        }
                    }

                    if (hasNextStates)
                    {
                        this.TransformToStar(startState, nextState, fsm, visited);
                    }
                }

                foreach (var id in toReroute)
                {
                    transitions[id] = startState;
                }
            }
        }

        private void TransformToStar(int start, int currState, FSM fsm, Set<int> visited)
        {
            if (visited.Contains(currState))
            {
                return;
            }

            visited.Add(currState);

            Transitions currTrans = null;
            fsm.Trans.TryGetValue(currState, out currTrans);
            if (currTrans == null || currTrans.Count == 0)
            {
                return;
            }

            this.TransformToStar(currTrans.nameTransitions, start, currState, fsm, visited);
            this.TransformToStar(currTrans.wildCardTransitions, start, currState, fsm, visited);
        }
    }

    internal partial class GroupingInfo
    {
        internal override FSM MakeFSM(StateNameSource stateNames)
        {
            FSM fsm = null;
            switch (this.contentModelType)
            {
                case ContentModelType.Sequence:
                    fsm = MakeSequenceFSM(stateNames);
                    break;
                case ContentModelType.Choice:
                    fsm = MakeChoiceFSM(stateNames);
                    break;
                default:
                    throw new InvalidOperationException();
            }

            return ImplementFSMCardinality(fsm, stateNames);
        }

        private FSM MakeChoiceFSM(StateNameSource stateNames)
        {
            FSM fsm = null;
            int fsmStart = FSM.InvalidState;
            Set<int> fsmAccept = null;

            foreach (ContentInfo child in Children)
            {
                FSM currFsm = child.MakeFSM(stateNames);

                if (fsm == null)
                {
                    // first node
                    fsm = currFsm;
                    fsmStart = currFsm.Start;
                    fsmAccept = currFsm.Accept;
                }
                else
                {
                    // Merge the start states
                    FSM.CloneTransitions(currFsm, currFsm.Start, fsm, fsmStart);

                    // Copy other transitions
                    fsm.AddTransitions(currFsm);

                    // update final states
                    if (currFsm.isAccept(currFsm.Start))
                    {
                        fsmAccept.Add(fsmStart);
                    }

                    foreach (int state in currFsm.Accept)
                    {
                        fsmAccept.Add(state);
                    }
                }
            }

            return fsm;
        }

        private FSM MakeSequenceFSM(StateNameSource stateNames)
        {
            FSM fsm = null;
            Set<int> fsmAccept = null;

            foreach (ContentInfo child in Children)
            {
                FSM currFsm = child.MakeFSM(stateNames);

                if (fsm == null)
                {
                    fsm = currFsm;
                    fsmAccept = currFsm.Accept;
                }
                else
                {
                    int currStart = currFsm.Start;
                    foreach (int oldFinalState in fsmAccept)
                    {
                        FSM.CloneTransitions(currFsm, currStart, fsm, oldFinalState);
                    }

                    fsm.AddTransitions(currFsm);

                    // clear old final states only if the initial state of currFsm is not a final state in currFsm
                    if (!currFsm.Accept.Contains(currStart))
                    {
                        fsmAccept.Clear();
                    }

                    Set<int> currAccept = currFsm.Accept;
                    foreach (int state in currAccept)
                    {
                        fsmAccept.Add(state);
                    }
                }
            }

            return fsm;
        }
    }

    internal partial class ClrPropertyInfo : ClrBasePropertyInfo
    {
        internal override FSM MakeFSM(StateNameSource stateNames)
        {
            // Create a simple fsm with (0,(schemaName,1),{1})
            Dictionary<int, Transitions> transitions = new Dictionary<int, Transitions>();
            int start = stateNames.Next();
            int end = stateNames.Next();
            Transitions trans = new Transitions();

            if (this.IsSubstitutionHead)
            {
                foreach (XmlSchemaElement element in SubstitutionMembers)
                {
                    trans.Add(XName.Get(element.QualifiedName.Name, element.QualifiedName.Namespace), end);
                }
            }
            else
            {
                trans.Add(XName.Get(schemaName, PropertyNs), end);
            }

            transitions.Add(start, trans);
            return ImplementFSMCardinality(new FSM(start, new Set<int>(end), transitions), stateNames);
        }
    }

    internal partial class ClrWildCardPropertyInfo : ClrBasePropertyInfo
    {
        internal override FSM MakeFSM(StateNameSource stateNames)
        {
            Dictionary<int, Transitions> transitions = new Dictionary<int, Transitions>();
            int start = stateNames.Next();
            int end = stateNames.Next();
            transitions.Add(
                start, 
                new Transitions(new SingleTransition(new WildCard(this.Namespaces, this.TargetNamespace), end)));
            FSM fsm = new FSM(start, new Set<int>(end), transitions);

            return ImplementFSMCardinality(fsm, stateNames);
        }
    }

    internal class StateNameSource
    {
        private int nextName = 1;

        internal int Next()
        {
            return nextName++;
        }

        internal void Reset()
        {
            nextName = 1;
        }
    }

    internal class FSMCodeDomHelper
    {
        internal static void AddTransitions(FSM fsm, int state, CodeStatementCollection stmts, Set<int> visited)
        {
            if (visited.Contains(state))
            {
                return;
            }

            visited.Add(state);

            Transitions currTrans = null;
            fsm.Trans.TryGetValue(state, out currTrans);
            if (currTrans == null || currTrans.Count == 0)
            {
                return;
            }

            CreateAddTransitionStmts(fsm, stmts, state, currTrans, visited);
        }

        internal static void CreateAddTransitionStmts(
            FSM fsm, 
            CodeStatementCollection stmts, 
            int state, 
            Transitions currTrans, 
            Set<int> visited)
        {
            Set<int> subStates = new Set<int>();
            CodeExpression[] initializers = new CodeExpression[currTrans.Count];

            int index = 0;
            if (currTrans.nameTransitions != null)
            {
                foreach (KeyValuePair<XName, int> s1Trans in currTrans.nameTransitions)
                {
                    initializers[index++] = CreateSingleTransitionExpr(CreateXNameExpr(s1Trans.Key), s1Trans.Value);
                    subStates.Add(s1Trans.Value);
                }
            }

            if (currTrans.wildCardTransitions != null)
            {
                foreach (KeyValuePair<WildCard, int> s1Trans in currTrans.wildCardTransitions)
                {
                    initializers[index++] = CreateSingleTransitionExpr(CreateWildCardExpr(s1Trans.Key), s1Trans.Value);
                    subStates.Add(s1Trans.Value);
                }
            }

            stmts.Add(
                CodeDomHelper.CreateMethodCall(
                    new CodeVariableReferenceExpression(Constants.TransitionsVar), 
                    "Add", 
                    new CodePrimitiveExpression(state), 
                    new CodeObjectCreateExpression("Transitions", initializers)));

            // Recursively call AddTransitions on subsequent states
            foreach (int s in subStates)
            {
                AddTransitions(fsm, s, stmts, visited);
            }
        }

        internal static void CreateFSMStmt(FSM fsm, CodeStatementCollection stmts)
        {
            // First create: Dictionary<int, Transitions> transitions = new Dictionary<int,Transitions>();
            // Then create: transitions.Add(0, new Transitions(...));
            // Last: fsm = new DFA(start, new Set<int>(end), transitions);
            CodeTypeReference typeRef = CodeDomHelper.CreateGenericTypeReference(
                "Dictionary", 
                new[] { Constants.Int, "Transitions" });
            stmts.Add(
                new CodeVariableDeclarationStatement(
                    typeRef, 
                    Constants.TransitionsVar, 
                    new CodeObjectCreateExpression(typeRef)));

            // Then add all transitions
            Set<int> visited = new Set<int>();
            AddTransitions(fsm, fsm.Start, stmts, visited);

            // Clean up accept states
            Set<int> reachableAccept = new Set<int>();
            foreach (int state in fsm.Accept)
            {
                if (visited.Contains(state))
                {
                    reachableAccept.Add(state);
                }
            }

            stmts.Add(
                new CodeAssignStatement(
                    new CodeVariableReferenceExpression(Constants.FSMMember), 
                    new CodeObjectCreateExpression(
                        new CodeTypeReference(Constants.FSMClass), 
                        new CodePrimitiveExpression(fsm.Start), 
                        CreateSetCreateExpression(reachableAccept), 
                        new CodeVariableReferenceExpression(Constants.TransitionsVar))));
        }

        internal static CodeObjectCreateExpression CreateSetCreateExpression(Set<int> set)
        {
            CodeObjectCreateExpression createSet =
                new CodeObjectCreateExpression(CodeDomHelper.CreateGenericTypeReference("Set", new[] { Constants.Int }));

            CodeExpressionCollection parameters = createSet.Parameters;
            if (set.Count == 1)
            {
                foreach (int i in set)
                {
                    parameters.Add(new CodePrimitiveExpression(i));
                }
            }
            else if (set.Count > 1)
            {
                CodeArrayCreateExpression array = new CodeArrayCreateExpression();
                array.CreateType = CodeDomHelper.CreateTypeReference(Constants.Int);

                CodeExpressionCollection initializers = array.Initializers;
                foreach (int i in set)
                {
                    initializers.Add(new CodePrimitiveExpression(i));
                }

                parameters.Add(array);
            }

            return createSet;
        }

        internal static CodeExpression CreateSingleTransitionExpr(CodeExpression labelExpr, int nextState)
        {
            return new CodeObjectCreateExpression(
                Constants.SingleTrans, 
                labelExpr, 
                new CodePrimitiveExpression(nextState));
        }

        internal static CodeExpression CreateWildCardExpr(WildCard any)
        {
            return new CodeObjectCreateExpression(
                Constants.WildCard, 
                new CodePrimitiveExpression(any.NsList.Namespaces), 
                new CodePrimitiveExpression(any.NsList.TargetNamespace));
        }

        internal static CodeExpression CreateXNameExpr(XName name)
        {
            return CodeDomHelper.CreateMethodCall(
                new CodeTypeReferenceExpression("XName"), 
                "Get", 
                new CodePrimitiveExpression(name.LocalName), 
                new CodePrimitiveExpression(name.Namespace.NamespaceName));
        }
    }
}