using System;
using System.Collections.Generic;
using InterpreterVisitor;

namespace SimpleVM
{
    public class CodeGeneratorVisitor : AutoVisitor
    {
        private BytecodeBuilder bc;
        
        // Словари для хранения адресов переменных в памяти VM
        private Dictionary<string, int> intVars = new Dictionary<string, int>();
        private Dictionary<string, int> doubleVars = new Dictionary<string, int>();
        private Dictionary<string, int> bigIntVars = new Dictionary<string, int>();
        private Dictionary<string, int> boolVars = new Dictionary<string, int>();

        // Счетчики свободных ячеек памяти
        private int nextIntAddr = 0;
        private int nextDoubleAddr = 0;
        private int nextBigIntAddr = 0;
        private int nextBoolAddr = 0;

        // Максимальное количество использованных ячеек памяти (для аллокации)
        private int maxIntAddr = 0;
        private int maxDoubleAddr = 0;
        private int maxBigIntAddr = 0;
        private int maxBoolAddr = 0;

        // Количество именованных переменных (для сборки мусора временных переменных)
        private int numNamedIntVars = 0;
        private int numNamedDoubleVars = 0;
        private int numNamedBigIntVars = 0;
        private int numNamedBoolVars = 0;

        public CodeGeneratorVisitor(BytecodeBuilder builder)
        {
            bc = builder;
            AllocateNamedVariables();
        }

        // Предварительное выделение адресов для всех именованных переменных
        private void AllocateNamedVariables()
        {
            foreach (var kvp in SymbolTable.Table)
            {
                if (kvp.Value.Kind == KindType.VarName)
                {
                    int size = kvp.Value.ArraySize > 0 ? kvp.Value.ArraySize : 1;
                    
                    switch (kvp.Value.Typ)
                    {
                        case SemanticType.IntType:
                        case SemanticType.UIntType:
                        case SemanticType.IntArrayType:
                            intVars[kvp.Key] = nextIntAddr;
                            nextIntAddr += size;
                            numNamedIntVars += size;
                            break;
                        case SemanticType.BigIntType:
                        case SemanticType.BigIntArrayType:
                            bigIntVars[kvp.Key] = nextBigIntAddr;
                            nextBigIntAddr += size;
                            numNamedBigIntVars += size;
                            break;
                        case SemanticType.DoubleType:
                        case SemanticType.DoubleArrayType:
                            doubleVars[kvp.Key] = nextDoubleAddr;
                            nextDoubleAddr += size;
                            numNamedDoubleVars += size;
                            break;
                        case SemanticType.BoolType:
                        case SemanticType.BoolArrayType:
                            boolVars[kvp.Key] = nextBoolAddr;
                            nextBoolAddr += size;
                            numNamedBoolVars += size;
                            break;
                    }
                }
            }
            
            // Инициализируем максимумы после выделения именованных переменных
            maxIntAddr = nextIntAddr;
            maxDoubleAddr = nextDoubleAddr;
            maxBigIntAddr = nextBigIntAddr;
            maxBoolAddr = nextBoolAddr;
        }

        private int AllocateIntAddr()
        {
            int addr = nextIntAddr++;
            if (nextIntAddr > maxIntAddr) maxIntAddr = nextIntAddr;
            return addr;
        }

        private void FreeIntAddr(int addr)
        {
        }

        private int AllocateDoubleAddr()
        {
            int addr = nextDoubleAddr++;
            if (nextDoubleAddr > maxDoubleAddr) maxDoubleAddr = nextDoubleAddr;
            return addr;
        }

        private void FreeDoubleAddr(int addr)
        {
        }

        private int AllocateBigIntAddr()
        {
            int addr = nextBigIntAddr++;
            if (nextBigIntAddr > maxBigIntAddr) maxBigIntAddr = nextBigIntAddr;
            return addr;
        }

        private void FreeBigIntAddr(int addr)
        {
        }

        private int AllocateBoolAddr()
        {
            int addr = nextBoolAddr++;
            if (nextBoolAddr > maxBoolAddr) maxBoolAddr = nextBoolAddr;
            return addr;
        }

        private void FreeBoolAddr(int addr)
        {
        }

