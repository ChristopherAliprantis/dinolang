using System;
using System.Collections.Generic;
using System.Text;

namespace dinolang.interpreter
{
    public class Globals
    {
        public static Dictionary<string, Variable> Vars = new();
        public static Dictionary<string, Function> Funcs = new();
        public static List<string> Code = new();
        public static string dline = "PLACEHOLDER";
        public static int[]? TEXTbackgroundcolor = null;
        public static Dictionary<string, StructBlueprint> Structs = new();
        public static string? lateststruct = null;
        public static List<System.ValueTuple<string, string>> TSsBinds = new();
    }
}


public class Variable
{
    public dynamic? value = null;
    public string? type = "";
    public string? name = "";
    public bool RO  =false;
}

public class Function
{
    public List<string>? parameters = new();
    public bool command { get; set; }
    public List<string>? code = new();
    public bool addcalllineasdebugline { get; set; }
    public bool t { get; set; }

    public bool InfiniteP { get; set; }
}