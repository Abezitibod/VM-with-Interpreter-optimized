using System;
using System.Collections.Generic;
using System.Text;

namespace InterpreterVisitor
{
    public static class CalcTypesHelper
    {
        private static readonly OpType[] ArithmeticOperations = { OpType.opPlus, OpType.opMinus, OpType.opMultiply, OpType.opDivide };
        private static readonly OpType[] CompareOperations = { OpType.opEqual, OpType.opLess, OpType.opLessEqual, OpType.opGreater, OpType.opGreaterEqual, OpType.opNotEqual };
        private static readonly OpType[] LogicalOperations = { OpType.opAnd, OpType.opOr, OpType.opNot };

        public static SemanticType GetPureType(ExprNode ex)
        {
            switch (ex)
            {
                case BinOpNode bin:
                    return CalcTypeHelper(bin);
                case IdNode id:
                    if (SymbolTable.Table.ContainsKey(id.Name))
                        return SymbolTable.Table[id.Name].Typ;
                    return SemanticType.BadType;
                case IntNode _:
                    return SemanticType.IntType;
                case UIntNode _:
                    return SemanticType.UIntType;
                case BigIntNode _:
                    return SemanticType.BigIntType;
                case DoubleNode _:
                    return SemanticType.DoubleType;
                case FuncCallNode f:
                    if (SymbolTable.Table.ContainsKey(f.Name.Name))
                        return SymbolTable.Table[f.Name.Name].Typ;
                    return SemanticType.BadType;
                default:
                    return SemanticType.BadType;
            }
        }

        public static SemanticType CalcTypeHelper(BinOpNode bin)
        {
            var leftType = GetPureType(bin.Left);
            var rightType = GetPureType(bin.Right);

            if (ArithmeticOperations.Contains(bin.Op))
            {
                if (bin.Op == OpType.opDivide) return SemanticType.DoubleType;
                else if (leftType == SemanticType.DoubleType || rightType == SemanticType.DoubleType) return SemanticType.DoubleType;
                else if (leftType == SemanticType.BigIntType || rightType == SemanticType.BigIntType) return SemanticType.BigIntType;
                else if (leftType == SemanticType.UIntType || rightType == SemanticType.UIntType) return SemanticType.UIntType;
                else return SemanticType.IntType;
            }
            else if (LogicalOperations.Contains(bin.Op)) return SemanticType.BoolType;
            else if (CompareOperations.Contains(bin.Op)) return SemanticType.BoolType;
            else return SemanticType.BadType;
        }

        public static bool AreTypesCompatibleForOp(OpType op, SemanticType leftType, SemanticType rightType)
        {
            if (ArithmeticOperations.Contains(op))
                return SymbolTable.NumTypes.Contains(leftType) && SymbolTable.NumTypes.Contains(rightType);
            else if (LogicalOperations.Contains(op))
                return leftType == SemanticType.BoolType && rightType == SemanticType.BoolType;
            else if (CompareOperations.Contains(op))
                return SymbolTable.NumTypes.Contains(leftType) && SymbolTable.NumTypes.Contains(rightType);
            else return false;
        }

        public static bool AssignComparable(SemanticType leftVar, SemanticType rightExpr)
        {
            if (leftVar == rightExpr) return true;
            else if (leftVar == SemanticType.DoubleType && SymbolTable.NumTypes.Contains(rightExpr)) return true;
            else if (leftVar == SemanticType.BigIntType && (rightExpr == SemanticType.IntType || rightExpr == SemanticType.UIntType)) return true;
            else if (leftVar == SemanticType.UIntType && rightExpr == SemanticType.IntType) return true;
            else if (leftVar == SemanticType.ObjectType && rightExpr != SemanticType.NoType && rightExpr != SemanticType.BadType) return true;
            else return false;
        }
    }
}