        // Получение адреса переменной
        private int GetVarAddress(string name, SemanticType type)
        {
            switch (type)
            {
                case SemanticType.IntType:
                case SemanticType.UIntType:
                case SemanticType.IntArrayType:
                    return intVars[name];
                case SemanticType.BigIntType:
                case SemanticType.BigIntArrayType:
                    return bigIntVars[name];
                case SemanticType.DoubleType:
                case SemanticType.DoubleArrayType:
                    return doubleVars[name];
                case SemanticType.BoolType:
                case SemanticType.BoolArrayType:
                    return boolVars[name];
                default:
                    throw new Exception($"Unsupported variable type for VM: {type}");
            }
        }

        // Вспомогательный метод для получения типа выражения
        private SemanticType GetExprType(ExprNode ex)
        {
            return CalcTypesHelper.GetPureType(ex);
        }

        // Генерация кода для вычисления выражения с использованием временных переменных
        private int GenerateExpression(ExprNode ex, SemanticType expectedType)
        {
            if (ex is IntNode intNode)
            {
                if (expectedType == SemanticType.DoubleType)
                {
                    int addr = AllocateDoubleAddr();
                    bc.EmitRCASS(addr, (double)intNode.Value);
                    return addr;
                }
                else if (expectedType == SemanticType.BigIntType)
                {
                    int addr = AllocateBigIntAddr();
                    bc.EmitBICASS(addr, new System.Numerics.BigInteger(intNode.Value));
                    return addr;
                }
                else
                {
                    int addr = AllocateIntAddr();
                    bc.EmitICASS(addr, intNode.Value);
                    return addr;
                }
            }
            else if (ex is UIntNode uintNode)
            {
                if (expectedType == SemanticType.DoubleType)
                {
                    int addr = AllocateDoubleAddr();
                    bc.EmitRCASS(addr, (double)uintNode.Value);
                    return addr;
                }
                else if (expectedType == SemanticType.BigIntType)
                {
                    int addr = AllocateBigIntAddr();
                    bc.EmitBICASS(addr, new System.Numerics.BigInteger(uintNode.Value));
                    return addr;
                }
                else
                {
                    int addr = AllocateIntAddr();
                    bc.EmitICASS(addr, (int)uintNode.Value);
                    return addr;
                }
            }
            else if (ex is BigIntNode bigIntNode)
            {
                if (expectedType == SemanticType.DoubleType)
                {
                    int addr = AllocateDoubleAddr();
                    bc.EmitRCASS(addr, (double)bigIntNode.Value);
                    return addr;
                }
                else
                {
                    int addr = AllocateBigIntAddr();
                    bc.EmitBICASS(addr, bigIntNode.Value);
                    return addr;
                }
            }
            else if (ex is DoubleNode doubleNode)
            {
                int addr = AllocateDoubleAddr();
                bc.EmitRCASS(addr, doubleNode.Value);
                return addr;
            }
            else if (ex is IdNode idNode)
            {
                var varType = SymbolTable.Table[idNode.Name].Typ;
                int addr = GetVarAddress(idNode.Name, varType);
                
                if (varType != SemanticType.DoubleType && expectedType == SemanticType.DoubleType)
                {
                    int convAddr = AllocateDoubleAddr();
                    if (varType == SemanticType.BigIntType)
                        bc.EmitBI2R(convAddr, addr);
                    else
                        bc.EmitI2R(convAddr, addr);
                    return convAddr;
                }
                else if (varType != SemanticType.BigIntType && expectedType == SemanticType.BigIntType)
                {
                    int convAddr = AllocateBigIntAddr();
                    bc.EmitI2BI(convAddr, addr);
                    return convAddr;
                }
                return addr;
            }
            else if (ex is BinOpNode binOp)
            {
                var leftType = CalcTypesHelper.GetPureType(binOp.Left);
                var rightType = CalcTypesHelper.GetPureType(binOp.Right);
                
                // Определяем тип операции (int, BigInt или double)
                SemanticType opType;
                if (leftType == SemanticType.DoubleType || rightType == SemanticType.DoubleType || binOp.Op == OpType.opDivide)
                    opType = SemanticType.DoubleType;
                else if (leftType == SemanticType.BigIntType || rightType == SemanticType.BigIntType)
                    opType = SemanticType.BigIntType;
                else
                    opType = SemanticType.IntType;

                int leftAddr = GenerateExpression(binOp.Left, opType);
                int rightAddr = GenerateExpression(binOp.Right, opType);

                int resAddr;
                Commands cmdOp;

                if (opType == SemanticType.DoubleType)
                {
                    resAddr = AllocateDoubleAddr();
                    switch (binOp.Op)
                    {
                        case OpType.opPlus: cmdOp = Commands.radd; break;
                        case OpType.opMinus: cmdOp = Commands.rsub; break;
                        case OpType.opMultiply: cmdOp = Commands.rmul; break;
                        case OpType.opDivide: cmdOp = Commands.rdiv; break;
                        default: throw new NotImplementedException($"Операция {binOp.Op} не поддерживается");
                    }
                }
                else if (opType == SemanticType.BigIntType)
                {
                    resAddr = AllocateBigIntAddr();
                    switch (binOp.Op)
                    {
                        case OpType.opPlus: cmdOp = Commands.biadd; break;
                        case OpType.opMinus: cmdOp = Commands.bisub; break;
                        case OpType.opMultiply: cmdOp = Commands.bimul; break;
                        case OpType.opDivide: cmdOp = Commands.bidiv; break;
                        default: throw new NotImplementedException($"Операция {binOp.Op} не поддерживается");
                    }
                }
                else
                {
                    resAddr = AllocateIntAddr();
                    switch (binOp.Op)
                    {
                        case OpType.opPlus: cmdOp = Commands.iadd; break;
                        case OpType.opMinus: cmdOp = Commands.isub; break;
                        case OpType.opMultiply: cmdOp = Commands.imul; break;
                        case OpType.opDivide: cmdOp = Commands.idiv; break;
                        default: throw new NotImplementedException($"Операция {binOp.Op} не поддерживается");
                    }
                }

                bc.EmitBinOp(cmdOp, resAddr, leftAddr, rightAddr);

                // Освобождаем временные переменные операндов
                if (opType == SemanticType.DoubleType)
                {
                    FreeDoubleAddr(leftAddr);
                    FreeDoubleAddr(rightAddr);
                }
                else if (opType == SemanticType.BigIntType)
                {
                    FreeBigIntAddr(leftAddr);
                    FreeBigIntAddr(rightAddr);
                }
                else
                {
                    FreeIntAddr(leftAddr);
                    FreeIntAddr(rightAddr);
                }

                // Если результат int/BigInt, а ожидается double, делаем конвертацию
                if (opType != SemanticType.DoubleType && expectedType == SemanticType.DoubleType)
                {
                    int convAddr = AllocateDoubleAddr();
                    if (opType == SemanticType.BigIntType)
                        bc.EmitBI2R(convAddr, resAddr);
                    else
                        bc.EmitI2R(convAddr, resAddr);
                    
                    if (opType == SemanticType.BigIntType) FreeBigIntAddr(resAddr);
                    else FreeIntAddr(resAddr);
                    
                    return convAddr;
                }
                // Если результат int, а ожидается BigInt, делаем конвертацию
                else if (opType == SemanticType.IntType && expectedType == SemanticType.BigIntType)
                {
                    int convAddr = AllocateBigIntAddr();
                    bc.EmitI2BI(convAddr, resAddr);
                    FreeIntAddr(resAddr);
                    return convAddr;
                }

                return resAddr;
            }
            else if (ex is FuncCallNode funcCall)
            {
                if (funcCall.Name.Name == "sqrt")
                {
                    // Вычисляем аргумент
                    int argAddr = GenerateExpression(funcCall.Pars.Lst[0], SemanticType.DoubleType);
                    int resAddr = AllocateDoubleAddr();
                    // 0 - ID функции sqrt
                    bc.EmitCallExt(0, argAddr, resAddr);
                    FreeDoubleAddr(argAddr);
                    return resAddr;
                }
                throw new NotImplementedException("Function not supported");
            }
            else if (ex is ArrayAccessNode arrAcc)
            {
                var arrayType = SymbolTable.Table[arrAcc.Ident.Name].Typ;
                var arraySize = SymbolTable.Table[arrAcc.Ident.Name].ArraySize;
                var baseAddr = GetVarAddress(arrAcc.Ident.Name, arrayType);
                int indexAddr = GenerateExpression(arrAcc.Index, SemanticType.IntType);
                
                int resAddr;
                Commands loadCmd = Commands.iaload;
                
                if (arrayType == SemanticType.DoubleArrayType) 
                    { resAddr = AllocateDoubleAddr(); loadCmd = Commands.raload; }
                else if (arrayType == SemanticType.BigIntArrayType) 
                    { resAddr = AllocateBigIntAddr(); loadCmd = Commands.biaload; }
                else if (arrayType == SemanticType.BoolArrayType) 
                    { resAddr = AllocateBoolAddr(); loadCmd = Commands.baload; }
                else 
                    { resAddr = AllocateIntAddr(); loadCmd = Commands.iaload; }
                    
                bc.EmitArrayOp(loadCmd, resAddr, baseAddr, indexAddr, arraySize);
                FreeIntAddr(indexAddr);
                return resAddr;
            }

            throw new NotImplementedException("Expr type not supported");
        }

