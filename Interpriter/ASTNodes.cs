using System;
using System.Collections.Generic;
using System.Text;
using System.Numerics;

namespace InterpreterVisitor
{
    public enum OpType
    {
        opPlus, opMinus, opMultiply, opDivide,
        opEqual, opLess, opLessEqual, opGreater, opGreaterEqual, opNotEqual,
        opAnd, opOr, opNot, opBad
    }

    public static class OpTypeHelper
    {
        public static Dictionary<OpType, string> OpToStr = new Dictionary<OpType, string>
        {
            { OpType.opPlus, "+" }, { OpType.opMinus, "-" }, { OpType.opMultiply, "*" }, { OpType.opDivide, "/" },
            { OpType.opEqual, "==" }, { OpType.opLess, "<" }, { OpType.opLessEqual, "<=" },
            { OpType.opGreater, ">" }, { OpType.opGreaterEqual, ">=" }, { OpType.opNotEqual, "!=" },
            { OpType.opAnd, "&&" }, { OpType.opOr, "||" }, { OpType.opNot, "!" }
        };
    }

    public interface IVisitor<T>
    {
        T VisitNode(Node n);
        T VisitExprNode(ExprNode n);
        T VisitStatementNode(StatementNode n);
        T VisitBinOp(BinOpNode n);
        T VisitStatementList(StatementListNode n);
        T VisitExprList(ExprListNode n);
        T VisitInt(IntNode n);
        T VisitUInt(UIntNode n);
        T VisitBigInt(BigIntNode n);
        T VisitDouble(DoubleNode n);
        T VisitId(IdNode n);
        T VisitAssign(AssignNode n);
        T VisitAssignPlus(AssignPlusNode n);
        T VisitIf(IfNode n);
        T VisitWhile(WhileNode n);
        T VisitProcCall(ProcCallNode n);
        T VisitFuncCall(FuncCallNode n);
        T VisitArrayAccess(ArrayAccessNode n);
        T VisitArrayAssign(ArrayAssignNode n);
        T VisitArrayDecl(ArrayDeclNode n);
    }

    public interface IVisitorP
    {
        void VisitNode(Node n);
        void VisitExprNode(ExprNode n);
        void VisitStatementNode(StatementNode n);
        void VisitBinOp(BinOpNode n);
        void VisitStatementList(StatementListNode n);
        void VisitExprList(ExprListNode n);
        void VisitInt(IntNode n);
        void VisitUInt(UIntNode n);
        void VisitBigInt(BigIntNode n);
        void VisitDouble(DoubleNode n);
        void VisitId(IdNode n);
        void VisitAssign(AssignNode n);
        void VisitAssignPlus(AssignPlusNode n);
        void VisitIf(IfNode n);
        void VisitWhile(WhileNode n);
        void VisitProcCall(ProcCallNode n);
        void VisitFuncCall(FuncCallNode n);
        void VisitArrayAccess(ArrayAccessNode n);
        void VisitArrayAssign(ArrayAssignNode n);
        void VisitArrayDecl(ArrayDeclNode n);
    }

    public abstract class Node
    {
        public Position Pos { get; set; }
        public virtual T Visit<T>(IVisitor<T> v) => v.VisitNode(this);
        public virtual void VisitP(IVisitorP v) => v.VisitNode(this);
    }

    public abstract class ExprNode : Node
    {
        public override T Visit<T>(IVisitor<T> v) => v.VisitExprNode(this);
        public override void VisitP(IVisitorP v) => v.VisitExprNode(this);
    }

    public abstract class StatementNode : Node
    {
        public override T Visit<T>(IVisitor<T> v) => v.VisitStatementNode(this);
        public override void VisitP(IVisitorP v) => v.VisitStatementNode(this);
    }

    public class BinOpNode : ExprNode
    {
        public ExprNode Left { get; }
        public ExprNode Right { get; }
        public OpType Op { get; }

        public BinOpNode(ExprNode left, ExprNode right, OpType op, Position pos)
        {
            Left = left; Right = right; Op = op; Pos = pos;
        }
        public override T Visit<T>(IVisitor<T> v) => v.VisitBinOp(this);
        public override void VisitP(IVisitorP v) => v.VisitBinOp(this);
    }

    public class StatementListNode : StatementNode
    {
        public List<StatementNode> Lst { get; } = new List<StatementNode>();
        public void Add(StatementNode st) => Lst.Add(st);
        public override T Visit<T>(IVisitor<T> v) => v.VisitStatementList(this);
        public override void VisitP(IVisitorP v) => v.VisitStatementList(this);
    }

    public class ExprListNode : Node
    {
        public List<ExprNode> Lst { get; } = new List<ExprNode>();
        public void Add(ExprNode ex) => Lst.Add(ex);
        public override T Visit<T>(IVisitor<T> v) => v.VisitExprList(this);
        public override void VisitP(IVisitorP v) => v.VisitExprList(this);
    }

    public class IntNode : ExprNode
    {
        public int Value { get; }
        public IntNode(int value, Position pos) { Value = value; Pos = pos; }
        public override T Visit<T>(IVisitor<T> v) => v.VisitInt(this);
        public override void VisitP(IVisitorP v) => v.VisitInt(this);
    }

