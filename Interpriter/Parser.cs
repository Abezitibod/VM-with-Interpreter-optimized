using System;
using System.Collections.Generic;
using System.Text;
using System.Numerics;

namespace InterpreterVisitor
{
    public class Parser : ParserBase<TokenType>
    {
        public Parser(ILexer<TokenType> lex) : base(lex) { }

        public StatementNode MainProgram()
        {
            current = 0;
            var result = StatementList();
            Requires(TokenType.Eof);
            return result;
        }

        public StatementNode StatementList()
        {
            var stl = new StatementListNode();
            stl.Add(Statement());
            while (IsMatch(TokenType.Semicolon))
                if(!At(TokenType.RBrace) && !At(TokenType.Eof))
                    stl.Add(Statement());
            return stl;
        }

        public StatementNode Statement()
        {
            var pos = CurrentToken.Pos;
            if (At(TokenType.tkIf)) return IfStatement();
            else if (At(TokenType.tkWhile)) return WhileStatement();
            else if (At(TokenType.LBrace)) return BlockStatement();
            else if (At(TokenType.tkInt, TokenType.tkDouble, TokenType.tkBigInt, TokenType.tkBool))
            {
                var typeLexem = NextLexem();
                SemanticType elType;
                if (typeLexem.Typ == TokenType.tkInt) elType = SemanticType.IntType;
                else if (typeLexem.Typ == TokenType.tkDouble) elType = SemanticType.DoubleType;
                else if (typeLexem.Typ == TokenType.tkBigInt) elType = SemanticType.BigIntType;
                else elType = SemanticType.BoolType;

                Requires(TokenType.LBracket);
                var sizeExpr = Expr();
                Requires(TokenType.RBracket);
                var id = Ident();
                return new ArrayDeclNode(elType, id, sizeExpr, pos);
            }
            else if (At(TokenType.Id))
            {
                var id = Ident();
                // Lookahead to depth 2 (already handled by At check after consuming ID)
                if (At(TokenType.LBracket))
                {
                    Requires(TokenType.LBracket);
                    var index = Expr();
                    Requires(TokenType.RBracket);
                    Requires(TokenType.Assign);
                    var expr = Expr();
                    return new ArrayAssignNode(id, index, expr, pos);
                }
                else if (At(TokenType.Assign, TokenType.AssignPlus)) return ParseAssignment(id, pos);
                else if (At(TokenType.LPar)) return ParseProcedureCall(id, pos);
                else throw ExpectedError(TokenType.Assign, TokenType.LPar, TokenType.LBracket);
            }
            else
            {
                throw ExpectedError(TokenType.Id, TokenType.tkIf, TokenType.tkWhile, TokenType.LBrace);
            }
        }

        public StatementNode IfStatement()
        {
            var pos = CurrentToken.Pos;
            Requires(TokenType.tkIf);
            var cond = Expr();
            Requires(TokenType.tkThen);
            var thenstat = Statement();
            StatementNode elsestat = IsMatch(TokenType.tkElse) ? Statement() : null;
            return new IfNode(cond, thenstat, elsestat, pos);
        }

        public StatementNode WhileStatement()
        {
            var pos = CurrentToken.Pos;
            Requires(TokenType.tkWhile);
            var cond = Expr();
            Requires(TokenType.tkDo);
            var stat = Statement();
            return new WhileNode(cond, stat, pos);
        }

        public StatementNode BlockStatement()
        {
            var pos = CurrentToken.Pos;
            Requires(TokenType.LBrace);
            var stl = StatementList();
            Requires(TokenType.RBrace);
            stl.Pos = pos;
            return stl;
        }

        public ExprListNode ExprList()
        {
            var lst = new ExprListNode();
            lst.Add(Expr());
            while (IsMatch(TokenType.Comma))
                lst.Add(Expr());
            return lst;
        }

        public IdNode Ident()
        {
            var id = Requires(TokenType.Id);
            return new IdNode(id.Value as string, id.Pos);
        }