        // Генерация кода для логических выражений (возвращает адрес в BMem)
        private int GenerateBoolExpression(ExprNode ex)
        {
            if (ex is BinOpNode binOp)
            {
                // Логические операции (&&, ||)
                if (binOp.Op == OpType.opAnd || binOp.Op == OpType.opOr)
                {
                    int leftAddr = GenerateBoolExpression(binOp.Left);
                    int rightAddr = GenerateBoolExpression(binOp.Right);
                    int resAddr = AllocateBoolAddr();
                    
                    Commands cmdOp = binOp.Op == OpType.opAnd ? Commands.band : Commands.bor;
                    bc.EmitBinOp(cmdOp, resAddr, leftAddr, rightAddr);
                    
                    FreeBoolAddr(leftAddr);
                    FreeBoolAddr(rightAddr);
                    
                    return resAddr;
                }
                
                // Операции сравнения (<, >, ==, !=, <=, >=)
                var leftType = CalcTypesHelper.GetPureType(binOp.Left);
                var rightType = CalcTypesHelper.GetPureType(binOp.Right);
                
                SemanticType opType;
                if (leftType == SemanticType.DoubleType || rightType == SemanticType.DoubleType)
                    opType = SemanticType.DoubleType;
                else if (leftType == SemanticType.BigIntType || rightType == SemanticType.BigIntType)
                    opType = SemanticType.BigIntType;
                else
                    opType = SemanticType.IntType;

                int cmpLeftAddr = GenerateExpression(binOp.Left, opType);
                int cmpRightAddr = GenerateExpression(binOp.Right, opType);
                int resAddrBool = AllocateBoolAddr();

                Commands cmpCmdOp;
                if (opType == SemanticType.DoubleType)
                {
                    switch (binOp.Op)
                    {
                        case OpType.opLess: cmpCmdOp = Commands.rc2l; break;
                        case OpType.opLessEqual: cmpCmdOp = Commands.rc2le; break;
                        case OpType.opGreater: cmpCmdOp = Commands.rc2g; break;
                        case OpType.opGreaterEqual: cmpCmdOp = Commands.rc2ge; break;
                        case OpType.opEqual: cmpCmdOp = Commands.rc2e; break;
                        case OpType.opNotEqual: cmpCmdOp = Commands.rc2ne; break;
                        default: throw new NotImplementedException($"Операция сравнения {binOp.Op} не поддерживается");
                    }
                }
                else if (opType == SemanticType.BigIntType)
                {
                    switch (binOp.Op)
                    {
                        case OpType.opLess: cmpCmdOp = Commands.bic2l; break;
                        case OpType.opLessEqual: cmpCmdOp = Commands.bic2le; break;
                        case OpType.opGreater: cmpCmdOp = Commands.bic2g; break;
                        case OpType.opGreaterEqual: cmpCmdOp = Commands.bic2ge; break;
                        case OpType.opEqual: cmpCmdOp = Commands.bic2e; break;
                        case OpType.opNotEqual: cmpCmdOp = Commands.bic2ne; break;
                        default: throw new NotImplementedException($"Операция сравнения {binOp.Op} не поддерживается");
                    }
                }
                else
                {
                    switch (binOp.Op)
                    {
                        case OpType.opLess: cmpCmdOp = Commands.ic2l; break;
                        case OpType.opLessEqual: cmpCmdOp = Commands.ic2le; break;
                        case OpType.opGreater: cmpCmdOp = Commands.ic2g; break;
                        case OpType.opGreaterEqual: cmpCmdOp = Commands.ic2ge; break; // Используем новую команду вместо старой ic2ge
                        case OpType.opEqual: cmpCmdOp = Commands.ic2e; break;
                        case OpType.opNotEqual: cmpCmdOp = Commands.ic2ne; break;
                        default: throw new NotImplementedException($"Операция сравнения {binOp.Op} не поддерживается");
                    }
                }

                bc.EmitBinOp(cmpCmdOp, resAddrBool, cmpLeftAddr, cmpRightAddr);
                
                if (opType == SemanticType.DoubleType)
                {
                    FreeDoubleAddr(cmpLeftAddr);
                    FreeDoubleAddr(cmpRightAddr);
                }
                else if (opType == SemanticType.BigIntType)
                {
                    FreeBigIntAddr(cmpLeftAddr);
                    FreeBigIntAddr(cmpRightAddr);
                }
                else
                {
                    FreeIntAddr(cmpLeftAddr);
                    FreeIntAddr(cmpRightAddr);
                }
                
                return resAddrBool;
            }
            
            throw new NotImplementedException($"Логическое выражение {ex.GetType().Name} пока не поддерживается");
        }

