using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using InterpreterVisitor;

namespace SimpleVM
{
    // Коды команд байткода
    public enum Commands
    {
        iass, rass, biass, icass, rcass, bicass, ic2ge, iif, c1div,
        rassaddc1div, rassadd, icassadd, bicassadd, go, stop,
        // Арифметические операции
        iadd, isub, imul, idiv,
        radd, rsub, rmul, rdiv,
        biadd, bisub, bimul, bidiv,
        i2r, i2bi, bi2r,
        // Операции сравнения
        ic2l, ic2le, ic2g, ic2e, ic2ne,
        rc2l, rc2le, rc2g, rc2ge, rc2e, rc2ne,
        bic2l, bic2le, bic2g, bic2ge, bic2e, bic2ne,
        // Логические операции
        band, bor, bnot,
        // Внешние вызовы
        call_ext,
        // Работа с массивами
        iaload, iastore, raload, rastore,
        biaload, biastore, baload, bastore
    }

    // Структура команды для Virtual Machine
    public struct Command
    {
        public Commands op;
        public int p1;
        public int p2;
        public int p3;

        public int gotoNum;

        public double rconst;
        public int iconst;
    }

    // Виртуальная Машина
    public static class VM
    {
        // Память ВМ
        public static double[] RMem;    // Вещественная память
        public static int[] IMem;       // Целочисленная память
        public static BigInteger[] BIMem; // Память больших чисел
        public static bool[] BMem;      // Логическая память

        public static Command[] Progr;  // Байткод
        public static BigInteger[] BIConsts; // Пул констант BigInteger

