using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;


namespace dinolang.interpreter
{
    public partial class Interpreter
    {
        public static dynamic? ProcessFunc(Function func, List<dynamic> vals, string name, string startline)
        {
            var lines = new List<string>(func.code);
            var p = func.parameters;
            List<Variable> FVs = new();
            if ((vals.Count != p.Count) && func.InfiniteP == false)
            {
                Console.WriteLine($"Function {name} expects {p.Count} argument(s) but got {vals.Count} argument(s) Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                Environment.Exit(1);
            }
            else if (func.InfiniteP == true)
            {
                var v = new List<dynamic>(vals);
                for (int i = 0; i < v.Count; i++)
                {
                    if (v[i] is string expression)
                    {
                        v[i] = GetValue(expression, startline);
                    }
                }
                vals = new List<dynamic> { v };
            }
            if (func.addcalllineasdebugline) Globals.dline = startline;
            var Nvs = new Dictionary<string, Variable>();
            var Nvsk = new List<string>();
            for (int i = 0; i < p.Count; i++)
            {
                dynamic value = vals[i];
                if (value is string expression) value = GetValue(expression, startline);
                if (Globals.Vars.ContainsKey(p[i]))
                {
                    if (Globals.Vars[p[i]].RO == true || p[i] == "TextBGColor" || p[i] == "DLine" || p[i] == "NL" || p[i] == "BLANK" || p[i] == "COMMA" || p[i] == "COLON" || p[i] == "SC")
                    {
                        Console.WriteLine($"Cannot name a parameter the same as a value, Line {startline} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    Nvs[p[i]] = Globals.Vars[p[i]];
                    Nvsk.Add(p[i]);
                    dinolang.interpreter.Globals.Vars[p[i]] = new Variable
                    {
                        value = value
                    };
                    if (dinolang.interpreter.Globals.Vars[p[i]].value is string) dinolang.interpreter.Globals.Vars[p[i]].type = "string";
                    else if (dinolang.interpreter.Globals.Vars[p[i]].value is decimal) dinolang.interpreter.Globals.Vars[p[i]].type = "num";
                    else if (dinolang.interpreter.Globals.Vars[p[i]].value is bool) dinolang.interpreter.Globals.Vars[p[i]].type = "bool";
                    else if (dinolang.interpreter.Globals.Vars[p[i]].value is null) dinolang.interpreter.Globals.Vars[p[i]].type = "null";
                    else if (dinolang.interpreter.Globals.Vars[p[i]].value is List<dynamic>) dinolang.interpreter.Globals.Vars[p[i]].type = "list";
                    else if (dinolang.interpreter.Globals.Vars[p[i]].value is Dictionary<dynamic, dynamic>) dinolang.interpreter.Globals.Vars[p[i]].type = "dictionary";
                    else if (dinolang.interpreter.Globals.Vars[p[i]].value is Struct) dinolang.interpreter.Globals.Vars[p[i]].type = dinolang.interpreter.Globals.Vars[p[i]].value.typename;
                    else
                    {
                        Console.WriteLine($"Unknown Dino Type Line {startline} Try Reporting Issue In https://github.com/ChristopherAliprantis/dinolang/issues");
                        Environment.Exit(1);
                    }
                }
                else
                {
                    dinolang.interpreter.Globals.Vars[p[i]] = new Variable
                    {
                        value = value
                    };
                    if (dinolang.interpreter.Globals.Vars[p[i]].value is string) dinolang.interpreter.Globals.Vars[p[i]].type = "string";
                    else if (dinolang.interpreter.Globals.Vars[p[i]].value is decimal) dinolang.interpreter.Globals.Vars[p[i]].type = "num";
                    else if (dinolang.interpreter.Globals.Vars[p[i]].value is bool) dinolang.interpreter.Globals.Vars[p[i]].type = "bool";
                    else if (dinolang.interpreter.Globals.Vars[p[i]].value is null) dinolang.interpreter.Globals.Vars[p[i]].type = "null";
                    else if (dinolang.interpreter.Globals.Vars[p[i]].value is List<dynamic>) dinolang.interpreter.Globals.Vars[p[i]].type = "list";
                    else if (dinolang.interpreter.Globals.Vars[p[i]].value is Dictionary<dynamic, dynamic>) dinolang.interpreter.Globals.Vars[p[i]].type = "dictionary";
                    else if (dinolang.interpreter.Globals.Vars[p[i]].value is Struct) dinolang.interpreter.Globals.Vars[p[i]].type = dinolang.interpreter.Globals.Vars[p[i]].value.typename;
                    else
                    {
                        Console.WriteLine($"Unknown Dino Type Line {startline} Try Reporting Issue In https://github.com/ChristopherAliprantis/dinolang/issues");
                        Environment.Exit(1);
                    }
                    FVs.Add(dinolang.interpreter.Globals.Vars[p[i]]);
                } 
            }
            bool POL = false;
            List<string> loopLines = new();
            dynamic times = 0.0m;
            string args = "";
            string cond = "";
            List<string> IfLines = new();
            bool IF = false;

            for (int i = 0; i < lines.Count; i++)
            {
                var line = lines[i];
                if (line.StartsWith("L:"))
                {
                    lines[i] = AfterChar(lines[i], "L:");
                    Globals.dline = lines[i];
                    line = lines[i];
                }
                if (!(line.StartsWith("return(") && line.EndsWith(");")) && !func.command && i == lines.Count - 1)
                {
                    Console.WriteLine($"Function {name} does not return anything by the last line of the function, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                if (line.StartsWith("#loop"))
                {
                    if (AfterChar(line, "#loop") != ";")
                    {
                        args = AfterChar(BeforeChar(line, ");"), "#loop(");
                        try
                        {
                            times = GetValue(args, line);
                            if (times is not bool)
                            {
                                if (times is not decimal)
                                {
                                    Console.WriteLine($"Invalid Loop declaration, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                                }
                                if (times % 1 == 0)
                                {
                                    if (times < 0)
                                    {
                                        Console.WriteLine($"Invalid Loop declaration, the count is negative, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                                        Environment.Exit(1);
                                    }
                                    if ((decimal)times > UInt64.MaxValue)
                                    {
                                        Console.WriteLine($"Invalid Loop declaration, the count exceeds the maximum value a count can have, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                                        Environment.Exit(1);
                                    }
                                }
                                else
                                {
                                    Console.WriteLine($"Invalid Loop declaration, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                                    Environment.Exit(1);
                                }
                            }
                        }
                        catch
                        {
                            Console.WriteLine($"Invalid Loop declaration, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }
                        POL = true;
                    }
                    else
                    {
                        Console.WriteLine($"Invalid Loop declaration, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                }
                else if (line == "#endloop;")
                {
                    if (POL == false)
                    {
                        Console.WriteLine($"No loop in making, Line {line} Try going on  https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    if (times is not bool)
                    {
                        times = Convert.ToDecimal(times);
                        for (ulong l = 0; l < Convert.ToUInt64((decimal)times); l++)
                        {
                            (int, dynamic?) st = ProcessLoop(loopLines, true);
                            if (st.Item2 is System.ValueTuple<char, char>)
                            {

                            }
                            else
                            {
                                return st.Item2;
                            }
                            if (st.Item1 == 0) break;
                        }
                    }
                    else
                    {
                        while (true)
                        {
                            if ((bool)GetValue(args, line))
                            {
                                (int, dynamic?) st = ProcessLoop(loopLines, true);
                                if (st.Item2 is System.ValueTuple<char, char>)
                                {
                                    
                                }
                                else
                                {
                                    return st.Item2;
                                }
                                if (st.Item1 == 0) break;
                            }
                            else break;
                        }
                    }
                    POL = false;
                    times = 0;
                    loopLines.Clear();
                }
                else if (POL == true) loopLines.Add(line);
                else if (line.StartsWith("#if"))
                {
                    cond = AfterChar(BeforeChar(line, ");"), "#if(");
                    IF = true;
                }
                else if (line == "#endif;")
                {
                    if (IF == false)
                    {
                        Console.WriteLine($"No if statement in making, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    IF = false;
                    bool COND = false;
                    try
                    {
                        COND = (bool)GetValue(cond, line);
                    }
                    catch
                    {
                        Console.WriteLine($"Invalid Condition {cond} {cond}, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    dynamic? thing = (7, 7);

                    if (COND == true) 
                    { 
                        thing = ProcessIf(IfLines, true, false); 
                    }
                    if (thing is System.ValueTuple<int, int>)
                    {
                        
                    }
                    else
                    {
                        if (func.command == true)
                        {
                            Console.WriteLine($"Command functions cannot return anything Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }
                        RestoreDI(Nvsk, Nvs);
                        return thing;
                    }
                    IfLines.Clear();
                }
                else if (IF) IfLines.Add(line);
                else if (line.StartsWith("return(") && line.EndsWith(");"))
                {
                    if (func.command == true)
                    {
                        Console.WriteLine($"Command functions cannot return anything Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    string arg = BeforeChar(AfterChar(line, '('), ");");
                    var th = GetValue(arg, line);
                    RestoreDI(Nvsk, Nvs);

                    return th;
                }
                else if (line == "ve;")
                {
                    return null;
                }
                else if (line.StartsWith("Exit(") && line.EndsWith(");"))
                {
                    string arg = line.Substring(5, line.Length - 7);
                    int code = 0;
                    try
                    {
                        code = Convert.ToInt32(GetValue(arg, line));

                    }
                    catch
                    {
                        Console.WriteLine($"Expected a num, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    Environment.Exit(code);
                }
                else if (line.StartsWith("clr(") && line.EndsWith(");"))
                {
                    Console.Clear();
                }
                else if (line.StartsWith("RemoveDKey(") && line.EndsWith(");"))
                {
                    string arg = line.Substring(12, line.Length - 14);
                    string[] ARGS = arg.Split(',');
                    if (ARGS.Length != 2)
                    {
                        Console.WriteLine($"Expected 2 parameters, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    Dictionary<string, dynamic> dict = GetValue(ARGS[0], line);
                    dynamic key = GetValue(ARGS[1], line);
                    dict.Remove(key);
                }
                else if (line.StartsWith("SetDKey(") && line.EndsWith(");"))
                {
                    string arg = line.Substring(0, line.Length - 2);
                    arg = AfterChar(arg, "SetDKey(");
                    string[] argSS = arg.Split(',');
                    if (argSS.Length != 3)
                    {
                        Console.WriteLine($"Expected 3 parameters, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    Dictionary<string, dynamic> dict = GetValue(argSS[0], line);
                    dynamic key = GetValue(argSS[1], line);
                    string value = GetValue(argSS[2], line);
                    dict[key] = value;
                }
                else if (line.StartsWith("printnnl(") && line.EndsWith(");"))
                {
                    string arg = line.Substring(0, line.Length - 2);
                    arg = AfterChar(arg, "printnnl(");

                    dynamic result = GetValue(arg, line);
                    if (result is Struct)
                    {
                        bool f = false;
                        foreach (var bind in Globals.TSsBinds)
                        {
                            if (bind.Item2 == ((Struct)result).typename)
                            {
                                f = true;
                                result = ProcessFunc(Globals.Funcs[bind.Item1], new List<dynamic> { result }, $"{bind.Item1}({string.Join(", ", Globals.Funcs[bind.Item1].parameters)})", line);
                            }
                        }
                        if (f == false)
                        {
                            Console.WriteLine($"Cannot convert this struct to string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }
                    }
                    if (result is Dictionary<dynamic, dynamic>)
                    {
                        Console.WriteLine($"Cannot convert dictionary to string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    if (result is bool) result = result.ToString().ToUpper();
                    else if (result is List<dynamic>)
                    {
                        result = string.Join(", ", ((List<dynamic>)result).Select(x =>
                            x is bool ? x.ToString().ToUpper() : (x?.ToString() ?? "NULL")
                        ));

                    }
                    else result = result?.ToString() ?? "NULL";
                    if (Globals.TEXTbackgroundcolor == null) Console.Write(result);
                    if (Globals.TEXTbackgroundcolor != null) Console.Write($"\x1b[48;2;{Globals.TEXTbackgroundcolor[0]};{Globals.TEXTbackgroundcolor[1]};{Globals.TEXTbackgroundcolor[2]}m{result}\x1b[0m");


                }
                else if (line.StartsWith("print(") && line.EndsWith(");"))
                {
                    string arg = line.Substring(0, line.Length - 2);
                    arg = AfterChar(arg, "print(");
                    dynamic result = GetValue(arg, line);
                    if (result is Struct)
                    {
                        bool f = false;
                        foreach (var bind in Globals.TSsBinds)
                        {
                            if (bind.Item2 == ((Struct)result).typename)
                            {
                                f = true;
                                result = ProcessFunc(Globals.Funcs[bind.Item1], new List<dynamic> { result }, $"{bind.Item1}({string.Join(", ", Globals.Funcs[bind.Item1].parameters)})", line);
                            }
                        }
                        if (f == false)
                        {
                            Console.WriteLine($"Cannot convert this struct to string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }
                    }
                    if (result is Dictionary<dynamic, dynamic>)
                    {
                        Console.WriteLine($"Cannot convert dictionary to string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    if (result is bool) result = result.ToString().ToUpper();
                    else if (result is List<dynamic>)
                    {
                        result = string.Join(", ", ((List<dynamic>)result).Select(x =>
                            x is bool ? x.ToString().ToUpper() : (x?.ToString() ?? "NULL")
                        ));

                    }
                    else result = result?.ToString() ?? "NULL";
                    if (Globals.TEXTbackgroundcolor == null) Console.WriteLine(result);
                    if (Globals.TEXTbackgroundcolor != null) Console.WriteLine($"\x1b[48;2;{Globals.TEXTbackgroundcolor[0]};{Globals.TEXTbackgroundcolor[1]};{Globals.TEXTbackgroundcolor[2]}m{result}\x1b[0m");
                }
                else if (line.StartsWith("Run(") && line.EndsWith(");"))
                {
                    string arg = line.Substring(4, line.Length - 6);
                    try
                    {
                        arg = GetValue(arg, line);
                        if (arg == null)
                        {
                            Console.WriteLine($"Expected a string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }
                    }
                    catch
                    {
                        Console.WriteLine($"Expected a string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    List<string> l = dinolang.GetCode.ToReadableLines(arg);
                    Interpret(l);

                }
                else if (line.StartsWith("DeleteVar(") && line.EndsWith(");"))
                {
                    string varName = BeforeChar(AfterChar(line, "DeleteVar("), ");");
                    varName = GetValue(varName, line);
                    if (Globals.Vars.ContainsKey(varName))
                    {
                        Globals.Vars.Remove(varName);
                    }
                    else
                    {
                        Console.WriteLine($"Variable {varName} not found, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                }
                else if (line.StartsWith("printnnlC(") && line.EndsWith(");"))
                {
                    string arg = line.Substring(0, line.Length - 2);
                    arg = AfterChar(arg, "printnnlC(");
                    string[] argSS = arg.Split(',');
                    dynamic result = GetValue(argSS[0], line);
                    byte[] color = new byte[3];
                    for (int I = 1; I < argSS.Length; I++)
                    {
                        try
                        {
                            color[I - 1] = Convert.ToByte(GetValue(argSS[I], line));
                        }
                        catch
                        {
                            Console.WriteLine($"Expected positive num that is an integer and within the limits of 0-255, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }
                    }
                    if (result is Struct)
                    {
                        bool f = false;
                        foreach (var bind in Globals.TSsBinds)
                        {
                            if (bind.Item2 == ((Struct)result).typename)
                            {
                                f = true;
                                result = ProcessFunc(Globals.Funcs[bind.Item1], new List<dynamic> { result }, $"{bind.Item1}({string.Join(", ", Globals.Funcs[bind.Item1].parameters)})", line);
                            }
                        }
                        if (f == false)
                        {
                            Console.WriteLine($"Cannot convert this struct to string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }
                    }
                    if (result is Dictionary<dynamic, dynamic>)
                    {
                        Console.WriteLine($"Cannot convert dictionary to string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    if (result is bool) result = result.ToString().ToUpper();
                    else if (result is List<dynamic>)
                    {
                        result = string.Join(", ", ((List<dynamic>)result).Select(x =>
                            x is bool ? x.ToString().ToUpper() : (x?.ToString() ?? "NULL")
                        ));

                    }
                    else result = result?.ToString() ?? "NULL";
                    if (Globals.TEXTbackgroundcolor == null) Console.Write($"\x1b[38;2;{color[0]};{color[1]};{color[2]}m{result}\x1b[0m");
                    else Console.Write($"\x1b[38;2;{color[0]};{color[1]};{color[2]};48;2;{Globals.TEXTbackgroundcolor[0]};{Globals.TEXTbackgroundcolor[1]};{Globals.TEXTbackgroundcolor[2]}m{result}\x1b[0m");

                }
                else if (line.StartsWith("printC(") && line.EndsWith(");"))
                {
                    string arg = line.Substring(0, line.Length - 2);
                    arg = AfterChar(arg, "printC(");
                    string[] argSS = arg.Split(',');
                    dynamic result = GetValue(argSS[0], line);
                    byte[] color = new byte[3];
                    for (int I = 1; I < argSS.Length; I++)
                    {
                        try
                        {
                            color[I - 1] = Convert.ToByte(GetValue(argSS[I], line));
                        }
                        catch
                        {
                            Console.WriteLine($"Expected positive num that is an integer and within the limits of 0-255, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }
                    }
                    if (result is Struct)
                    {
                        bool f = false;
                        foreach (var bind in Globals.TSsBinds)
                        {
                            if (bind.Item2 == ((Struct)result).typename)
                            {
                                f = true;
                                result = ProcessFunc(Globals.Funcs[bind.Item1], new List<dynamic> { result }, $"{bind.Item1}({string.Join(", ", Globals.Funcs[bind.Item1].parameters)})", line);
                            }
                        }
                        if (f == false)
                        {
                            Console.WriteLine($"Cannot convert this struct to string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }
                    }
                    if (result is Dictionary<dynamic, dynamic>)
                    {
                        Console.WriteLine($"Cannot convert dictionary to string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    if (result is bool) result = result.ToString().ToUpper();
                    else if (result is List<dynamic>)
                    {
                        result = string.Join(", ", ((List<dynamic>)result).Select(x =>
                            x is bool ? x.ToString().ToUpper() : (x?.ToString() ?? "NULL")
                        ));

                    }
                    else result = result?.ToString() ?? "NULL";
                    if (Globals.TEXTbackgroundcolor == null)  Console.WriteLine($"\x1b[38;2;{color[0]};{color[1]};{color[2]}m{result}\x1b[0m");
                    else Console.WriteLine($"\x1b[38;2;{color[0]};{color[1]};{color[2]};48;2;{Globals.TEXTbackgroundcolor[0]};{Globals.TEXTbackgroundcolor[1]};{Globals.TEXTbackgroundcolor[2]}m{result}\x1b[0m");
                }
                else if (line.StartsWith("setBGColor(") && line.EndsWith(");"))
                {
                    string arg = line.Substring(0, line.Length - 2);
                    arg = AfterChar(arg, "setBGColor(");
                    string[] argSS = arg.Split(',');
                    if (argSS.Length != 3)
                    {
                        Console.WriteLine($"Expected 3 parameters, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    int[] color = new int[3];

                    for (int I = 0; I < argSS.Length; I++)
                    {
                        try
                        {
                            color[I] = Convert.ToInt32(GetValue(argSS[I], line));
                            if (!(color[I] > 255 && color[I] > -2))
                            {
                                Console.WriteLine($"Expected positive num that is an integer and within the limits of 0-255 or just -1, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                                Environment.Exit(1);
                            }
                        }
                        catch
                        {
                            Console.WriteLine($"Expected positive num that is an integer and within the limits of 0-255 or just -1, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }
                    }
                    if (color is [-1, -1, -1]) Globals.TEXTbackgroundcolor = null;
                    else if (Array.Exists(color, x => x < 0))
                    {
                        Console.WriteLine($"Expected positive num that is an integer and within the limits of 0-255 or just -1, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    else Globals.TEXTbackgroundcolor = (int[])(Array)color;
                }
                else if (line.StartsWith("WriteToFile(") && line.EndsWith(");"))
                {
                    string arg = line.Substring(12, line.Length - 14);
                    string[] ARGS = arg.Split(',');
                    int h = 0;
                    if (ARGS.Length != 2)
                    {
                        Console.WriteLine($"Expected 2 parameters, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    foreach (string a in ARGS)
                    {
                        try
                        {
                            ARGS[h] = GetValue(a, line);
                        }
                        catch
                        {
                            Console.WriteLine($"Expected string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }
                        h++;
                    }
                    if (File.Exists(ARGS[0]))
                    {
                        File.WriteAllText(ARGS[0], ARGS[1]);
                    }
                    else
                    {
                        Console.WriteLine($"File {ARGS[0]} not found, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                }
                else if (line.StartsWith("CreateFile(") && line.EndsWith(");"))
                {
                    string arg = line.Substring(11, line.Length - 13);
                    string[] ARGS = arg.Split(',');
                    if (ARGS.Length != 2)
                    {
                        Console.WriteLine($"Expected 2 parameters, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    dynamic[] VALS = new dynamic[2];
                    for (int a = 0; a < 2; a++)
                    {
                        VALS[a] = GetValue(ARGS[a], line);
                        if (VALS[a] is not string)
                        {
                            Console.WriteLine($"Expected string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }
                    }
                    string[] valS = System.Linq.Enumerable.Cast<string>(VALS).ToArray();
                    if (Directory.Exists(valS[0]))
                    {
                        string fullpath = Path.Combine(valS[0], valS[1]);
                        File.WriteAllText(fullpath, "");
                    }
                    else
                    {
                        Console.WriteLine($"Directory {valS[0]} not found, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                }
                else if (line.StartsWith("CreateFolder(") && line.EndsWith(");"))
                {
                    string arg = line.Substring(13, line.Length - 15);
                    string[] ARGS = arg.Split(',');
                    if (ARGS.Length != 2)
                    {
                        Console.WriteLine($"Expected 2 parameters, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    dynamic[] VALS = new dynamic[2];
                    for (int a = 0; a < 2; a++)
                    {
                        VALS[a] = GetValue(ARGS[a], line);
                        if (VALS[a] is not string)
                        {
                            Console.WriteLine($"Expected string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }
                    }
                    string[] valS = System.Linq.Enumerable.Cast<string>(VALS).ToArray();
                    if (Directory.Exists(valS[0]))
                    {
                        string fullpath = Path.Combine(valS[0], valS[1]);
                        Directory.CreateDirectory(fullpath);
                    }
                    else
                    {
                        Console.WriteLine($"Directory {valS[0]} not found, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                }
                else if (line.StartsWith("DeleteItem(") && line.EndsWith(");"))
                {
                    string arg = line.Substring(11, line.Length - 13);
                    try
                    {
                        arg = GetValue(arg, line);
                    }
                    catch
                    {
                        Console.WriteLine($"Expected a string as the path, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    if (Directory.Exists(arg))
                    {
                        Directory.Delete(arg, true);
                    }
                    else if (File.Exists(arg))
                    {
                        File.Delete(arg);
                    }
                    else
                    {
                        Console.WriteLine($"Item not found: {arg}, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                }
                else if (line.StartsWith("wait(") && line.EndsWith(");"))
                {
                    string arg = line.Substring(5, line.Length - 7);
                    decimal delay = 0.0m;
                    try
                    {
                        delay = (decimal)GetValue(arg, line);
                    }
                    catch
                    {
                        Console.WriteLine($"Expected num, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    System.Threading.Thread.Sleep(TimeSpan.FromSeconds((double)delay));
                }
                else if (line.StartsWith("PowershellCall(") && line.EndsWith(");"))
                {
                    var arg = line.Substring(15, line.Length - 17);
                    dynamic arg2 = GetValue(arg, line);
                    if (arg2 is not string)
                    {
                        Console.WriteLine($"Expected String, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(0);
                    }
                    var startInfo = new ProcessStartInfo
                    {
                        FileName = "powershell.exe",
                        Arguments = $"-ExecutionPolicy Bypass -Command \"{arg2}\"",
                        RedirectStandardOutput = true,
                        UseShellExecute = false,
                        RedirectStandardError = true,
                        CreateNoWindow = true
                    };

                    using (var process = Process.Start(startInfo))
                    {
                        string output = process.StandardOutput.ReadToEnd();
                        string errors = process.StandardError.ReadToEnd();

                        process.WaitForExit();

                        if (!string.IsNullOrEmpty(output)) Console.WriteLine(output);
                        if (!string.IsNullOrEmpty(errors)) Console.WriteLine(errors);
                    }
                }
                else if (line.StartsWith("RemoveAtLIndex(") && line.EndsWith(")"))
                {
                    string[] VALS = line.Substring(15, line.Length - 16).Split(',');
                    if (VALS.Length != 2)
                    {
                        Console.WriteLine($"Need 2 parameters to remove list item, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    var list = GetValue(VALS[0], line);
                    var index = GetValue(VALS[1], line);
                    if (index >= list.Count || index < 0)
                    {
                        Console.WriteLine($"Out of range, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    if (list is List<dynamic> || index is int)
                    {
                        ((List<dynamic>)list).RemoveAt((int)index);
                    }
                    else
                    {
                        Console.WriteLine($"Invalid Value(s) {VALS[0]} or {VALS[1]}, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                }
                else if (line.StartsWith("addtolist(") && line.EndsWith(")"))
                {
                    string[] VALS = line.Substring(10, line.Length - 11).Split(',');
                    if (VALS.Length != 2)
                    {
                        Console.WriteLine($"Need 2 parameters to add to list, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    var list = GetValue(VALS[0], line);
                    var item = GetValue(VALS[1], line);
                    if (list is List<dynamic>)
                    {
                        ((List<dynamic>)list).Add(item);
                    }
                    else
                    {
                        Console.WriteLine($"Invalid Value {VALS[0]}, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                }
                else if ((line.Contains('=')) && (BeforeChar(line, '=').Length > 0) && (AfterChar(line, '=').Length > 1))
                {
                    bool value = false;
                    var b = BeforeChar(line, '=');
                    var a = BeforeChar(AfterChar(line, $"{b}="), ';');
                    if (a.StartsWith("(R!)"))
                    {
                        a = a.Substring(4);
                        value = true;
                    }
                    if (Globals.Vars.ContainsKey(b) && Globals.Vars[b].RO == true)
                    {
                        Console.WriteLine($"Invalid Value {b}, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    if (b == "TextBGColor" || b == "DLine" || b == "NL" || b == "BLANK" || b == "COMMA" || b == "COLON" || b == "SC")
                    {
                        Console.WriteLine($"Invalid Value {b}, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    var v = GetValue(a, line);
                    if (v is List<dynamic>)
                    {
                        v = new List<dynamic>(v);
                    }
                    else if (v is Dictionary<dynamic, dynamic>)
                    {
                        v = new Dictionary<dynamic, dynamic>(v);
                    }
                    else if (v is Struct)
                    {
                        v = Struct.CopyStruct(v, b);
                    }
                    dinolang.interpreter.Globals.Vars[b] = new Variable
                    {
                        value = v,
                        name = b,
                        RO = value
                    };
                    if (dinolang.interpreter.Globals.Vars[b].value is string) dinolang.interpreter.Globals.Vars[b].type = "string";
                    else if (dinolang.interpreter.Globals.Vars[b].value is decimal) dinolang.interpreter.Globals.Vars[b].type = "num";
                    else if (dinolang.interpreter.Globals.Vars[b].value is bool) dinolang.interpreter.Globals.Vars[b].type = "bool";
                    else if (dinolang.interpreter.Globals.Vars[b].value is null) dinolang.interpreter.Globals.Vars[b].type = "null";
                    else if (dinolang.interpreter.Globals.Vars[b].value is List<dynamic>) dinolang.interpreter.Globals.Vars[b].type = "list";
                    else if (dinolang.interpreter.Globals.Vars[b].value is Dictionary<dynamic, dynamic>) dinolang.interpreter.Globals.Vars[b].type = "dictionary";
                    else if (dinolang.interpreter.Globals.Vars[b].value is Struct) dinolang.interpreter.Globals.Vars[b].type = dinolang.interpreter.Globals.Vars[b].value.typename;
                    else
                    {
                        Console.WriteLine($"Unknown Dino Type Line {line} Try Reporting Issue In https://github.com/ChristopherAliprantis/dinolang/issues");
                        Environment.Exit(1);
                    }
                    if (!Globals.Vars.ContainsKey(b)) FVs.Add(dinolang.interpreter.Globals.Vars[b]);
                }
                else if (line.Contains("(") && line.EndsWith(");"))
                {
                    var val = BeforeChar(line, ';');
                    string fname = BeforeChar(val, '(');
                    if (Globals.Funcs.ContainsKey(fname))
                    {
                        string inside = BeforeChar(AfterChar(val, $"{fname}("), ')');

                        List<dynamic> argsS = new List<dynamic>(0);

                        if (inside != "")
                        {
                            if (!string.IsNullOrWhiteSpace(inside))
                            {
                                string[] split = inside.Split(',');

                                foreach (var s in split)
                                {
                                    argsS.Add(s);
                                }
                            }
                        }
                        
                        ProcessFunc(Globals.Funcs[fname], argsS, $"{fname}({string.Join(", ", Globals.Funcs[fname].parameters)})", line);
                    }
                    else
                    {
                        GetValue(val, line);
                    }
                }
                else
                {
                    Console.WriteLine($"Invalid Code, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
            }
            RestoreDI(Nvsk, Nvs);
            foreach (var v in FVs)
            {
                Globals.Vars.Remove(v.name);
            }
            FVs.Clear(); 

            return null;
        }

        public static void RestoreDI(List<string> it, Dictionary<string, Variable> from)
        {
            for (int i = 0; i < it.Count; i++)
            {
                Globals.Vars[it[i]] = from[it[i]];
            }
        }
    }
}