        public override void VisitAssign(AssignNode ass)
        {
            var varName = ass.Ident.Name;
            var varType = SymbolTable.Table[varName].Typ;
            var addr = GetVarAddress(varName, varType);

            // Простая оптимизация для присваивания констант
            if (ass.Expr is IntNode intNode && varType == SemanticType.IntType)
            {
                bc.EmitICASS(addr, intNode.Value);
            }
            else if (ass.Expr is UIntNode uintNode && varType == SemanticType.UIntType)
            {
                bc.EmitICASS(addr, (int)uintNode.Value);
            }
            else if (ass.Expr is BigIntNode bigIntNode && varType == SemanticType.BigIntType)
            {
                bc.EmitBICASS(addr, bigIntNode.Value);
            }
            else if (ass.Expr is DoubleNode doubleNode && varType == SemanticType.DoubleType)
            {
                bc.EmitRCASS(addr, doubleNode.Value);
            }
            else if (ass.Expr is IntNode intToDoubleNode && varType == SemanticType.DoubleType)
            {
                bc.EmitRCASS(addr, intToDoubleNode.Value);
            }
            else if (ass.Expr is UIntNode uintToDoubleNode && varType == SemanticType.DoubleType)
            {
                bc.EmitRCASS(addr, uintToDoubleNode.Value);
            }
            else if (ass.Expr is BigIntNode bigIntToDoubleNode && varType == SemanticType.DoubleType)
            {
                bc.EmitRCASS(addr, (double)bigIntToDoubleNode.Value);
            }
            else if (ass.Expr is IntNode intToBigIntNode && varType == SemanticType.BigIntType)
            {
                bc.EmitBICASS(addr, new System.Numerics.BigInteger(intToBigIntNode.Value));
            }
            else if (ass.Expr is UIntNode uintToBigIntNode && varType == SemanticType.BigIntType)
            {
                bc.EmitBICASS(addr, new System.Numerics.BigInteger(uintToBigIntNode.Value));
            }
            else
            {
                // Вычисляем сложное выражение и копируем результат в переменную
                int resAddr = GenerateExpression(ass.Expr, varType);
                bc.EmitMove(varType, addr, resAddr);
                
                if (varType == SemanticType.DoubleType) FreeDoubleAddr(resAddr);
                else if (varType == SemanticType.BigIntType) FreeBigIntAddr(resAddr);
                else FreeIntAddr(resAddr);
            }
        }