        // Главный цикл интерпретатора
        public static unsafe void Run()
        {
            int pc = 0;
            fixed (Command* pProgr = Progr)
            fixed (int* pIMem = IMem)
            fixed (double* pRMem = RMem)
            fixed (bool* pBMem = BMem)
            {
                while (pc >= 0)
                {
                    ref Command cmd = ref pProgr[pc];
                    switch (cmd.op)
                    {
                        case Commands.iass: pIMem[cmd.p1] = pIMem[cmd.p2]; pc++; break;
                        case Commands.rass: pRMem[cmd.p1] = pRMem[cmd.p2]; pc++; break;
                        case Commands.biass: BIMem[cmd.p1] = BIMem[cmd.p2]; pc++; break;
                        case Commands.icass: pIMem[cmd.p1] = cmd.iconst; pc++; break;
                        case Commands.rcass: pRMem[cmd.p1] = cmd.rconst; pc++; break;
                        case Commands.bicass: BIMem[cmd.p1] = BIConsts[cmd.iconst]; pc++; break;
                        case Commands.ic2ge: pBMem[cmd.p3] = pIMem[cmd.p1] >= cmd.iconst; pc++; break;
                        case Commands.iif:
                            if (pBMem[cmd.p1]) pc = cmd.gotoNum; else pc++;
                            break;
                        case Commands.c1div: pc++; break;
                        case Commands.rassaddc1div: pRMem[cmd.p1] += cmd.rconst / pIMem[cmd.p2]; pc++; break;
                        case Commands.rassadd: pc++; break;
                        case Commands.icassadd: pIMem[cmd.p1] += cmd.iconst; pc++; break;
                        case Commands.bicassadd: BIMem[cmd.p1] += BIConsts[cmd.iconst]; pc++; break;
                        case Commands.go: pc = cmd.gotoNum; break;
                        case Commands.stop: pc = -1; break;

                        case Commands.iadd: pIMem[cmd.p1] = pIMem[cmd.p2] + pIMem[cmd.p3]; pc++; break;
                        case Commands.isub: pIMem[cmd.p1] = pIMem[cmd.p2] - pIMem[cmd.p3]; pc++; break;
                        case Commands.imul: pIMem[cmd.p1] = pIMem[cmd.p2] * pIMem[cmd.p3]; pc++; break;
                        case Commands.idiv: pIMem[cmd.p1] = pIMem[cmd.p2] / pIMem[cmd.p3]; pc++; break;

                        case Commands.radd: pRMem[cmd.p1] = pRMem[cmd.p2] + pRMem[cmd.p3]; pc++; break;
                        case Commands.rsub: pRMem[cmd.p1] = pRMem[cmd.p2] - pRMem[cmd.p3]; pc++; break;
                        case Commands.rmul: pRMem[cmd.p1] = pRMem[cmd.p2] * pRMem[cmd.p3]; pc++; break;
                        case Commands.rdiv: pRMem[cmd.p1] = pRMem[cmd.p2] / pRMem[cmd.p3]; pc++; break;

                        case Commands.biadd: BIMem[cmd.p1] = BIMem[cmd.p2] + BIMem[cmd.p3]; pc++; break;
                        case Commands.bisub: BIMem[cmd.p1] = BIMem[cmd.p2] - BIMem[cmd.p3]; pc++; break;
                        case Commands.bimul: BIMem[cmd.p1] = BIMem[cmd.p2] * BIMem[cmd.p3]; pc++; break;
                        case Commands.bidiv: BIMem[cmd.p1] = BIMem[cmd.p2] / BIMem[cmd.p3]; pc++; break;

                        case Commands.i2r: pRMem[cmd.p1] = (double)pIMem[cmd.p2]; pc++; break;
                        case Commands.i2bi: BIMem[cmd.p1] = new System.Numerics.BigInteger(pIMem[cmd.p2]); pc++; break;
                        case Commands.bi2r: pRMem[cmd.p1] = (double)BIMem[cmd.p2]; pc++; break;

                        case Commands.ic2l: pBMem[cmd.p1] = pIMem[cmd.p2] < pIMem[cmd.p3]; pc++; break;
                        case Commands.ic2le: pBMem[cmd.p1] = pIMem[cmd.p2] <= pIMem[cmd.p3]; pc++; break;
                        case Commands.ic2g: pBMem[cmd.p1] = pIMem[cmd.p2] > pIMem[cmd.p3]; pc++; break;
                        case Commands.ic2e: pBMem[cmd.p1] = pIMem[cmd.p2] == pIMem[cmd.p3]; pc++; break;
                        case Commands.ic2ne: pBMem[cmd.p1] = pIMem[cmd.p2] != pIMem[cmd.p3]; pc++; break;

                        case Commands.rc2l: pBMem[cmd.p1] = pRMem[cmd.p2] < pRMem[cmd.p3]; pc++; break;
                        case Commands.rc2le: pBMem[cmd.p1] = pRMem[cmd.p2] <= pRMem[cmd.p3]; pc++; break;
                        case Commands.rc2g: pBMem[cmd.p1] = pRMem[cmd.p2] > pRMem[cmd.p3]; pc++; break;
                        case Commands.rc2ge: pBMem[cmd.p1] = pRMem[cmd.p2] >= pRMem[cmd.p3]; pc++; break;
                        case Commands.rc2e: pBMem[cmd.p1] = pRMem[cmd.p2] == pRMem[cmd.p3]; pc++; break;
                        case Commands.rc2ne: pBMem[cmd.p1] = pRMem[cmd.p2] != pRMem[cmd.p3]; pc++; break;

                        case Commands.bic2l: pBMem[cmd.p1] = BIMem[cmd.p2] < BIMem[cmd.p3]; pc++; break;
                        case Commands.bic2le: pBMem[cmd.p1] = BIMem[cmd.p2] <= BIMem[cmd.p3]; pc++; break;
                        case Commands.bic2g: pBMem[cmd.p1] = BIMem[cmd.p2] > BIMem[cmd.p3]; pc++; break;
                        case Commands.bic2ge: pBMem[cmd.p1] = BIMem[cmd.p2] >= BIMem[cmd.p3]; pc++; break;
                        case Commands.bic2e: pBMem[cmd.p1] = BIMem[cmd.p2] == BIMem[cmd.p3]; pc++; break;
                        case Commands.bic2ne: pBMem[cmd.p1] = BIMem[cmd.p2] != BIMem[cmd.p3]; pc++; break;

                        case Commands.band: pBMem[cmd.p1] = pBMem[cmd.p2] && pBMem[cmd.p3]; pc++; break;
                        case Commands.bor: pBMem[cmd.p1] = pBMem[cmd.p2] || pBMem[cmd.p3]; pc++; break;
                        case Commands.bnot: pBMem[cmd.p1] = !pBMem[cmd.p2]; pc++; break;

                        case Commands.call_ext:
                            if (cmd.p1 == 0) pRMem[cmd.p3] = Math.Sqrt(pRMem[cmd.p2]);
                            else if (cmd.p1 == 1) Console.WriteLine(pRMem[cmd.p2]);
                            else if (cmd.p1 == 2) Console.WriteLine(BIMem[cmd.p2]);
                            pc++; break;

                        case Commands.iaload:
                            { int idx = pIMem[cmd.p3]; if (idx < 0 || idx >= cmd.iconst) throw new Exception($"Index {idx} out of bounds at pc {pc}"); pIMem[cmd.p1] = pIMem[cmd.p2 + idx]; pc++; } break;
                        case Commands.raload:
                            { int idx = pIMem[cmd.p3]; if (idx < 0 || idx >= cmd.iconst) throw new Exception($"Index {idx} out of bounds at pc {pc}"); pRMem[cmd.p1] = pRMem[cmd.p2 + idx]; pc++; } break;
                        case Commands.biaload:
                            { int idx = pIMem[cmd.p3]; if (idx < 0 || idx >= cmd.iconst) throw new Exception($"Index {idx} out of bounds at pc {pc}"); BIMem[cmd.p1] = BIMem[cmd.p2 + idx]; pc++; } break;
                        case Commands.baload:
                            { int idx = pIMem[cmd.p3]; if (idx < 0 || idx >= cmd.iconst) throw new Exception($"Index {idx} out of bounds at pc {pc}"); pBMem[cmd.p1] = pBMem[cmd.p2 + idx]; pc++; } break;

                        case Commands.iastore:
                            { int idx = pIMem[cmd.p2]; if (idx < 0 || idx >= cmd.iconst) throw new Exception($"Index {idx} out of bounds at pc {pc}"); pIMem[cmd.p1 + idx] = pIMem[cmd.p3]; pc++; } break;
                        case Commands.rastore:
                            { int idx = pIMem[cmd.p2]; if (idx < 0 || idx >= cmd.iconst) throw new Exception($"Index {idx} out of bounds at pc {pc}"); pRMem[cmd.p1 + idx] = pRMem[cmd.p3]; pc++; } break;
                        case Commands.biastore:
                            { int idx = pIMem[cmd.p2]; if (idx < 0 || idx >= cmd.iconst) throw new Exception($"Index {idx} out of bounds at pc {pc}"); BIMem[cmd.p1 + idx] = BIMem[cmd.p3]; pc++; } break;
                        case Commands.bastore:
                            { int idx = pIMem[cmd.p2]; if (idx < 0 || idx >= cmd.iconst) throw new Exception($"Index {idx} out of bounds at pc {pc}"); pBMem[cmd.p1 + idx] = pBMem[cmd.p3]; pc++; } break;

                        default:
                            throw new Exception($"Missing implementation for instruction {cmd.op} ({(int)cmd.op}) at pc {pc}");
                    }
                }
            }
        }
    }

