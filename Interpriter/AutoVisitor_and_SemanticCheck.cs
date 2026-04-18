using System;
using System.Collections.Generic;
using System.Text;

namespace InterpreterVisitor
{
    public class AutoVisitor : IVisitorP
    {
        public virtual void VisitNode(Node n) { }
        public virtual void VisitExprNode(ExprNode n) { }
        public virtual void VisitStatementNode(StatementNode n) { }
        public virtual void VisitInt(IntNode n) { }
        public virtual void VisitUInt(UIntNode n) { }
        public virtual void VisitBigInt(BigIntNode n) { }
        public virtual void VisitDouble(DoubleNode n) { }
        public virtual void VisitId(IdNode n) { }

        public virtual void VisitBinOp(BinOpNode bin)
        {
            bin.Left.VisitP(this);
            bin.Right.VisitP(this);
        }
        public virtual void VisitStatementList(StatementListNode stl)
        {
            foreach (var x in stl.Lst) x.VisitP(this);
        }
        public virtual void VisitExprList(ExprListNode exlist)
        {
            foreach (var x in exlist.Lst) x.VisitP(this);
        }
        public virtual void VisitAssign(AssignNode ass)
        {
            ass.Ident.VisitP(this);
            ass.Expr.VisitP(this);
        }
        public virtual void VisitAssignPlus(AssignPlusNode ass)
        {
            ass.Ident.VisitP(this);
            ass.Expr.VisitP(this);
        }
        public virtual void VisitIf(IfNode ifn)
        {
            ifn.Condition.VisitP(this);
            ifn.ThenStat.VisitP(this);
            if (ifn.ElseStat != null) ifn.ElseStat.VisitP(this);
        }
        public virtual void VisitWhile(WhileNode whn)
        {
            whn.Condition.VisitP(this);
            whn.Stat.VisitP(this);
        }
        public virtual void VisitProcCall(ProcCallNode p)
        {
            p.Pars.VisitP(this);
        }
        public virtual void VisitFuncCall(FuncCallNode f)
        {
            f.Pars.VisitP(this);
        }
        public virtual void VisitArrayAccess(ArrayAccessNode n)
        {
            n.Ident.VisitP(this);
            n.Index.VisitP(this);
        }
        public virtual void VisitArrayAssign(ArrayAssignNode n)
        {
            n.Ident.VisitP(this);
            n.Index.VisitP(this);
            n.Expr.VisitP(this);
        }
        public virtual void VisitArrayDecl(ArrayDeclNode n)
        {
            n.Ident.VisitP(this);
            n.Size.VisitP(this);
        }
    }

    public class SemanticCheckVisitor : AutoVisitor
    {
        private bool CheckExpressionType(ExprNode ex, SemanticType expectedType)
        {
            var actualType = GetExpressionType(ex);
            var result = CalcTypesHelper.AssignComparable(expectedType, actualType);
            if (!result)
                throw new SemanticException($"Expected type {expectedType}, but got {actualType}", ex.Pos);
            return result;
        }

        private SemanticType GetExpressionType(ExprNode ex)
        {
            switch (ex)
            {
                case BinOpNode bin: return CalcTypesHelper.CalcTypeHelper(bin);
                case IdNode id: return SymbolTable.Table[id.Name].Typ;
                case IntNode _: return SemanticType.IntType;
                case UIntNode _: return SemanticType.UIntType;
                case BigIntNode _: return SemanticType.BigIntType;
                case DoubleNode _: return SemanticType.DoubleType;
                case FuncCallNode f: return SymbolTable.Table[f.Name.Name].Typ;
                case ArrayAccessNode acc:
                    var arrayType = SymbolTable.Table[acc.Ident.Name].Typ;
                    return GetElementType(arrayType);
                default: return SemanticType.BadType;
            }
        }

        private SemanticType GetArrayType(SemanticType elementType)
        {
            if (elementType == SemanticType.IntType) return SemanticType.IntArrayType;
            if (elementType == SemanticType.DoubleType) return SemanticType.DoubleArrayType;
            if (elementType == SemanticType.BigIntType) return SemanticType.BigIntArrayType;
            if (elementType == SemanticType.BoolType) return SemanticType.BoolArrayType;
            return SemanticType.BadType;
        }