        public override void VisitAssignPlus(AssignPlusNode ass)
        {
            var varName = ass.Ident.Name;
            var varType = SymbolTable.Table[varName].Typ;
            var addr = GetVarAddress(varName, varType);

            if (varType == SemanticType.IntType && ass.Expr is IntNode intNode)
            {
                bc.EmitIAdd(addr, intNode.Value);
            }
            else if (varType == SemanticType.UIntType && ass.Expr is UIntNode uintNode)
            {
                bc.EmitIAdd(addr, (int)uintNode.Value);
            }
            else if (varType == SemanticType.BigIntType && ass.Expr is BigIntNode bigIntNode)
            {
                bc.EmitBIAdd(addr, bigIntNode.Value);
            }
            // Распознавание паттерна: s += 1.0 / i
            else if (varType == SemanticType.DoubleType && ass.Expr is BinOpNode binOp && binOp.Op == OpType.opDivide && binOp.Left is DoubleNode dNode && binOp.Right is IdNode idNode)
            {
                var rightType = SymbolTable.Table[idNode.Name].Typ;
                if (rightType != SemanticType.DoubleType)
                {
                    var rightAddr = GetVarAddress(idNode.Name, rightType);
                    bc.EmitRAddC1Div(addr, dNode.Value, rightAddr);
                    return;
                }
            }
            else
            {
                // Общий случай для +=
                int resAddr = GenerateExpression(ass.Expr, varType);
                if (varType == SemanticType.DoubleType)
                {
                    bc.EmitBinOp(Commands.radd, addr, addr, resAddr);
                    FreeDoubleAddr(resAddr);
                }
                else if (varType == SemanticType.BigIntType)
                {
                    bc.EmitBinOp(Commands.biadd, addr, addr, resAddr);
                    FreeBigIntAddr(resAddr);
                }
                else
                {
                    bc.EmitBinOp(Commands.iadd, addr, addr, resAddr);
                    FreeIntAddr(resAddr);
                }
            }
        }