    // Генератор байткода
    public class BytecodeBuilder
    {
        private List<Command> cmds;
        private List<BigInteger> biConsts;

        public BytecodeBuilder()
        {
            cmds = new List<Command>();
            biConsts = new List<BigInteger>();
        }

        public BigInteger[] GetBIConsts()
        {
            return biConsts.ToArray();
        }

        public int AddBIConst(BigInteger val)
        {
            int index = biConsts.IndexOf(val);
            if (index == -1)
            {
                biConsts.Add(val);
                index = biConsts.Count - 1;
            }
            return index;
        }

        // s = r
        public void EmitRCASS(int p1, double r)
        {
            Command c = new Command();
            c.op = Commands.rcass;
            c.p1 = p1;
            c.rconst = r;

            cmds.Add(c);
        }

        // i = val
        public void EmitICASS(int p1, int val)
        {
            Command c = new Command();
            c.op = Commands.icass;
            c.p1 = p1;
            c.iconst = val;

            cmds.Add(c);
        }

        // bi = val
        public void EmitBICASS(int p1, BigInteger val)
        {
            Command c = new Command();
            c.op = Commands.bicass;
            c.p1 = p1;
            c.iconst = AddBIConst(val);

            cmds.Add(c);
        }

        // b = (IMem[p1] >= val)
        public void EmitIC2GE(int p1, int val, int pres)
        {
            Command c = new Command();
            c.op = Commands.ic2ge;
            c.p1 = p1;
            c.p3 = pres;
            c.iconst = val;

            cmds.Add(c);
        }