        private SemanticType GetElementType(SemanticType arrayType)
        {
            if (arrayType == SemanticType.IntArrayType) return SemanticType.IntType;
            if (arrayType == SemanticType.DoubleArrayType) return SemanticType.DoubleType;
            if (arrayType == SemanticType.BigIntArrayType) return SemanticType.BigIntType;
            if (arrayType == SemanticType.BoolArrayType) return SemanticType.BoolType;
            return SemanticType.BadType;
        }

        public override void VisitAssign(AssignNode ass)
        {
            ass.Expr.VisitP(this);
            if (!SymbolTable.Table.ContainsKey(ass.Ident.Name))
            {
                var typ = GetExpressionType(ass.Expr);
                SymbolTable.Table[ass.Ident.Name] = new SymbolInfo(ass.Ident.Name, KindType.VarName, typ);
            }
            else
            {
                if (SymbolTable.Table[ass.Ident.Name].Kind != KindType.VarName)
                    throw new SemanticException($"{ass.Ident.Name} is not a variable name", ass.Ident.Pos);
                CheckExpressionType(ass.Expr, SymbolTable.Table[ass.Ident.Name].Typ);
            }
        }

        public override void VisitBinOp(BinOpNode bin)
        {
            bin.Left.VisitP(this);
            bin.Right.VisitP(this);

            var leftType = GetExpressionType(bin.Left);
            var rightType = GetExpressionType(bin.Right);

            if (!CalcTypesHelper.AreTypesCompatibleForOp(bin.Op, leftType, rightType))
                throw new SemanticException($"Operation {OpTypeHelper.OpToStr[bin.Op]} not defined for types {leftType} and {rightType}", bin.Pos);
        }

        public override void VisitId(IdNode id)
        {
            if (!SymbolTable.Table.ContainsKey(id.Name))
                throw new SemanticException($"Identifier {id.Name} is not defined", id.Pos);
            else if (SymbolTable.Table[id.Name].Kind != KindType.VarName)
                throw new SemanticException($"{id.Name} is not a variable", id.Pos);
        }

        public override void VisitAssignPlus(AssignPlusNode ass)
        {
            ass.Expr.VisitP(this);
            if (!SymbolTable.Table.ContainsKey(ass.Ident.Name))
                throw new SemanticException($"Variable {ass.Ident.Name} is not defined", ass.Ident.Pos);
            else
            {
                if (SymbolTable.Table[ass.Ident.Name].Kind != KindType.VarName)
                    throw new SemanticException($"{ass.Ident.Name} is not a variable name", ass.Ident.Pos);

                var idtyp = SymbolTable.Table[ass.Ident.Name].Typ;
                if (!SymbolTable.NumTypes.Contains(idtyp))
                    throw new SemanticException($"Operation += is not defined for type {idtyp}", ass.Ident.Pos);

                CheckExpressionType(ass.Expr, idtyp);
            }
        }

        public override void VisitIf(IfNode ifn)
        {
            ifn.Condition.VisitP(this);
            if (!CheckExpressionType(ifn.Condition, SemanticType.BoolType))
                throw new SemanticException("Expected boolean expression", ifn.Condition.Pos);

            ifn.ThenStat.VisitP(this);
            if (ifn.ElseStat != null)
                ifn.ElseStat.VisitP(this);
        }

        public override void VisitWhile(WhileNode whn)
        {
            whn.Condition.VisitP(this);
            if (!CheckExpressionType(whn.Condition, SemanticType.BoolType))
                throw new SemanticException("Expected boolean expression", whn.Condition.Pos);
            whn.Stat.VisitP(this);
        }