        public override void VisitWhile(WhileNode whn)
        {
            // Сохраняем адрес начала цикла
            int loopStart = bc.CurrentInstructionCount;

            // Вычисляем условие цикла (любой сложности)
            int condAddr = GenerateBoolExpression(whn.Condition);

            // Инвертируем условие (если false, то выходим из цикла)
            int notCondAddr = AllocateBoolAddr();
            bc.EmitBinOp(Commands.bnot, notCondAddr, condAddr, 0);
            
            FreeBoolAddr(condAddr);

            // Запоминаем индекс команды условного перехода, чтобы потом обновить адрес
            int jumpInstructionIndex = bc.CurrentInstructionCount;
            // Если !cond (notCondAddr == true), то выходим из цикла
            bc.EmitIIF(notCondAddr, 0); // 0 - заглушка, обновим позже
            
            FreeBoolAddr(notCondAddr);

            // Генерируем тело цикла
            whn.Stat.VisitP(this);

            // Переход в начало цикла
            bc.EmitGoto(loopStart);

            // Обновляем адрес выхода из цикла
            int loopEnd = bc.CurrentInstructionCount;
            bc.UpdateGotoTarget(jumpInstructionIndex, loopEnd);
            
            // Очищаем пулы временных переменных после каждой итерации цикла
            // Это предотвращает утечку адресов при сложных выражениях внутри цикла
            ResetTemporaryVariables();
        }

        public override void VisitIf(IfNode ifn)
        {
            // Вычисляем условие
            int condAddr = GenerateBoolExpression(ifn.Condition);

            // Инвертируем условие (если false, то прыгаем в else или в конец)
            int notCondAddr = AllocateBoolAddr();
            bc.EmitBinOp(Commands.bnot, notCondAddr, condAddr, 0);
            
            FreeBoolAddr(condAddr);

            int jumpToElseIndex = bc.CurrentInstructionCount;
            bc.EmitIIF(notCondAddr, 0); // Заглушка
            
            FreeBoolAddr(notCondAddr);

            // Генерируем ветку Then
            ifn.ThenStat.VisitP(this);

            if (ifn.ElseStat != null)
            {
                // Если есть Else, нужно перепрыгнуть его после выполнения Then
                int jumpToEndIndex = bc.CurrentInstructionCount;
                bc.EmitGoto(0); // Заглушка

                // Обновляем прыжок в Else
                bc.UpdateGotoTarget(jumpToElseIndex, bc.CurrentInstructionCount);

                // Генерируем ветку Else
                ifn.ElseStat.VisitP(this);

                // Обновляем прыжок в конец
                bc.UpdateGotoTarget(jumpToEndIndex, bc.CurrentInstructionCount);
            }
            else
            {
                // Если Else нет, просто обновляем прыжок в конец
                bc.UpdateGotoTarget(jumpToElseIndex, bc.CurrentInstructionCount);
            }
            
            // Очищаем пулы временных переменных после ветвления
            ResetTemporaryVariables();
        }

