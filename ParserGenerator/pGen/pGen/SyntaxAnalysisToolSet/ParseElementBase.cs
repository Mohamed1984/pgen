using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ParserGenerator.SyntaxAnalysisToolSet
{
    public abstract class ParseElementBase : IComparable<ParseElementBase>
    {
        public virtual ELEMENT_TYPE Type
        {
            get
            {
                return ELEMENT_TYPE.TERMINAL;

            }
        }

        public int CompareTo(ParseElementBase other)
        {
            if (Type != other.Type)
            {
                if (Type == ELEMENT_TYPE.NONTERMINAL)
                    return -1;
                else return 1;
            }
            else
            {
                if (Type == ELEMENT_TYPE.TERMINAL)
                {
                    TerminalElement t = (TerminalElement)this;
                    return t.CompareTo((TerminalElement)other);
                }
                else
                {
                    NonTerminalElement nt = (NonTerminalElement)this;
                    return nt.CompareTo((NonTerminalElement)other);
                }
            }
        }
        public string Name { set; get; }

    }



    public enum ELEMENT_TYPE
    {
        TERMINAL, NONTERMINAL
    }

    public enum ASSOCIATIVITY
    {
        LEFT = 1, RIGHT = 2, NONE = 0
    }

    public class ErrorException : Exception
    {
        public ErrorException(ErrorCause c)
        {
            Cause = c;
        }

        internal ErrorCause Cause;
    }



    public enum ErrorCause
    {
        AttributeWithSameNameButDifferentTypeExists,
        InheritedAttributeIsUsedAsSynthesizedAttribute,
        SynthesizedAttributeIsUsedAsInheritedAttribute,
        AttributeShouldHaveTypeSpecified,
        AttributeAlreadyhadItsDependeciesSpecified,
        AttributeNotDefinedForThatNonTerminal,
        NonTerminalIndexInAttributeDependcySpecificationExceedsNumberOfOccurencesForThatNonTerminal,
        RegExpsNotAllowed,
        NTNotDefInProd,
        NoDefNTsInErrorProds,
        NonTerminalHasntThisProduction,
        ParseTableFormationFailed,
        NonTerminalsAttributesNotConsistent,
        GrammarAttributesIsNotStrongACyclic,
        GrammarAttributesIsCyclic,
        GrammarFileSyntaxIncorrect,
        GrammarIsCyclic
    }


}