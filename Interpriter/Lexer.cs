using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Numerics;

namespace InterpreterVisitor
{
    public enum TokenType
    {
        Int, UInt, BigInt, DoubleLiteral, StringLiteral,
        Id,
        Plus, Minus, Multiply, Divide, Dot,
        Semicolon, LPar, RPar, LBrace, RBrace, Comma, Colon,
        LBracket, RBracket, // <--- Add brackets
        Assign, AssignPlus, AssignMinus, AssignMult, AssignDiv,
        Equal, Less, LessEqual, Greater, GreaterEqual, NotEqual,
        tkAnd, tkOr, tkNot,
        Eof,
        tkTrue, tkFalse, tkIf, tkThen, tkElse, tkWhile, tkDo,
        tkNew, tkInt, tkDouble, tkBigInt, tkBool // <--- Add keywords for arrays
    }

    public class Lexer : LexerBase, ILexer<TokenType>
    {
        private static readonly Dictionary<string, TokenType> Keywords = new Dictionary<string, TokenType>
        {
            { "True", TokenType.tkTrue }, { "False", TokenType.tkFalse },
            { "if", TokenType.tkIf }, { "then", TokenType.tkThen }, { "else", TokenType.tkElse },
            { "while", TokenType.tkWhile }, { "do", TokenType.tkDo },
            { "new", TokenType.tkNew }, { "int", TokenType.tkInt }, { "double", TokenType.tkDouble },
            { "bigint", TokenType.tkBigInt }, { "bool", TokenType.tkBool }
        };

        public Lexer(string code) : base(code) { }

        public bool TokenTypeIsEof(TokenType tt) => tt == TokenType.Eof;

        private TokenT<TokenType> ScanIdentifier(Position startPos)
        {
            var identifier = ReadIdentifier();
            var tokenType = Keywords.ContainsKey(identifier) ? Keywords[identifier] : TokenType.Id;
            return new TokenT<TokenType>(tokenType, startPos, identifier);
        }

        private TokenT<TokenType> ScanString(Position startPos)
        {
            var strWithQuotes = ReadString('"');
            var strValue = strWithQuotes.Substring(1, strWithQuotes.Length - 2);
            return new TokenT<TokenType>(TokenType.StringLiteral, startPos, strValue);
        }

        private TokenT<TokenType> ScanNumber(Position startPos)
        {
            var numberStr = ReadNumber();
            if (numberStr.Contains('.'))
                return new TokenT<TokenType>(TokenType.DoubleLiteral, startPos, double.Parse(numberStr, CultureInfo.InvariantCulture));
            
            // Читаем суффиксы
            string suffix = "";
            while (!IsAtEnd && char.IsLetter(PeekChar()))
            {
                suffix += NextChar();
            }
            suffix = suffix.ToUpper();

            if (suffix == "BI")
                return new TokenT<TokenType>(TokenType.BigInt, startPos, BigInteger.Parse(numberStr));
            else if (suffix == "U")
                return new TokenT<TokenType>(TokenType.UInt, startPos, uint.Parse(numberStr));
            else
                return new TokenT<TokenType>(TokenType.Int, startPos, int.Parse(numberStr));
        }

        private TokenT<TokenType> ScanSymbol(Position startPos)
        {
            StartToken();
            var c = NextChar();

            switch (c)
            {
                case ',': return new TokenT<TokenType>(TokenType.Comma, startPos, ",");
                case ')': return new TokenT<TokenType>(TokenType.RPar, startPos, ")");
                case '(': return new TokenT<TokenType>(TokenType.LPar, startPos, "(");
                case ']': return new TokenT<TokenType>(TokenType.RBracket, startPos, "]");
                case '[': return new TokenT<TokenType>(TokenType.LBracket, startPos, "[");
                case '}': return new TokenT<TokenType>(TokenType.RBrace, startPos, "}");
                case '{': return new TokenT<TokenType>(TokenType.LBrace, startPos, "{");
                case ';': return new TokenT<TokenType>(TokenType.Semicolon, startPos, ";");
                case '.': return new TokenT<TokenType>(TokenType.Dot, startPos, ".");

                case '+': return new TokenT<TokenType>(IsMatch('=') ? TokenType.AssignPlus : TokenType.Plus, startPos, GetTokenText);
                case '-': return new TokenT<TokenType>(IsMatch('=') ? TokenType.AssignMinus : TokenType.Minus, startPos, GetTokenText);
                case '*': return new TokenT<TokenType>(IsMatch('=') ? TokenType.AssignMult : TokenType.Multiply, startPos, GetTokenText);
                case '/':
                    if (IsMatch('/'))
                    {
                        while (PeekChar() != '\n' && !IsAtEnd) NextChar();
                        return NextToken();
                    }
                    else
                        return new TokenT<TokenType>(IsMatch('=') ? TokenType.AssignDiv : TokenType.Divide, startPos, GetTokenText);
                case '!': return new TokenT<TokenType>(IsMatch('=') ? TokenType.NotEqual : TokenType.tkNot, startPos, GetTokenText);
                case '=': return new TokenT<TokenType>(IsMatch('=') ? TokenType.Equal : TokenType.Assign, startPos, GetTokenText);
                case '>': return new TokenT<TokenType>(IsMatch('=') ? TokenType.GreaterEqual : TokenType.Greater, startPos, GetTokenText);
                case '<': return new TokenT<TokenType>(IsMatch('=') ? TokenType.LessEqual : TokenType.Less, startPos, GetTokenText);
                case '&':
                    if (IsMatch('&')) return new TokenT<TokenType>(TokenType.tkAnd, startPos, "&&");
                    else throw new LexerException("Expected &&", CurrentPosition);
                case '|':
                    if (IsMatch('|')) return new TokenT<TokenType>(TokenType.tkOr, startPos, "||");
                    else throw new LexerException("Expected ||", CurrentPosition);
                default:
                    throw new LexerException($"Unknown symbol: {c}", startPos);
            }
        }

        public TokenT<TokenType> NextToken()
        {
            SkipWhitespace();
            var pos = CurrentPosition;
            if (IsAtEnd) return new TokenT<TokenType>(TokenType.Eof, pos, "Eof");

            var c = PeekChar();
            if (char.IsDigit(c)) return ScanNumber(pos);
            else if (IsAlpha(c)) return ScanIdentifier(pos);
            else if (c == '"') return ScanString(pos);
            else return ScanSymbol(pos);
        }
    }
}