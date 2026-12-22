using CommandLine;
using System.Collections;
using System.Diagnostics;
using System.Text.Json;

namespace dinolang.interpreter
{
    public partial class Interpreter
    {
        public static void Interpret(List<string> lines)
        {
            List<string> newlines = new();

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("//") || line == ";") continue;

                newlines.Add(line);
            }
            lines = newlines;
            foreach (string l in lines)
            {
                if (!l.EndsWith(";"))
                {
                    Console.WriteLine($"Expected semicolon, Line {l} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
            }
            bool mf = false;
            List<string> mfl = new();
            List<string> mfp = new List<string>(0);
            string? name = "";
            bool POL = false;
            List<string> loopLines = new();
            dynamic times = 0.0m;
            string args = "";
            string cond = "";
            List<string> IfLines = new();
            bool IF = false;
            bool c = false;
            bool d = false;
            bool t = false;
            bool Ii = false;
            bool ms = false;
            StructBlueprint? sb = null;

            for (int i = 0; i < lines.Count; i++)
            {
                var line = lines[i];
                if (line.StartsWith("L:"))
                {
                    lines[i] = AfterChar(lines[i], "L:");
                    Globals.dline = lines[i];
                    line = lines[i];
                }
                if (line.StartsWith("#struct"))
                {
                    string n = AfterChar(line, "#struct");
                    n = BeforeChar(n, ';').Trim();
                    ms = true;
                    sb = new StructBlueprint
                    {
                        name = n,
                        fields = new List<string>(0)
                    };
                }
                else if (line == "#endstruct;")
                {
                    if (ms == false)
                    {
                        Console.WriteLine($"No struct in making, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    dinolang.interpreter.Globals.Structs[sb?.name] = sb.Value;
                    Globals.lateststruct = sb.Value.name;
                    ms = false;
                    sb = null;
                }
                else if (ms == true)
                {
                    sb.Value.fields.Add(BeforeChar(line, ';').Trim());
                }
                else if (line.StartsWith("#func"))
                {
                    if (mf == true)
                    {
                        Console.WriteLine($"Cannot declare a function in a function, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    mf = true;
                    name = BeforeChar(line.Substring(5), '(');
                    string Ps = AfterChar(line, "#func" + name);
                    Ps = BeforeChar(Ps, ';');
                    string[] validEndings = {
                        "tdai", "tdia", "tadi", "taid", "tida", "tiad",
                        "dtai", "dtia", "dati", "dait", "dita", "diat",
                        "atdi", "atid", "adti", "adit", "aitd", "aidt",
                        "itda", "itad", "idta", "idat", "iatd", "iadt",
                        "tda", "tdi", "tad", "tai", "tid", "tia",
                        "dta", "dti", "dat", "dai", "dit", "dia",
                        "atd", "ati", "adt", "adi", "ait", "aid",
                        "itd", "ita", "idt", "ida", "iat", "iad",
                        "td", "ta", "ti", "dt", "da", "di",
                        "at", "ad", "ai", "it", "id", "ia",
                        "t", "d", "a", "i"
                    };

                    if (Ps.StartsWith('('))
                    {
                        string? suffix = validEndings.FirstOrDefault(e =>
                                Ps.EndsWith($"){e}", StringComparison.OrdinalIgnoreCase));
                        if (suffix != null && suffix.Length > 0)
                        {
                            suffix = suffix.ToLower();
                            t = suffix.Contains("t");
                            c = suffix.Contains("a");
                            d = suffix.Contains("d");
                            Ii = suffix.Contains("i");
                        }
                        else if (Ps.EndsWith(')'))
                        {
                            c = false;
                            d = false;
                            t = false;
                            Ii = false;
                        }
                        else
                        {
                            Console.WriteLine($"Invalid Function declaration, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }
                        int suffixLength = suffix?.Length ?? 0;
                        string parameters = Ps.Substring(1, Ps.Length - suffixLength - 2);
                        mfp = parameters.Length == 0 ? new List<string>() : parameters.Split(',').ToList();
                    }
                    
                }
                else if (line == "#endfunc;")
                {
                    if (mf == false)
                    {
                        Console.WriteLine($"No function in making, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    dinolang.interpreter.Globals.Funcs[name] = new Function
                    {
                        parameters = new List<string>(mfp),
                        code = new List<string>(mfl),
                        command = c,
                        addcalllineasdebugline = d,
                        t = t,
                        InfiniteP = Ii
                    };
                    //Console.WriteLine($"Function {name} created");
                    if (dinolang.interpreter.Globals.Funcs[name].t)
                    {
                        if (dinolang.interpreter.Globals.Funcs[name].parameters.Count != 1)
                        {
                            Console.WriteLine($"Function cannot have 0 or more than 1 parameters if it will be called when structure type is in ToString(type);, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }
                        if (dinolang.interpreter.Globals.Funcs[name].command)
                        {
                            Console.WriteLine($"Function that will be called if the latest structure type made as of now is in ToString(type); cannot be a command function because they do not return anything, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }

                        Globals.TSsBinds.Add((name, Globals.lateststruct));
                    }
                    if (dinolang.interpreter.Globals.Funcs[name].InfiniteP)
                    {
                        if (dinolang.interpreter.Globals.Funcs[name].parameters.Count != 1)
                        {
                            Console.WriteLine($"Function with \"i\" flag can only have 1 parameter(in declaration), Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }
                        if (dinolang.interpreter.Globals.Funcs[name].t)
                        {
                            Console.WriteLine($"Function with \"i\" flag cannot have \"t\" flag at the same time, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }
                    }
                    mf = false;
                    mfl.Clear();
                    mfp.Clear();
                    name = "";
                    c = false;
                    d = false;
                    t = false;
                }
                else if (mf)
                {
                    mfl.Add(line);
                    continue;
                }
                else if (line.StartsWith("#loop"))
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
                            int st = ProcessLoop(loopLines, false).Item1;
                            if (st == 0) break;
                        }
                    }
                    else
                    {
                        while (true)
                        {
                            if ((bool)GetValue(args, line))
                            {
                                int st = ProcessLoop(loopLines, false).Item1;
                                if (st == 0) break;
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
                        Console.WriteLine($"Invalid Condition {cond}, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    if (COND == true) ProcessIf(IfLines, false, false);
                    IfLines.Clear();
                }
                else if (IF) IfLines.Add(line);
                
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
                    string[] vals = System.Linq.Enumerable.Cast<string>(VALS).ToArray();
                    if (Directory.Exists(vals[0]))
                    {
                        string fullpath = Path.Combine(vals[0], vals[1]);
                        File.WriteAllText(fullpath, "");
                    }
                    else
                    {
                        Console.WriteLine($"Directory {vals[0]} not found, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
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
                    string[] vals = System.Linq.Enumerable.Cast<string>(VALS).ToArray();
                    if (Directory.Exists(vals[0]))
                    {
                        string fullpath = Path.Combine(vals[0], vals[1]);
                        Directory.CreateDirectory(fullpath);
                    }
                    else
                    {
                        Console.WriteLine($"Directory {vals[0]} not found, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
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

                    Dictionary<dynamic, dynamic> dict = GetValue(ARGS[0], line);
                    dynamic key = GetValue(ARGS[1], line);
                    dict.Remove(key);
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
                else if (line.StartsWith("clr(") && line.EndsWith(");"))
                {
                    Console.Clear();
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
                                result =  ProcessFunc(Globals.Funcs[bind.Item1], new List<dynamic> { result }, $"{bind.Item1}({string.Join(", ", Globals.Funcs[bind.Item1].parameters)})", line);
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
                    if (Globals.TEXTbackgroundcolor == null) Console.WriteLine($"\x1b[38;2;{color[0]};{color[1]};{color[2]}m{result}\x1b[0m");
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
                    Dictionary<dynamic, dynamic> dict = GetValue(argSS[0], line);
                    dynamic key = GetValue(argSS[1], line);
                    string value = GetValue(argSS[2], line);
                    dict[key] = value;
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
                    if  (Globals.Vars.ContainsKey(b) && Globals.Vars[b].RO == true)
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
        }




        public static dynamic? GetValue(string val, string line)
        { 
            //Console.WriteLine($"[{val}] Length={val.Length}");
            if (string.IsNullOrWhiteSpace(val))
            {
                val = "::";
            }
            decimal? value1;
            try
            {
                value1 = decimal.Parse(val);
                return value1;
            }
            catch { }
            if (val == "TextBGColor")  
            {
                List<dynamic> bg = ((IEnumerable)Globals.TEXTbackgroundcolor).Cast<dynamic>().ToList();
                return bg;
            }

            if (val == "false") return false;
            if (val == "true") return true;
            if (val == "null") return null;
            if (val == "BLANK") return "";
            if (val == "COMMA") return ",";
            if (val == "DLine") return Globals.dline;
            string? value2;
            if (val.StartsWith(':') && val.EndsWith(':'))
            {
                value2 = val.Substring(1, val.Length - 2);
                return value2;
            }
            if (val.StartsWith("{") && val.EndsWith("}"))
            {
                string content = val.Substring(1, val.Length - 2);
                string[] valss = content.Split(',');
                dynamic[] VALSS = new dynamic[valss.Length];
                int i = 0;
                foreach (string v in valss)
                {
                    VALSS[i] = GetValue(v, line);
                    i++;
                }
                return VALSS.ToList();
            }
            if (val == "NL") return Environment.NewLine;
            if (val == "COLON")
            {
                return ":";
            }
            if (val == "SC") return ";";


            if (dinolang.interpreter.Globals.Vars.ContainsKey(val))
            {
                return dinolang.interpreter.Globals.Vars[val].value;
            }

            if (val.StartsWith("NewStruct(") && val.EndsWith(")"))
            {
                string arg = val.Substring(10, val.Length - 11);
                arg = GetValue(arg, line);
                if (Globals.Structs.ContainsKey(arg))
                {
                    string IName = BeforeChar(line, '=').Trim();
                    var s = new Struct(Globals.Structs[arg], line);
                    s.InitInstance(IName, line);
                    //Console.WriteLine(s);
                    return s;
                }
                else
                {
                    Console.WriteLine($"Struct {arg} not found, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
            }
            if (val.StartsWith("Dlen") && val.EndsWith(")"))
            {
                string arg = val.Substring(4, val.Length - 5);
                Dictionary<dynamic, dynamic> dict = GetValue(arg, line);
                return (decimal)dict.Count;
            }
            if (val.StartsWith("AtDIndex(") && val.EndsWith(")"))
            {
                string args = val.Substring(10, val.Length - 11);
                string[] argSS = args.Split(',');
                if (argSS.Length != 2)
                {
                    Console.WriteLine($"Expected 2 parameters, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                Dictionary<dynamic, dynamic> dict = GetValue(argSS[0], line);
                decimal index = GetValue(argSS[1], line);
                var valueList = dict.Values.ToList();
                return valueList[(int)index];
            }
            string fname = BeforeChar(val, '(');
            if (Globals.Funcs.ContainsKey(fname))
            {
                if (Globals.Funcs[fname].command == true)
                {
                    Console.WriteLine($"Invalid Value {val}, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                string inside = BeforeChar(AfterChar(val, $"{fname}("), ')');

                List<dynamic> args = new List<dynamic>(0);

                if (inside != "")
                {
                    if (!string.IsNullOrWhiteSpace(inside))
                    {
                        string[] split = inside.Split(',');

                        foreach (var s in split)
                        {
                            args.Add(s);
                        }
                    }
                }
                return ProcessFunc(Globals.Funcs[fname], args, $"{fname}({string.Join(", ", Globals.Funcs[fname].parameters)})", line);
            }
            if (val.StartsWith("GetDKey(") && val.EndsWith(");"))
            {
                string arg = val.Substring(0, val.Length - 2);
                arg = AfterChar(arg, "GetDKey(");
                string[] argSS = arg.Split(',');
                if (argSS.Length != 2)
                {
                    Console.WriteLine($"Expected 2 parameters, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                Dictionary<string, dynamic> dict = GetValue(argSS[0], line);
                dynamic key = GetValue(argSS[1], line);
                if (!dict.ContainsKey(key))
                {
                    Console.WriteLine($"Key not found: {key}, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                return dict[key];
            }
            if (val.StartsWith("MakeDictionary(") && val.EndsWith(")"))
            {
                string arg = val.Substring(15, val.Length - 16);
                return new Dictionary<dynamic, dynamic>();
            }
            if (val.StartsWith("Replace(") && val.EndsWith(")"))
            {
                string arg = val.Substring(8, val.Length - 9);
                string[] argSS = arg.Split(',');
                if (argSS.Length != 3)
                {
                    Console.WriteLine($"Expected 3 parameters, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                return GetValue(argSS[0], line).Replace(GetValue(argSS[1], line), GetValue(argSS[2], line));
            }
            if (val.StartsWith("StringToListWithNums(") && val.EndsWith(")"))
            {
                string arg = val.Substring(21, val.Length - 22);
                var result = GetValue(arg, line);
                if (result is string)
                {
                    List<dynamic> args = new List<dynamic> { result };
                    fname = "StringToList";
                    List<dynamic> list = ProcessFunc(Globals.Funcs[fname], args, $"{fname}({string.Join(", ", Globals.Funcs[fname].parameters)})", line);
                    int i = 0;
                    foreach (var item in list)
                    {
                        char ITEM = (char)item;
                        list[i] = Convert.ToDecimal(ITEM);
                        i++;
                    }
                    return (List<dynamic>)list;
                }

                else
                {
                    Console.WriteLine($"Expected a string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
            }
            if (val.StartsWith("Llen(") && val.EndsWith(")"))
            {
                string arg = val.Substring(5, val.Length - 6);
                var result = GetValue(arg, line);
                if (result is List<dynamic>)
                {
                    var r = ((decimal)(((List<dynamic>)result).Count));
                    return r;
                }
                else
                {
                    Console.WriteLine($"Expected a list, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
            }
            if (val.StartsWith("ToNum(") && val.EndsWith(")"))
            {
                string arg = "";
                arg = val.Substring(6, val.Length - 7);
                dynamic result = 0.0m;
                result = Convert.ToDecimal(GetValue(arg, line));
                if (result is not decimal)
                {
                    Console.WriteLine($"Cannot convert to number, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                return result;
            }
            if (val.StartsWith("Ssplit(") && val.EndsWith(")"))
            {
                string arg = val.Substring(7, val.Length - 8);
                string[] ARGS = arg.Split(',');
                if (ARGS.Length != 2)
                {
                    Console.WriteLine($"Expected 1 parameter, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                string by = "";
                try
                {
                    by = GetValue(ARGS[1], line);
                }
                catch 
                {
                    Console.WriteLine($"Expected a string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                } 
                var result = GetValue(ARGS[0], line);
                if (result is string)
                {
                    return ((string)result).Split(by).ToList<dynamic>();
                }
                else
                {
                    Console.WriteLine($"Expected a string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
            }
            if (val.StartsWith("GetType(") && val.EndsWith(")"))
            {
                string arg = val.Substring(8, val.Length - 9);
                var result = GetValue(arg, line);
                string type = "";
                if (result is string) type = "string";
                else if (result is decimal) type = "num";
                else if (result is bool) type = "bool";
                else if (result is null) type = "null";
                else if (result is List<dynamic>) type = "list";
                else if (result is Dictionary<dynamic, dynamic>) type = "dictionary";
                else if (result is Struct) type = result.typename;
                else
                {
                    Console.WriteLine($"Unknown Dino Type Line {line} Try Reporting Issue In https://github.com/ChristopherAliprantis/dinolang/issues");
                    Environment.Exit(1);
                }
                return type;
            }
            if (val.StartsWith("JSONSerialize(") && val.EndsWith(")"))
            {
                string arg = val.Substring(14, val.Length - 15);
                dynamic value = GetValue(arg, line);
                string json = JsonSerializer.Serialize(value);
                return json;
            }
            if (val.StartsWith("JSONDeserialize(") && val.EndsWith(")"))
            {
                string arg = val.Substring(16, val.Length - 17);
                dynamic value = GetValue(arg, line);
                if (value is string)
                {
                    return JsonSerializer.Deserialize<dynamic>((string)value);
                }
                else
                {
                    Console.WriteLine($"Expected a string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
            }
            if (val.StartsWith("StructToDictionary(") && val.EndsWith(")"))
            {
                string arg = val.Substring(19, val.Length - 20);
                var result = GetValue(arg, line);
                if (result is Struct)
                {

                }
                else
                {
                    Console.WriteLine($"Expected a struct, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                Dictionary<dynamic, dynamic> dict = new();
                foreach (var field in ((Struct)result).fields)
                {
                    var key = ((Struct)result).instancevarname + "." + field;
                    if (Globals.Vars.ContainsKey(key)) dict[field] = Globals.Vars[key].value;
                    else dict[field] = null;
                }
                return dict;
            }
            if (val.StartsWith("GetAppdataPath(") && val.EndsWith(")"))
            {
                string localappdata = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string appdata = Directory.GetParent(localappdata).FullName;
                return appdata;
            }
            if (val.StartsWith("GetItemSize(") && val.EndsWith(")"))
            {
                string arg = val.Substring(12, val.Length - 13);
                var path = GetValue(arg, line);
                if (path is not string)
                {
                    Console.WriteLine($"Expected a string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                if (File.Exists(path))
                {
                    FileInfo fileInfo = new FileInfo(path);


                    return ((decimal)fileInfo.Length);
                }
                else if (Directory.Exists(path))
                {
                    DirectoryInfo directoryInfo = new DirectoryInfo(path);
                    long totalSize = 0;
                    foreach (FileInfo file in directoryInfo.GetFiles("*", SearchOption.AllDirectories))
                    {
                        totalSize += file.Length;
                    }
                    return ((decimal)totalSize);
                }
                else
                {
                    Console.WriteLine($"Item not found, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
            }
            if (val.StartsWith("GetContent(") && val.EndsWith(")"))
            {
                string arg = val.Substring(11, val.Length - 12);
                var path = GetValue(arg, line);
                if (path is not string)
                {
                    Console.WriteLine($"Expected a string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                if (Directory.Exists(path))
                {
                    string[] allPaths = Directory.GetFileSystemEntries(path);
                    return allPaths.ToList<dynamic>();
                }
                else if (File.Exists(path))
                {
                    return File.ReadAllText(path);
                }
                else
                {
                    Console.WriteLine($"Expected a folder or file Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
            }
            if (val.StartsWith("ToString(") && val.EndsWith(")"))
            {
                string arg = val.Substring(9, val.Length - 10);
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
                return result;
            }
            if (val == "ReadLine()")
            {
                string IN = Console.ReadLine();
                return IN;
            }
            if (val.StartsWith("ReadKey(") && val.EndsWith(")"))
            {
                string arg = val.Substring(8, val.Length - 9);
                bool ARG = false;
                try
                {
                    ARG = (bool)GetValue(arg, line);
                }
                catch
                {
                    Console.WriteLine($"Expected a bool Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                ConsoleKeyInfo IN = new();
                if (ARG == true) IN = Console.ReadKey(true);
                else IN = Console.ReadKey(false);
                string CHAR = IN.KeyChar.ToString();
                if (CHAR == "\r") CHAR = Environment.NewLine;
                else if (CHAR  == "\n") CHAR = Environment.NewLine;
                return CHAR;
            }
            if (val.StartsWith("ReadKeyAscii(") && val.EndsWith(")"))
            {
                string arg = val.Substring(13, val.Length - 14);
                bool ARG = false;
                try
                {
                    ARG = (bool)GetValue(arg, line);
                }
                catch
                {
                    Console.WriteLine($"Expected a bool Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                ConsoleKeyInfo IN = new();
                if (ARG == true) IN = Console.ReadKey(true);
                else IN = Console.ReadKey(false);
                decimal CHAR = (decimal)IN.KeyChar;
                if (IN.KeyChar == '\0')
                {
                    CHAR = (decimal)IN.Key;
                }
                return CHAR;
            }
            if (val.StartsWith("FD(") && val.EndsWith(")"))
            {
                string args = val.Substring(3, val.Length - 4);
                string[] ARGS = args.Split(',');
                if (ARGS.Length < 2)
                {
                    Console.WriteLine($"Expected 2 or more parameters, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                List<decimal> vals = new List<decimal>();
                for (int i = 0; i < ARGS.Length; i++)
                {
                    try
                    {
                        vals.Add(GetValue(ARGS[i], line));
                    }
                    catch
                    {
                        Console.WriteLine($"Expected num, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                }
                decimal result = vals[0];
                int I = 0;
                foreach (var VAL in vals)
                {
                    if (I == 0)
                    {
                        I++;
                        continue;
                    }
                    result = Math.Floor(result / VAL);
                    I++;
                }
                return result;
            }
            if (val.StartsWith("TimeToString(") && val.EndsWith(')'))
            {
                string arg = val.Substring(13, val.Length - 14);
                decimal t = 0.0m;
                try
                {
                    t = GetValue(arg, line);
                    if (t < 0)
                    {
                        Console.WriteLine($"Expected a positive num Line {line}");
                        Environment.Exit(1);
                    }
                }
                catch
                {
                    Console.WriteLine($"Expected a positive num Line {line}");
                    Environment.Exit(1);
                }
                return new DateTime((long)t * 10).ToString("HH:mm:ss");
            }
            if (val.StartsWith("DateToString(") && val.EndsWith(')'))
            {
                string arg = val.Substring(13, val.Length - 14);
                decimal t = 0.0m;
                try
                {
                    t = GetValue(arg, line);
                    if (t < 0)
                    {
                        Console.WriteLine($"Expected a positive num Line {line}");
                        Environment.Exit(1);
                    }
                }
                catch
                {
                    Console.WriteLine($"Expected a positive num Line {line}");
                    Environment.Exit(1);
                }
                return new DateTime((long)t).ToString("d");
            }
            if (val.StartsWith(">(") && val.EndsWith(")"))
            {
                string[] VALS = val.Substring(2, val.Length - 3).Split(',');
                if (VALS.Length != 2)
                {
                    Console.WriteLine($"Need 2 parameters to compare, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                decimal[] decimals = new decimal[2] { 0, 0 };
                for (int i = 0; i < 2; i++)
                {
                    var Var = GetValue(VALS[i], line);
                    if (Var is not decimal || !(Var is decimal))
                    {
                        Console.WriteLine($"Cannot compare a non-numeric value, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    else
                    {
                        decimals[i] = (decimal)Var;
                    }
                }
                return decimals[0] > decimals[1];
            }
            if (val.StartsWith("RoundNum(") && val.EndsWith(")"))
            {
                string arg = val.Substring(9, val.Length - 10);
                string[] args = arg.Split(",");
                if (args.Length != 2)
                {
                    Console.WriteLine($"Expected 2 parameters, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                dynamic[] ARGS = new dynamic[2];
                int i = 0;
                foreach (string ARG in args)
                {
                    try
                    {
                        decimal NEW = 0.0m;
                        int NEW2;
                        if (i == 0) { NEW = GetValue(args[i], line); ARGS[0] = NEW; }
                        else { NEW2 = GetValue(args[i], line); ARGS[1] = NEW2; }
                    }
                    catch
                    {
                        if (i == 0) Console.WriteLine($"Expected num, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        else Console.WriteLine($"Expected integer, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    i++;
                }
                Math.Round(ARGS[0], ARGS[1], MidpointRounding.AwayFromZero);
            }
            if (val.StartsWith("and(") && val.EndsWith(")"))
            {
                string[] VALS = val.Substring(4, val.Length - 5).Split(',');
                if (VALS.Length != 2)
                {
                    Console.WriteLine($"Need 2 parameters to evaluate, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                bool[] bools = new bool[2] { false, false };

                for (int i = 0; i < 2; i++)
                {
                    var Var = GetValue(VALS[i], line);
                    if (Var is not bool)
                    {
                        Console.WriteLine($"Cannot evaluate non-boolean value, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    else
                    {
                        bools[i] = (bool)Var;
                    }
                }
                return bools[0] && bools[1];
            }
            if (val.StartsWith("or(") && val.EndsWith(")"))
            {
                string[] VALS = val.Substring(3, val.Length - 4).Split(',');
                if (VALS.Length != 2)
                {
                    Console.WriteLine($"Need 2 parameters to evaluate, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                bool[] bools = new bool[2] { false, false };

                for (int i = 0; i < 2; i++)
                {
                    var Var = GetValue(VALS[i], line);
                    if (Var is not bool)
                    {
                        Console.WriteLine($"Cannot evaluate non-boolean value, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    else
                    {
                        bools[i] = (bool)Var;
                    }
                }
                return bools[0] || bools[1];
            }
            if (val.StartsWith("Slen(") && val.EndsWith(")"))
            {
                string arg = val.Substring(5, val.Length - 6);
                string? Str = " ";
                try
                {
                    Str = GetValue(arg, line);
                }
                catch
                {
                    Console.WriteLine($"Expected a string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                if (Str == null)
                {
                    Console.WriteLine($"Invalid Value, {arg}, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                return ((decimal)Str.Length);
            }
            if (val.StartsWith("LowerStr(") && val.EndsWith(')'))
            {
                string a = val.Substring(9, val.Length - 10);
                string arg = "";
                try
                {
                    arg = GetValue(a, line);
                }
                catch
                {
                    Console.WriteLine($"Expected string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                return arg.ToLower();
            }
            if (val.StartsWith("UpperStr(") && val.EndsWith(')'))
            {
                string a = val.Substring(9, val.Length - 10);
                string arg = "";
                try
                {
                    arg = GetValue(a, line);
                }
                catch
                {
                    Console.WriteLine($"Expected string, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                return arg.ToUpper();
            }
            if (val.StartsWith("AtLIndex(") && val.EndsWith(")"))
            {
                string[] VALS = val.Substring(9, val.Length - 10).Split(',');
                if (VALS.Length != 2)
                {
                    Console.WriteLine($"Need 2 parameters to get list item, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                var list = GetValue(VALS[0], line);
                var index = GetValue(VALS[1], line);
                if (index >= list.Count|| index < 0)
                {
                    Console.WriteLine($"Out of range, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                if (list is List<dynamic> || index is int)
                {
                    return ((List<dynamic>)list)[(int)index];
                }
                else
                {
                    Console.WriteLine($"Invalid Value(s) {VALS[0]} or {VALS[1]}, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
            }
            if (val.StartsWith("AssignAtLIndex(") && val.EndsWith(")"))
            {
                string[] VALS = val.Substring(15, val.Length - 16).Split(',');
                if (VALS.Length != 3)
                {
                    Console.WriteLine($"Need 3 parameters to assign to list item, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                var list = GetValue(VALS[0], line);
                var index = GetValue(VALS[1], line);
                var value = GetValue(VALS[2], line);
                if (index >= list.Count || index < 0)
                {
                    Console.WriteLine($"Out of range, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                if (list is List<dynamic> || index is int)
                {
                    ((List<dynamic>)list)[(int)index] = value;
                    return value;
                }
                else
                {
                    Console.WriteLine($"Invalid Value(s) {VALS[0]} or {VALS[1]}, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
            }
            if (val.StartsWith("charat(") && val.EndsWith(")"))
            {
                string[] VALS = val.Substring(7, val.Length - 8).Split(',');
                if (VALS.Length != 2)
                {
                    Console.WriteLine($"Need 2 parameters to get character, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                string? Val = " ";
                int inde = 0;
                try
                {
                    Val = GetValue(VALS[0], line);
                }
                catch
                {
                    Console.WriteLine($"Expected string for first parameter, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                try
                {
                    inde = Convert.ToInt32(GetValue(VALS[1], line));
                }
                catch
                {
                    Console.WriteLine($"Expected a whole number for second parameter, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                if (inde < 0)
                {
                    Console.WriteLine($"Expected a whole number for second parameter, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                try
                {
                    return Val[inde].ToString();
                }
                catch
                {
                    Console.WriteLine($"Index out of range, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
            }
            if (val.StartsWith("==(") && val.EndsWith(")"))
            {
                string[] VALS = val.Substring(3, val.Length - 4).Split(',');
                if (VALS.Length != 2)
                {
                    Console.WriteLine($"Need 2 parameters to compare, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                object?[] dynamics = new object?[2] { GetValue(VALS[0], line), GetValue(VALS[1], line) };
                if (dynamics[0] != null && dynamics[1] != null && dynamics[0].GetType() != dynamics[1].GetType())
                {
                    Console.WriteLine($"Both parameters need to be the same type except if one of the types is null, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                if (dynamics[0] is bool? && dynamics[1] is bool?)
                {
                    return (bool?)dynamics[0] == (bool?)dynamics[1];
                }
                else if (dynamics[0] is decimal? && dynamics[1] is decimal?)
                {
                    return (decimal?)dynamics[0] == (decimal?)dynamics[1];
                }
                else if (dynamics[0] is string or null && dynamics[1] is string or null)
                {
                    return (string?)dynamics[0] == (string?)dynamics[1];
                }
            }
            if (val.StartsWith("!(") && val.EndsWith(")"))
            {
                string arg = val.Substring(2, val.Length - 3);
                var Out = GetValue(arg, line);
                if (Out is not bool)
                {
                    Console.WriteLine($"Cannot reverse non-boolean value, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                else
                {
                    return !(bool)Out;
                }
            }
            if (val == "GetN()")
            {
                string arg = val.Substring(4, val.Length - 5);
                long wintime = DateTime.Now.ToFileTimeUtc();
                return GetDinoTime(wintime);
            }
            if (val.StartsWith("+(") && val.EndsWith(')'))
            {
                string[] VALS = val.Substring(2, val.Length - 3).Split(',');
                if (VALS.Length < 2)
                {
                    Console.WriteLine($"Need at least 2 parameters to add, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                List<dynamic> Vals = new();
                for (int i = 0; i < VALS.Length; i++)
                {
                    Vals.Add(GetValue(VALS[i], line));
                }
                bool allsame = Vals.Count == 0 ||
                    Vals.All(x => x.GetType() == Vals[0].GetType());
                if (!allsame)
                {
                    Console.WriteLine($"Not all values are the same, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                else
                {
                    dynamic? result = 0.0m;
                    if (Vals[0] is string)
                    {
                        result = "";
                    }
                    foreach (var v in Vals)
                    {
                        result += v;
                    }
                    return result;
                }

            }
            if (val.StartsWith("%(") && val.EndsWith(')'))
            {
                string[] VALS = val.Substring(2, val.Length - 3).Split(',');
                if (VALS.Length < 2)
                {
                    Console.WriteLine($"Need at least 2 parameters to subtract, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                List<decimal> Vals = new();
                for (int i = 0; i < VALS.Length; i++)
                {
                    try
                    {
                        Vals.Add(GetValue(VALS[i], line));
                    }
                    catch
                    {
                        Console.WriteLine($"Invalid Value {val}, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                }
                decimal? result = Vals[0];
                for (int I = 0; I < Vals.Count; I++)
                {
                    if (I == 0) continue;
                    result %= Vals[I];
                }
                return result;
            }
            if (val.StartsWith("-(") && val.EndsWith(')'))
            {
                string[] VALS = val.Substring(2, val.Length - 3).Split(',');
                if (VALS.Length < 2)
                {
                    Console.WriteLine($"Need at least 2 parameters to subtract, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                List<decimal> Vals = new();
                for (int i = 0; i < VALS.Length; i++)
                {
                    try
                    {
                        Vals.Add(GetValue(VALS[i], line));
                    }
                    catch
                    {
                        Console.WriteLine($"Invalid Value {val}, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                }
                decimal? result = Vals[0];
                for (int I = 0; I < Vals.Count; I++)
                {
                    if (I == 0) continue;
                    result -= Vals[I];
                }
                return result;
            }
            if (val.StartsWith("/(") && val.EndsWith(')'))
            {
                string[] VALS = val.Substring(2, val.Length - 3).Split(',');
                if (VALS.Length < 2)
                {
                    Console.WriteLine($"Need at least 2 parameters to divide, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                List<decimal> Vals = new();
                for (int i = 0; i < VALS.Length; i++)
                {
                    try
                    {
                        Vals.Add(GetValue(VALS[i], line));
                    }
                    catch
                    {
                        Console.WriteLine($"Invalid Value {val}, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                }
                decimal? result = Vals[0];
                for (int I = 0; I < Vals.Count; I++)
                {
                    if (I == 0) continue;
                    try
                    {
                        result /= Vals[I];
                    }
                    catch
                    {
                        Console.WriteLine($"Cannot divide by {Vals[I]} Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                }
                return result;
            }
            if (val.StartsWith("RandomInt(") && val.EndsWith(')'))
            {
                string[] VALS = val.Substring(10, val.Length - 11).Split(',');
                if (VALS.Length != 2)
                {
                    Console.WriteLine($"Need 2 parameters to get random integer, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                decimal[] ranges = new decimal[2];
                int i = 0;
                foreach (var v in VALS)
                {
                    try
                    {
                        decimal range = GetValue(v, line);
                        if (range % 1 != 0)
                        {
                            Console.WriteLine($"Expected a num that is an integer, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                            Environment.Exit(1);
                        }
                        ranges[i] = range;
                    }
                    catch
                    {
                        Console.WriteLine($"Invalid Value {val}, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                    i++;
                }
                if (ranges[0] > ranges[1])
                {
                    Console.WriteLine($"The second range has to be greater than the first range, line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                return (decimal)Random.Shared.Next((int)ranges[0], (int)ranges[1]);
            }
            if (val.StartsWith("*(") && val.EndsWith(')'))
            {
                string[] VALS = val.Substring(2, val.Length - 3).Split(',');
                if (VALS.Length < 2)
                {
                    Console.WriteLine($"Need at least 2 parameters to multiply, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                    Environment.Exit(1);
                }
                List<decimal> Vals = new();
                for (int i = 0; i < VALS.Length; i++)
                {
                    try
                    {
                        Vals.Add(GetValue(VALS[i], line));
                    }
                    catch
                    {
                        Console.WriteLine($"Invalid Value {val}, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
                        Environment.Exit(1);
                    }
                }
                decimal? result = Vals[0];
                for (int I = 0; I < Vals.Count; I++)
                {
                    if (I == 0) continue;
                    result *= Vals[I];
                }
                return result;
            }
            Console.WriteLine($"Invalid Value {val}, Line {line} Try going on https://github.com/ChristopherAliprantis/dinolang/wiki/ for help");
            Environment.Exit(1);
            if (1 + 1 == 2) return " ";
        }

        public static string BeforeChar(string s, string c)
        {
            if (!s.Contains(c))
            {
                return s;
            }
            int i = s.IndexOf(c);
            return i >= 0 ? s[..i] : s;
        }

        public static string AfterChar(string s, string c)
        {
            if (!s.Contains(c)) return s;

            int i = s.IndexOf(c) + c.Length;
            return i >= 0 && i < s.Length ? s[i..] : "";
        }
        public static string BeforeChar(string s, char c)
        {
            if (!s.Contains(c))
            {
                return s;
            }
            int i = s.IndexOf(c);
            return i >= 0 ? s[..i] : s;
        }

        public static string AfterChar(string s, char c)
        {
            if (!s.Contains(c)) return s;

            int i = s.IndexOf(c);
            return i >= 0 && i < s.Length - 1 ? s[(i + 1)..] : "";
        }

        public static decimal GetDinoTime(long wintime)
        {
            const long EpochOffsetMicroseconds = 50491123200000000L;

            return (decimal)((wintime / 10L) + EpochOffsetMicroseconds);
        }
    }
}