        // if BMem[cond] then goto target
        public void EmitIIF(int cond, int target)
        {
            Command c = new Command();
            c.op = Commands.iif;
            c.p1 = cond;
            c.gotoNum = target;

            cmds.Add(c);
        }

        // s += r / i
        public void EmitRAddC1Div(int pres, double r, int p2)
        {
            Command c = new Command();
            c.op = Commands.rassaddc1div;
            c.p1 = pres;
            c.p2 = p2;
            c.rconst = r;

            cmds.Add(c);
        }

        // i += delta
        public void EmitIAdd(int p1, int delta)
        {
            Command c = new Command();
            c.op = Commands.icassadd;
            c.p1 = p1;
            c.iconst = delta;

            cmds.Add(c);
        }

        // bi += delta
        public void EmitBIAdd(int p1, BigInteger delta)
        {
            Command c = new Command();
            c.op = Commands.bicassadd;
            c.p1 = p1;
            c.iconst = AddBIConst(delta);

            cmds.Add(c);
        }

        // goto target
        public void EmitGO(int target)
        {
            Command c = new Command();
            c.op = Commands.go;
            c.gotoNum = target;

            cmds.Add(c);
        }

        public void EmitStop()
        {
            Command c = new Command();
            c.op = Commands.stop;

            cmds.Add(c);
        }
        
        // Присвоение (int, double, BigInteger)
        public void EmitIASS(int p1, int p2) { Command c = new Command(); c.op = Commands.iass; c.p1 = p1; c.p2 = p2; cmds.Add(c); }
        public void EmitRASS(int p1, int p2) { Command c = new Command(); c.op = Commands.rass; c.p1 = p1; c.p2 = p2; cmds.Add(c); }
        public void EmitBIASS(int p1, int p2) { Command c = new Command(); c.op = Commands.biass; c.p1 = p1; c.p2 = p2; cmds.Add(c); }