        public override void VisitProcCall(ProcCallNode procCall)
        {
            if (procCall.Name.Name == "print")
            {
                // Вычисляем аргумент
                var argType = CalcTypesHelper.GetPureType(procCall.Pars.Lst[0]);
                int argAddr = GenerateExpression(procCall.Pars.Lst[0], argType);
                
                if (argType == SemanticType.BigIntType)
                {
                    int resAddr = AllocateDoubleAddr(); // Заглушка для результата
                    // 2 - ID функции print BigInt
                    bc.EmitCallExt(2, argAddr, resAddr);
                    FreeBigIntAddr(argAddr);
                    FreeDoubleAddr(resAddr);
                }
                else
                {
                    // Если аргумент не double, конвертируем его
                    if (argType != SemanticType.DoubleType)
                    {
                        int convAddr = AllocateDoubleAddr();
                        bc.EmitI2R(convAddr, argAddr);
                        FreeIntAddr(argAddr);
                        argAddr = convAddr;
                    }

                    int resAddr = AllocateDoubleAddr(); // Заглушка для результата
                    // 1 - ID функции print
                    bc.EmitCallExt(1, argAddr, resAddr);
                    FreeDoubleAddr(argAddr);
                    FreeDoubleAddr(resAddr);
                }
            }
            else
            {
                throw new NotImplementedException($"Процедура {procCall.Name.Name} не поддерживается");
            }
        }

        public override void VisitStatementList(StatementListNode stl)
        {
            foreach (var stat in stl.Lst)
            {
                stat.VisitP(this);
                // Очищаем пулы временных переменных после каждого стейтмента
                ResetTemporaryVariables();
            }
        }

        // Метод для сброса временных переменных
        private void ResetTemporaryVariables()
        {




            
            nextIntAddr = numNamedIntVars;
            nextDoubleAddr = numNamedDoubleVars;
            nextBigIntAddr = numNamedBigIntVars;
            nextBoolAddr = numNamedBoolVars;
        }

        public override void VisitArrayAssign(ArrayAssignNode ass)
        {
            var varName = ass.Ident.Name;
            var arrayType = SymbolTable.Table[varName].Typ;
            var arraySize = SymbolTable.Table[varName].ArraySize;
            var baseAddr = GetVarAddress(varName, arrayType);

            int indexAddr = GenerateExpression(ass.Index, SemanticType.IntType);

            SemanticType elementType = SemanticType.IntType;
            Commands storeCommand = Commands.iastore;

            if (arrayType == SemanticType.DoubleArrayType) { elementType = SemanticType.DoubleType; storeCommand = Commands.rastore; }
            else if (arrayType == SemanticType.BigIntArrayType) { elementType = SemanticType.BigIntType; storeCommand = Commands.biastore; }
            else if (arrayType == SemanticType.BoolArrayType) { elementType = SemanticType.BoolType; storeCommand = Commands.bastore; }

            int valAddr = GenerateExpression(ass.Expr, elementType);

            bc.EmitArrayOp(storeCommand, baseAddr, indexAddr, valAddr, arraySize);

            FreeIntAddr(indexAddr);
            if (elementType == SemanticType.DoubleType) FreeDoubleAddr(valAddr);
            else if (elementType == SemanticType.BigIntType) FreeBigIntAddr(valAddr);
            else if (elementType == SemanticType.BoolType) FreeBoolAddr(valAddr);
            else FreeIntAddr(valAddr);
        }

        // Метод для инициализации памяти VM перед запуском
        public void AllocateVMMemory()
        {
            // Используем максимальное количество адресов, которое было достигнуто в процессе генерации
            VM.IMem = new int[Math.Max(1, maxIntAddr)];
            VM.RMem = new double[Math.Max(1, maxDoubleAddr)];
            VM.BIMem = new System.Numerics.BigInteger[Math.Max(1, maxBigIntAddr)];
            VM.BMem = new bool[Math.Max(1, maxBoolAddr)];
        }
    }
}

