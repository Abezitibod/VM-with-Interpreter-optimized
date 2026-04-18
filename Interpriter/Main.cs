using System;
using System.Collections.Generic;
using System.Text;

namespace InterpreterVisitor
{
    class Program
    {
        static void Main(string[] args)
        {
            var text = @"i = sqrt(2); sum = 0.0;
while i<100000000 do {sum += 1/i; i += 1}; print(sum)";

            var lex = new Lexer(text);
            try
            {
                var par = new Parser(lex);
                var progr = par.MainProgram();

                var semcheck = new SemanticCheckVisitor();
                progr.VisitP(semcheck);

                Console.WriteLine("Semantic check passed successfully.");
            }
            catch (LexerException e)
            {
                ErrorHelper.OutputError("Lexical Error:", e, lex.GetLines());
            }
            catch (SyntaxException e)
            {
                ErrorHelper.OutputError("Syntax Error:", e, lex.GetLines());
            }
            catch (SemanticException e)
            {
                ErrorHelper.OutputError("Semantic Error:", e, lex.GetLines());
            }
        }
    }
}