        // Арифметика (int)
        public void EmitIAddFunc(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.iadd; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitISub(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.isub; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitIMul(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.imul; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitIDiv(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.idiv; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }

        // Арифметика (double)
        public void EmitRAddFunc(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.radd; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitRSub(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.rsub; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitRMul(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.rmul; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitRDiv(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.rdiv; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }

        // Арифметика (BigInteger)
        public void EmitBIAddFunc(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.biadd; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitBISub(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.bisub; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitBIMul(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.bimul; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitBIDiv(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.bidiv; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }

        // Приведение типов
        public void EmitI2R(int p1, int p2) { Command c = new Command(); c.op = Commands.i2r; c.p1 = p1; c.p2 = p2; cmds.Add(c); }
        public void EmitI2BI(int p1, int p2) { Command c = new Command(); c.op = Commands.i2bi; c.p1 = p1; c.p2 = p2; cmds.Add(c); }
        public void EmitBI2R(int p1, int p2) { Command c = new Command(); c.op = Commands.bi2r; c.p1 = p1; c.p2 = p2; cmds.Add(c); }
        
        // Сравнения (int)
        public void EmitIC2L(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.ic2l; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitIC2LE(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.ic2le; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitIC2G(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.ic2g; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitIC2E(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.ic2e; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitIC2NE(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.ic2ne; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }

        // Сравнения (double)
        public void EmitRC2L(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.rc2l; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitRC2LE(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.rc2le; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitRC2G(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.rc2g; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitRC2GE(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.rc2ge; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitRC2E(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.rc2e; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitRC2NE(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.rc2ne; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }

        // Сравнения (BigInteger)
        public void EmitBIC2L(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.bic2l; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitBIC2LE(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.bic2le; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitBIC2G(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.bic2g; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitBIC2GE(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.bic2ge; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitBIC2E(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.bic2e; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitBIC2NE(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.bic2ne; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }

        // Логические операторы
        public void EmitBAnd(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.band; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitBOr(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.bor; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }
        public void EmitBNot(int p1, int p2) { Command c = new Command(); c.op = Commands.bnot; c.p1 = p1; c.p2 = p2; cmds.Add(c); }
        
        // Внешние вызовы
        public void EmitCallExt(int p1, int p2, int p3) { Command c = new Command(); c.op = Commands.call_ext; c.p1 = p1; c.p2 = p2; c.p3 = p3; cmds.Add(c); }

        // Работа с массивами
        public void EmitIALoad(int p1, int p2, int p3, int sz) { Command c = new Command(); c.op = Commands.iaload; c.p1 = p1; c.p2 = p2; c.p3 = p3; c.iconst = sz; cmds.Add(c); }
        public void EmitRALoad(int p1, int p2, int p3, int sz) { Command c = new Command(); c.op = Commands.raload; c.p1 = p1; c.p2 = p2; c.p3 = p3; c.iconst = sz; cmds.Add(c); }
        public void EmitBIALoad(int p1, int p2, int p3, int sz) { Command c = new Command(); c.op = Commands.biaload; c.p1 = p1; c.p2 = p2; c.p3 = p3; c.iconst = sz; cmds.Add(c); }
        public void EmitBALoad(int p1, int p2, int p3, int sz) { Command c = new Command(); c.op = Commands.baload; c.p1 = p1; c.p2 = p2; c.p3 = p3; c.iconst = sz; cmds.Add(c); }

        public void EmitIAStore(int p1, int p2, int p3, int sz) { Command c = new Command(); c.op = Commands.iastore; c.p1 = p1; c.p2 = p2; c.p3 = p3; c.iconst = sz; cmds.Add(c); }
        public void EmitRAStore(int p1, int p2, int p3, int sz) { Command c = new Command(); c.op = Commands.rastore; c.p1 = p1; c.p2 = p2; c.p3 = p3; c.iconst = sz; cmds.Add(c); }
        public void EmitBIAStore(int p1, int p2, int p3, int sz) { Command c = new Command(); c.op = Commands.biastore; c.p1 = p1; c.p2 = p2; c.p3 = p3; c.iconst = sz; cmds.Add(c); }
        public void EmitBAStore(int p1, int p2, int p3, int sz) { Command c = new Command(); c.op = Commands.bastore; c.p1 = p1; c.p2 = p2; c.p3 = p3; c.iconst = sz; cmds.Add(c); }

        public int GetProgramSize()
        {
            return cmds.Count;
        }

        public void UpdateJumpTarget(int cmdIndex, int gotoNum)
        {
            Command c = cmds[cmdIndex];
            c.gotoNum = gotoNum;
            cmds[cmdIndex] = c;
        }

        public Command[] Build()
        {
            return cmds.ToArray();
        }
        public void EmitBinOp(Commands op, int resAddr, int leftAddr, int rightAddr)
        {
            Command c = new Command();
            c.op = op;
            c.p1 = resAddr;
            c.p2 = leftAddr;
            c.p3 = rightAddr;
            cmds.Add(c);
        }

        public void EmitArrayOp(Commands op, int targetOrBase, int targetOrIndex, int indexOrVal, int arraySize)
        {
            Command c = new Command();
            c.op = op;
            c.p1 = targetOrBase;
            c.p2 = targetOrIndex;
            c.p3 = indexOrVal;
            c.iconst = arraySize;
            cmds.Add(c);
        }

        public void EmitMove(SemanticType varType, int addr, int resAddr)
        {
            Command c = new Command();
            if (varType == SemanticType.IntType || varType == SemanticType.BoolType) c.op = Commands.iass;
            else if (varType == SemanticType.DoubleType) c.op = Commands.rass;
            else if (varType == SemanticType.BigIntType) c.op = Commands.biass;
            else throw new Exception("Unknown type " + varType);
            
            c.p1 = addr;
            c.p2 = resAddr;
            cmds.Add(c);
        }
        
        public int CurrentInstructionCount => cmds.Count;
        
        public void UpdateGotoTarget(int instrIndex, int targetIndex) { UpdateJumpTarget(instrIndex, targetIndex); }

        public void EmitGoto(int target) { EmitGO(target); }
    }
}
