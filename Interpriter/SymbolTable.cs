using System;
using System.Collections.Generic;
using System.Text;

namespace InterpreterVisitor
{
    public enum SemanticType { IntType, UIntType, BigIntType, DoubleType, BoolType, StringType, ObjectType, BadType, NoType, IntArrayType, DoubleArrayType, BigIntArrayType, BoolArrayType }
    public enum KindType { VarName, FuncName }

    public class SymbolInfo
    {
        public string Name { get; set; }
        public KindType Kind { get; set; }
        public SemanticType Typ { get; set; } // For functions: return type
        public List<SemanticType> Params { get; set; } // For functions: parameter types
        public int ArraySize { get; set; } // For arrays: size in elements

        public SymbolInfo(string name, KindType kind, SemanticType typ)
        {
            Name = name; Kind = kind; Typ = typ;
            Params = new List<SemanticType>();
        }

        public SymbolInfo(string name, KindType kind, List<SemanticType> pars, SemanticType typ)
        {
            Name = name; Kind = kind; Params = pars; Typ = typ;
        }
    }

    public static class SymbolTable
    {
        public static Dictionary<string, SymbolInfo> Table = new Dictionary<string, SymbolInfo>();
        public static readonly SemanticType[] NumTypes = { SemanticType.IntType, SemanticType.UIntType, SemanticType.BigIntType, SemanticType.DoubleType };

        static SymbolTable()
        {
            InitStandardFunctionsTable();
        }

        public static void InitStandardFunctionsTable()
        {
            Table["sqrt"] = new SymbolInfo("sqrt", KindType.FuncName, new List<SemanticType> { SemanticType.DoubleType }, SemanticType.DoubleType);
            Table["print"] = new SymbolInfo("print", KindType.FuncName, new List<SemanticType> { SemanticType.DoubleType }, SemanticType.NoType);
        }
    }
}