        public ExprNode Expr()
        {
            var ex = Comp();
            while (At(TokenType.Greater, TokenType.GreaterEqual, TokenType.Less, TokenType.LessEqual, TokenType.Equal, TokenType.NotEqual))
            {
                var op = NextLexem();
                var right = Comp();
                ex = CreateBinaryOperation(ex, right, op);
            }
            return ex;
        }

        public ExprNode Comp()
        {
            var ex = Term();
            while (At(TokenType.Plus, TokenType.Minus, TokenType.tkOr))
            {
                var op = NextLexem();
                var right = Term();
                ex = CreateBinaryOperation(ex, right, op);
            }
            return ex;
        }

        public ExprNode Term()
        {
            var ex = Factor();
            while (At(TokenType.Multiply, TokenType.Divide, TokenType.tkAnd))
            {
                var op = NextLexem();
                var right = Factor();
                ex = CreateBinaryOperation(ex, right, op);
            }
            return ex;
        }

        public ExprNode Factor()
        {
            var pos = CurrentToken.Pos;
            if (At(TokenType.Int))
                return new IntNode((int)NextLexem().Value, pos);
            else if (At(TokenType.UInt))
                return new UIntNode((uint)NextLexem().Value, pos);
            else if (At(TokenType.BigInt))
                return new BigIntNode((BigInteger)NextLexem().Value, pos);
            else if (At(TokenType.DoubleLiteral))
                return new DoubleNode((double)NextLexem().Value, pos);
            else if (IsMatch(TokenType.LPar))
            {
                var res = Expr();
                Requires(TokenType.RPar);
                return res;
            }
            else if (At(TokenType.Id))
            {
                var id = Ident();
                if (IsMatch(TokenType.LPar))
                {
                    var exlst = ExprList();
                    Requires(TokenType.RPar);
                    return new FuncCallNode(id, exlst, id.Pos);
                }
                else if (IsMatch(TokenType.LBracket))
                {
                    var index = Expr();
                    Requires(TokenType.RBracket);
                    return new ArrayAccessNode(id, index, id.Pos);
                }
                else return id;
            }
            else
            {
                throw new SyntaxException($"Expected number or ( or id but {PeekToken.Typ} found", PeekToken.Pos);
            }
        }

        private StatementNode ParseAssignment(IdNode id, Position pos)
        {
            if (IsMatch(TokenType.Assign))
            {
                var ex = Expr();
                return new AssignNode(id, ex, pos);
            }
            else if (IsMatch(TokenType.AssignPlus))
            {
                var ex = Expr();
                return new AssignPlusNode(id, ex, pos);
            }
            else
            {
                throw ExpectedError(TokenType.Assign, TokenType.AssignPlus);
            }
        }

        private StatementNode ParseProcedureCall(IdNode id, Position pos)
        {
            Requires(TokenType.LPar);
            var exlst = ExprList();
            Requires(TokenType.RPar);
            return new ProcCallNode(id, exlst, pos);
        }

        private OpType TokenToOp(TokenType t)
        {
            switch (t)
            {
                case TokenType.Plus: return OpType.opPlus;
                case TokenType.Minus: return OpType.opMinus;
                case TokenType.Multiply: return OpType.opMultiply;
                case TokenType.Divide: return OpType.opDivide;
                case TokenType.Equal: return OpType.opEqual;
                case TokenType.Less: return OpType.opLess;
                case TokenType.LessEqual: return OpType.opLessEqual;
                case TokenType.Greater: return OpType.opGreater;
                case TokenType.GreaterEqual: return OpType.opGreaterEqual;
                case TokenType.NotEqual: return OpType.opNotEqual;
                case TokenType.tkAnd: return OpType.opAnd;
                case TokenType.tkOr: return OpType.opOr;
                case TokenType.tkNot: return OpType.opNot;
                default: return OpType.opBad;
            }
        }

        private BinOpNode CreateBinaryOperation(ExprNode left, ExprNode right, TokenT<TokenType> op)
        {
            return new BinOpNode(left, right, TokenToOp(op.Typ), left.Pos);
        }
    }
}
