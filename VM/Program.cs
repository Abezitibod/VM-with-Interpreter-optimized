using System;
using System.Collections.Generic;
using System.Diagnostics;
using InterpreterVisitor;

namespace SimpleVM
{
    // Основная программа
    class Program
    {
        static void CompileProgram()
        {
            var text = @"


s = 0.0; i = 1; 
while i<100000000 do {
    s += 1.0/i;
    i = i + 1;
};


";
            var lex = new Lexer(text);
            try
            {
                var par = new Parser(lex);
                var progr = par.MainProgram();

                var semcheck = new SemanticCheckVisitor();
                progr.VisitP(semcheck);

                Console.WriteLine("Semantic check passed successfully.");

                var bc = new BytecodeBuilder();
                var codeGen = new CodeGeneratorVisitor(bc);
                
                // Генерируем байт-код из AST
                progr.VisitP(codeGen);
                
                // Добавляем команду остановки в конец
                bc.EmitStop();

                // Выделяем память для VM на основе найденных переменных
                codeGen.AllocateVMMemory();

                VM.BIConsts = bc.GetBIConsts();
                VM.Progr = bc.Build();
                Console.WriteLine("Bytecode generated successfully.");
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

        static void Dump()
        {
            // Используем интерполяцию строк для аналога Println
            double s = VM.RMem.Length > 0 ? VM.RMem[0] : 0;
            int i = VM.IMem.Length > 0 ? VM.IMem[0] : 0;
            bool b = VM.BMem.Length > 0 ? VM.BMem[0] : false;
            System.Numerics.BigInteger bi = VM.BIMem.Length > 0 ? VM.BIMem[0] : 0;

            Console.WriteLine($"s = {s} i = {i}");
        }

        static double RunBenchmark(Action action, int iterations)
        {
            Console.WriteLine($"Running benchmark ({iterations} iterations)...");
            var sw = new Stopwatch();

            for (int k = 0; k < iterations; k++)
            {
                // Сброс состояния для честного теста, если необходимо
                // В данном примере логика перезаписывает значения, но индекс команды (pc) сбрасывается внутри Run
                sw.Start();
                action();
                sw.Stop();
            }

            double avgTime = sw.ElapsedMilliseconds / (double)iterations;
            Console.WriteLine($"Total time: {sw.ElapsedMilliseconds} ms");
            Console.WriteLine($"Average time: {avgTime} ms");
            return avgTime;
        }

        static double RunCSharpBenchmark(int iterations)
        {
            Console.WriteLine($"\nRunning C# native benchmark ({iterations} iterations)...");
            var sw = new Stopwatch();

            double s = 0.0;
            long i = 1;

            for (int k = 0; k < iterations; k++)
            {
                sw.Start();
                
                s = 0.0;
                i = 1;

                while (i < 100000000)
                {
                    s += 1.0 / i;
                    i = i + 1;
                }
                
                sw.Stop();
                
                if (k == iterations - 1)
                {
                    Console.WriteLine($"C# Result: s = {s} i = {i}");
                }
            }

            double avgTime = sw.ElapsedMilliseconds / (double)iterations;
            Console.WriteLine($"Total time: {sw.ElapsedMilliseconds} ms");
            Console.WriteLine($"Average time: {avgTime} ms");
            return avgTime;
        }

        static void Main(string[] args)
        {
            CompileProgram();        // строим байткод

            Dump();

            // Запускаем бенчмарк виртуальной машины
            double vmTime = RunBenchmark(VM.Run, 3);

            Dump();
            
            // Запускаем бенчмарк нативного C#
            double csharpTime = RunCSharpBenchmark(3);

            // Выводим сравнение
            Console.WriteLine($"\n=== Result compare ===");
            Console.WriteLine($"Виртуальная машина медленнее нативного C# в {vmTime / csharpTime:F2} раз(а).");
        }
    }
}

