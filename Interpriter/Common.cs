using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Text.RegularExpressions;

namespace InterpreterVisitor
{
    // --- Common ---
    public class Position
    {
        public int Line { get; }
        public int Col { get; }

        public Position(int line, int col)
        {
            Line = line;
            Col = col;
        }

        public override string ToString() => $"({Line},{Col})";
    }

    public abstract class BaseCompilerException : Exception
    {
        public Position Pos { get; }
        protected BaseCompilerException(string message, Position pos) : base(message)
        {
            Pos = pos;
        }
    }

    public class LexerException : BaseCompilerException { public LexerException(string msg, Position pos) : base(msg, pos) { } }
    public class SyntaxException : BaseCompilerException { public SyntaxException(string msg, Position pos) : base(msg, pos) { } }
    public class SemanticException : BaseCompilerException { public SemanticException(string msg, Position pos) : base(msg, pos) { } }

    public static class ErrorHelper
    {
        public static void OutputError(string prefix, BaseCompilerException e, string[] lines)
        {
            if (e.Pos.Line - 1 < lines.Length && e.Pos.Line - 1 >= 0)
            {
                var line = lines[e.Pos.Line - 1];
                Console.WriteLine(line);
                Console.WriteLine(new string(' ', Math.Max(0, e.Pos.Col - 1)) + "^");
            }
            Console.WriteLine($"{prefix} {e.Pos}: {e.Message}");
        }
    }

    // --- Lexer Base ---
    public class TokenT<TTokenType>
    {
        public TTokenType Typ { get; set; }
        public Position Pos { get; set; }
        public object Value { get; set; }
        public TokenT(TTokenType typ, Position pos, object value)
        {
            Typ = typ; Pos = pos; Value = value;
        }
    }

    public interface ILexer<TTokenType>
    {
        string[] GetLines();
        TokenT<TTokenType> NextToken();
        bool TokenTypeIsEof(TTokenType tt);
    }

    public abstract class LexerBase
    {
        protected string code;
        protected int line = 1;
        protected int column = 1;
        protected int cur = 0;
        protected int tokenStart = 0;
        protected bool atEoln = false;

        public LexerBase(string code) { this.code = code; }

        public Position CurrentPosition => new Position(line, column);
        public bool IsAtEnd => cur >= code.Length;
        public string GetTokenText => code.Substring(tokenStart, cur - tokenStart);
        protected void StartToken() => tokenStart = cur;

        protected void SkipWhitespace()
        {
            while (IsWhitespace(PeekChar()) && !IsAtEnd)
                NextChar();
        }

        protected char NextChar()
        {
            char result = PeekChar();
            if (result == '\0') return result;

            if (result == '\n')
            {
                atEoln = false;
                line++;
                column = 1;
            }
            else
            {
                column++;
            }

            if (result == '\n') atEoln = true;
            cur++;
            return result;
        }

        protected bool IsMatch(char expected)
        {
            if (PeekChar() != expected) return false;
            NextChar();
            return true;
        }

        protected char PeekChar() => IsAtEnd ? '\0' : code[cur];

        protected char PeekNextChar() => (cur + 1 >= code.Length) ? '\0' : code[cur + 1];

        protected static bool IsAlpha(char c) => Regex.IsMatch(c.ToString(), "[A-Za-zА-Яа-яёЁ_]");
        protected static bool IsAlphaNumeric(char c) => IsAlpha(c) || char.IsDigit(c);
        protected static bool IsWhitespace(char c) => c == '\r' || c == '\u0007' || c == ' ' || c == '\n' || c == '\t';

        protected string ReadNumber()
        {
            StartToken();
            while (char.IsDigit(PeekChar())) NextChar();
            if (PeekChar() == '.' && char.IsDigit(PeekNextChar()))
            {
                NextChar();
                while (char.IsDigit(PeekChar())) NextChar();
            }
            return GetTokenText;
        }

        protected string ReadIdentifier()
        {
            StartToken();
            if (IsAlpha(PeekChar()))
            {
                NextChar();
                while (IsAlphaNumeric(PeekChar())) NextChar();
            }
            return GetTokenText;
        }

        protected string ReadString(char quoteChar = '"')
        {
            StartToken();
            if (IsMatch(quoteChar))
            {
                while (PeekChar() != quoteChar && !IsAtEnd) NextChar();
                if (!IsMatch(quoteChar))
                    throw new LexerException("Unterminated string constant", CurrentPosition);
            }
            return GetTokenText;
        }

        public string[] GetLines() => code.Split('\n');
    }

    // --- Parser Base ---
    public abstract class ParserBase<TTokenType>
    {
        protected ILexer<TTokenType> lex;
        protected int current = 0;
        protected TokenT<TTokenType> curToken;

        public ParserBase(ILexer<TTokenType> lex)
        {
            this.lex = lex;
            NextLexem();
        }

        public TokenT<TTokenType> PeekToken => curToken;
        public TokenT<TTokenType> CurrentToken => curToken;
        public bool IsAtEnd => lex.TokenTypeIsEof(CurrentToken.Typ);

        public TokenT<TTokenType> NextLexem()
        {
            var result = curToken;
            curToken = lex.NextToken();
            if (!IsAtEnd) current++;
            return result;
        }

        public bool At(params TTokenType[] types)
        {
            return types.Contains(PeekToken.Typ);
        }

        public bool IsMatch(params TTokenType[] types)
        {
            if (At(types))
            {
                NextLexem();
                return true;
            }
            return false;
        }

        public TokenT<TTokenType> Requires(params TTokenType[] types)
        {
            if (At(types)) return NextLexem();
            throw ExpectedError(types);
        }

        protected Exception ExpectedError(params TTokenType[] types)
        {
            var typesStr = string.Join(" or ", types);
            return new SyntaxException($"{typesStr} expected but {PeekToken.Typ} found", PeekToken.Pos);
        }
    }
}