    public class UIntNode : ExprNode
    {
        public uint Value { get; }
        public UIntNode(uint value, Position pos) { Value = value; Pos = pos; }
        public override T Visit<T>(IVisitor<T> v) => v.VisitUInt(this);
        public override void VisitP(IVisitorP v) => v.VisitUInt(this);
    }

    public class BigIntNode : ExprNode
    {
        public BigInteger Value { get; }
        public BigIntNode(BigInteger value, Position pos) { Value = value; Pos = pos; }
        public override T Visit<T>(IVisitor<T> v) => v.VisitBigInt(this);
        public override void VisitP(IVisitorP v) => v.VisitBigInt(this);
    }

    public class DoubleNode : ExprNode
    {
        public double Value { get; }
        public DoubleNode(double value, Position pos) { Value = value; Pos = pos; }
        public override T Visit<T>(IVisitor<T> v) => v.VisitDouble(this);
        public override void VisitP(IVisitorP v) => v.VisitDouble(this);
    }

    public class IdNode : ExprNode
    {
        public string Name { get; }
        public IdNode(string name, Position pos) { Name = name; Pos = pos; }
        public override T Visit<T>(IVisitor<T> v) => v.VisitId(this);
        public override void VisitP(IVisitorP v) => v.VisitId(this);
    }

    public class AssignNode : StatementNode
    {
        public IdNode Ident { get; }
        public ExprNode Expr { get; }
        public AssignNode(IdNode ident, ExprNode expr, Position pos) { Ident = ident; Expr = expr; Pos = pos; }
        public override T Visit<T>(IVisitor<T> v) => v.VisitAssign(this);
        public override void VisitP(IVisitorP v) => v.VisitAssign(this);
    }

    public class AssignPlusNode : StatementNode
    {
        public IdNode Ident { get; }
        public ExprNode Expr { get; }
        public AssignPlusNode(IdNode ident, ExprNode expr, Position pos) { Ident = ident; Expr = expr; Pos = pos; }
        public override T Visit<T>(IVisitor<T> v) => v.VisitAssignPlus(this);
        public override void VisitP(IVisitorP v) => v.VisitAssignPlus(this);
    }

    public class IfNode : StatementNode
    {
        public ExprNode Condition { get; }
        public StatementNode ThenStat { get; }
        public StatementNode ElseStat { get; }
        public IfNode(ExprNode condition, StatementNode thenStat, StatementNode elseStat, Position pos)
        {
            Condition = condition; ThenStat = thenStat; ElseStat = elseStat; Pos = pos;
        }
        public override T Visit<T>(IVisitor<T> v) => v.VisitIf(this);
        public override void VisitP(IVisitorP v) => v.VisitIf(this);
    }

    public class WhileNode : StatementNode
    {
        public ExprNode Condition { get; }
        public StatementNode Stat { get; }
        public WhileNode(ExprNode condition, StatementNode stat, Position pos)
        {
            Condition = condition; Stat = stat; Pos = pos;
        }
        public override T Visit<T>(IVisitor<T> v) => v.VisitWhile(this);
        public override void VisitP(IVisitorP v) => v.VisitWhile(this);
    }

    public class ProcCallNode : StatementNode
    {
        public IdNode Name { get; }
        public ExprListNode Pars { get; }
        public ProcCallNode(IdNode name, ExprListNode pars, Position pos) { Name = name; Pars = pars; Pos = pos; }
        public override T Visit<T>(IVisitor<T> v) => v.VisitProcCall(this);
        public override void VisitP(IVisitorP v) => v.VisitProcCall(this);
    }

    public class FuncCallNode : ExprNode
    {
        public IdNode Name { get; }
        public ExprListNode Pars { get; }
        public FuncCallNode(IdNode name, ExprListNode pars, Position pos) { Name = name; Pars = pars; Pos = pos; }
        public override T Visit<T>(IVisitor<T> v) => v.VisitFuncCall(this);
        public override void VisitP(IVisitorP v) => v.VisitFuncCall(this);
    }

    public class ArrayAccessNode : ExprNode
    {
        public IdNode Ident { get; }
        public ExprNode Index { get; }
        public ArrayAccessNode(IdNode ident, ExprNode index, Position pos) { Ident = ident; Index = index; Pos = pos; }
        public override T Visit<T>(IVisitor<T> v) => v.VisitArrayAccess(this);
        public override void VisitP(IVisitorP v) => v.VisitArrayAccess(this);
    }

    public class ArrayAssignNode : StatementNode
    {
        public IdNode Ident { get; }
        public ExprNode Index { get; }
        public ExprNode Expr { get; }
        public ArrayAssignNode(IdNode ident, ExprNode index, ExprNode expr, Position pos) { Ident = ident; Index = index; Expr = expr; Pos = pos; }
        public override T Visit<T>(IVisitor<T> v) => v.VisitArrayAssign(this);
        public override void VisitP(IVisitorP v) => v.VisitArrayAssign(this);
    }

    public class ArrayDeclNode : StatementNode
    {
        public SemanticType ElementType { get; }
        public IdNode Ident { get; }
        public ExprNode Size { get; }
        public ArrayDeclNode(SemanticType elementType, IdNode ident, ExprNode size, Position pos)
        {
            ElementType = elementType; Ident = ident; Size = size; Pos = pos;
        }
        public override T Visit<T>(IVisitor<T> v) => v.VisitArrayDecl(this);
        public override void VisitP(IVisitorP v) => v.VisitArrayDecl(this);
    }
}