        public override void VisitProcCall(ProcCallNode f)
        {
            foreach (var arg in f.Pars.Lst)
                arg.VisitP(this);

            if (!SymbolTable.Table.ContainsKey(f.Name.Name))
                throw new SemanticException($"Function with name {f.Name.Name} is not defined", f.Name.Pos);

            var sym = SymbolTable.Table[f.Name.Name];
            if (sym.Kind != KindType.FuncName)
                throw new SemanticException($"Name {f.Name.Name} is not a function name", f.Name.Pos);
            if (sym.Params.Count != f.Pars.Lst.Count)
                throw new SemanticException($"Parameter count mismatch in call to {f.Name.Name}", f.Name.Pos);
            if (sym.Typ != SemanticType.NoType)
                throw new SemanticException($"Attempt to call function {f.Name.Name} as procedure", f.Name.Pos);

            for (int i = 0; i < sym.Params.Count; i++)
            {
                var expectedType = sym.Params[i];
                var actualType = GetExpressionType(f.Pars.Lst[i]);

                if (!CalcTypesHelper.AssignComparable(expectedType, actualType))
                    throw new SemanticException($"Argument type {actualType} does not match formal parameter type {expectedType}", f.Pars.Lst[i].Pos);
            }
        }

        public override void VisitFuncCall(FuncCallNode f)
        {
            foreach (var arg in f.Pars.Lst)
                arg.VisitP(this);

            if (!SymbolTable.Table.ContainsKey(f.Name.Name))
                throw new SemanticException($"Function with name {f.Name.Name} is not defined", f.Name.Pos);

            var sym = SymbolTable.Table[f.Name.Name];
            if (sym.Kind != KindType.FuncName)
                throw new SemanticException($"Name {f.Name.Name} is not a function name", f.Name.Pos);
            if (sym.Params.Count != f.Pars.Lst.Count)
                throw new SemanticException($"Parameter count mismatch in call to {f.Name.Name}", f.Name.Pos);
            if (sym.Typ == SemanticType.NoType)
                throw new SemanticException($"Attempt to call procedure {f.Name.Name} as function", f.Name.Pos);

            for (int i = 0; i < sym.Params.Count; i++)
            {
                var expectedType = sym.Params[i];
                var actualType = GetExpressionType(f.Pars.Lst[i]);

                if (!CalcTypesHelper.AssignComparable(expectedType, actualType))
                    throw new SemanticException($"Argument type {actualType} does not match formal parameter type {expectedType}", f.Pars.Lst[i].Pos);
            }
        }

        public override void VisitArrayAccess(ArrayAccessNode n)
        {
            n.Ident.VisitP(this);
            n.Index.VisitP(this);
            CheckExpressionType(n.Index, SemanticType.IntType);
        }

        public override void VisitArrayAssign(ArrayAssignNode n)
        {
            n.Ident.VisitP(this);
            n.Index.VisitP(this);
            n.Expr.VisitP(this);
            CheckExpressionType(n.Index, SemanticType.IntType);

            if (!SymbolTable.Table.ContainsKey(n.Ident.Name))
                throw new SemanticException($"Array {n.Ident.Name} is not defined", n.Ident.Pos);
            
            var arrayType = SymbolTable.Table[n.Ident.Name].Typ;
            var elementType = GetElementType(arrayType);
            if (elementType == SemanticType.BadType)
                throw new SemanticException($"{n.Ident.Name} is not an array", n.Ident.Pos);

            CheckExpressionType(n.Expr, elementType);
        }

        public override void VisitArrayDecl(ArrayDeclNode decl)
        {
            decl.Size.VisitP(this);
            CheckExpressionType(decl.Size, SemanticType.IntType);
            if (!(decl.Size is IntNode sizeNode) || sizeNode.Value <= 0)
                throw new SemanticException($"Array size must be a positive constant integer", decl.Size.Pos);

            if (SymbolTable.Table.ContainsKey(decl.Ident.Name))
                throw new SemanticException($"Variable {decl.Ident.Name} is already defined", decl.Ident.Pos);
            
            var typ = GetArrayType(decl.ElementType);
            var info = new SymbolInfo(decl.Ident.Name, KindType.VarName, typ);
            info.ArraySize = sizeNode.Value;
            SymbolTable.Table[decl.Ident.Name] = info;
        }
    }
}
