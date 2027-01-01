using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;

namespace Aldermere.Town
{
    // Saves the complete world, including half-finished work, beliefs, debts and who is on which road.
    // Every field is found automatically, so a new rule cannot be forgotten. Loading then continues exactly.
    public sealed partial class World
    {
        const string Mark = "ALDERMERE-TOWN-1";

        public void Save(string file) => WriteState(file,this);
        internal static void WriteState<T>(string file,T state)
        {
            string temp = file + ".new";
            using (var w = new BinaryWriter(File.Create(temp), Encoding.UTF8)) { w.Write(Mark); w.Write(Shape(typeof(T))); new Out(w).Value(typeof(T), state); w.Write(Mark); }
            if (File.Exists(file)) File.Replace(temp, file, null); else File.Move(temp, file); // an interrupted save leaves the old one intact
        }
        public static World Load(string file) => ReadState<World>(file);
        internal static T ReadState<T>(string file)
        {
            using (var r = new BinaryReader(File.OpenRead(file), Encoding.UTF8))
            {
                if (r.ReadString() != Mark) throw new InvalidDataException("This is not an Aldermere save.");
                string shape = r.ReadString(); var state = (T)new In(r, shape == Shape(typeof(T)) ? null : Older(shape)).Value(typeof(T));
                var world = state is LandSession land ? land.Town : (World)(object)state;
                if (r.ReadString() != Mark) throw new InvalidDataException("This save is incomplete.");
                world.journeys = new Dictionary<string, Dictionary<string, KeyValuePair<int, string>>>(); world.Audit(); return state;
            }
        }

        // A save from before a rule was added has everything but the new facts. They start out empty. Anything else that differs cannot be read safely.
        static Dictionary<string, List<(string Field, string Kind)>> Older(string shape)
        {
            var all = new Dictionary<string, List<(string, string)>>();
            foreach (var part in shape.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                int dot = part.IndexOf('.'), colon = part.LastIndexOf(':'); string type = part.Substring(0, dot);
                if (!all.TryGetValue(type, out var list)) all[type] = list = new List<(string, string)>(); list.Add((part.Substring(dot + 1, colon - dot - 1), part.Substring(colon + 1)));
            }
            return all;
        }

        // Looked up once per type, a world has many thousands of objects.
        static readonly System.Collections.Concurrent.ConcurrentDictionary<Type, FieldInfo[]> fields = new System.Collections.Concurrent.ConcurrentDictionary<Type, FieldInfo[]>();
        static readonly System.Collections.Concurrent.ConcurrentDictionary<Type, Type> elements = new System.Collections.Concurrent.ConcurrentDictionary<Type, Type>();
        static readonly System.Collections.Concurrent.ConcurrentDictionary<Type, (Type key, Type value, PropertyInfo k, PropertyInfo v)> pairs = new System.Collections.Concurrent.ConcurrentDictionary<Type, (Type, Type, PropertyInfo, PropertyInfo)>();
        static (Type key, Type value, PropertyInfo k, PropertyInfo v) Halves(Type t) => pairs.GetOrAdd(t, x => { var a = x.GetGenericArguments(); return (a[0], a[1], x.GetProperty("Key"), x.GetProperty("Value")); });
        static FieldInfo[] Fields(Type t) => fields.GetOrAdd(t, Find);
        static FieldInfo[] Find(Type t) => t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(f => !f.IsDefined(typeof(RebuiltAttribute), false)).OrderBy(f => f.Name, StringComparer.Ordinal).ToArray();

        static string Shape(Type root)
        {
            var seen = new List<Type>(); var b = new StringBuilder(); Action<Type> visit = null;
            visit = t =>
            {
                if (t.IsGenericType) { foreach (var x in t.GetGenericArguments()) visit(x); return; }
                if (t.Namespace != typeof(World).Namespace || t.IsEnum || seen.Contains(t)) return;
                seen.Add(t); foreach (var f in Fields(t)) { b.Append(t.Name).Append('.').Append(f.Name).Append(':').Append(f.FieldType.Name).Append(';'); visit(f.FieldType); }
            };
            visit(root); return b.ToString();
        }
        static bool Plain(Type t) => t == typeof(int) || t == typeof(bool) || t == typeof(float) || t == typeof(long) || t.IsEnum;
        static bool Pair(Type t) => t.IsGenericType && t.GetGenericTypeDefinition() == typeof(KeyValuePair<,>);

        sealed class Out
        {
            readonly BinaryWriter w; readonly Dictionary<object, int> known = new Dictionary<object, int>(new Same());
            public Out(BinaryWriter w) { this.w = w; }
            public void Value(Type t, object v)
            {
                if (t == typeof(int)) { w.Write((int)v); return; }
                if (t == typeof(bool)) { w.Write((bool)v); return; }
                if (t == typeof(long)) { w.Write((long)v); return; }
                if (t == typeof(float)) { w.Write((float)v); return; }
                if (t.IsEnum) { w.Write((int)v); return; }
                if (Pair(t)) { var h = Halves(t); Value(h.key, h.k.GetValue(v)); Value(h.value, h.v.GetValue(v)); return; }
                if (v == null) { w.Write(-1); return; }
                if (t == typeof(string)) { w.Write(0); w.Write((string)v); return; }
                if (known.TryGetValue(v, out int id)) { w.Write(id); return; }
                known.Add(v, id = known.Count + 1); w.Write(id);
                if (t.IsGenericType)
                {
                    var item = Element(t); if (v is IDictionary map) { w.Write(map.Count); var h = Halves(item); foreach (DictionaryEntry e in map) { Value(h.key, e.Key); Value(h.value, e.Value); } return; }
                    if (v is List<int> whole) { w.Write(whole.Count); foreach (int x in whole) w.Write(x); return; }
                    var items = v is IList list ? list : ((IEnumerable)v).Cast<object>().ToList(); w.Write(items.Count);
                    foreach (var x in items) Value(item, x);
                }
                else foreach (var f in Fields(t)) Value(f.FieldType, f.GetValue(v));
            }
        }
        sealed class In
        {
            readonly BinaryReader r; readonly Dictionary<int, object> known = new Dictionary<int, object>();
            readonly Dictionary<string, List<(string Field, string Kind)>> older; readonly Dictionary<Type, (FieldInfo[] Saved, FieldInfo[] New, object Fresh)> layouts = new Dictionary<Type, (FieldInfo[], FieldInfo[], object)>();
            public In(BinaryReader r, Dictionary<string, List<(string, string)>> older) { this.r = r; this.older = older; }
            (FieldInfo[] Saved, FieldInfo[] New, object Fresh) Layout(Type t)
            {
                if (layouts.TryGetValue(t, out var l)) return l; var now = Fields(t); if (older == null) return layouts[t] = (now, null, null);
                if (!older.TryGetValue(t.Name, out var then)) then = new List<(string, string)>(); var saved = new FieldInfo[then.Count];
                for (int i = 0; i < saved.Length; i++) saved[i] = now.FirstOrDefault(f => f.Name == then[i].Field && f.FieldType.Name == then[i].Kind) ?? throw new InvalidDataException("This save was made by a different version of the rules.");
                object fresh = null; var added = now.Except(saved).ToArray(); if (added.Length > 0) { var make = t.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null); if (make != null && t != typeof(World) && t != typeof(LandSession)) try { fresh = make.Invoke(null); } catch (TargetInvocationException) { } }
                return layouts[t] = (saved, added, fresh);
            }
            // What a fact is before anybody has done anything about it.
            static object Start(FieldInfo f, object fresh)
            {
                var t = f.FieldType; if (t.IsGenericType && !t.IsValueType && t.Namespace == "System.Collections.Generic") return t.GetGenericTypeDefinition() == typeof(SortedDictionary<,>) ? Activator.CreateInstance(t, StringComparer.Ordinal) : Activator.CreateInstance(t);
                if (t.IsValueType || t == typeof(string)) return fresh != null ? f.GetValue(fresh) : t.IsValueType ? Activator.CreateInstance(t) : null; return null;
            }
            public object Value(Type t)
            {
                if (t == typeof(int)) return r.ReadInt32();
                if (t == typeof(bool)) return r.ReadBoolean();
                if (t == typeof(long)) return r.ReadInt64();
                if (t == typeof(float)) return r.ReadSingle();
                if (t.IsEnum) return Enum.ToObject(t, r.ReadInt32());
                if (Pair(t)) { var h = Halves(t); var k = Value(h.key); return Activator.CreateInstance(t, k, Value(h.value)); }
                int id = r.ReadInt32(); if (id == -1) return null;
                if (t == typeof(string)) return r.ReadString();
                if (known.TryGetValue(id, out var old)) return old;
                if (!t.IsGenericType)
                {
                    var o = FormatterServices.GetUninitializedObject(t); known.Add(id, o);
                    var l = Layout(t); foreach (var f in l.Saved) f.SetValue(o, Value(f.FieldType)); if (l.New != null) foreach (var f in l.New) f.SetValue(o, Start(f, l.Fresh)); return o;
                }
                bool sorted = t.GetGenericTypeDefinition() == typeof(SortedDictionary<,>);
                var c = sorted ? Activator.CreateInstance(t, StringComparer.Ordinal) : Activator.CreateInstance(t); known.Add(id, c);
                var item = Element(t); int n = r.ReadInt32(); var list = c as IList; var map = c as IDictionary; var add = list == null && map == null ? t.GetMethod("Add") : null;
                if (map != null) { var h = Halves(item); for (int i = 0; i < n; i++) { var k = Value(h.key); map.Add(k, Value(h.value)); } return c; }
                for (int i = 0; i < n; i++)
                {
                    var x = Value(item);
                    if (list != null) list.Add(x); else add.Invoke(c, new[] { x });
                }
                return c;
            }
        }
        static Type Element(Type t) => elements.GetOrAdd(t, Inner);
        static Type Inner(Type t) { var a = t.GetGenericArguments(); return a.Length == 2 ? typeof(KeyValuePair<,>).MakeGenericType(a) : a[0]; }
        sealed class Same : IEqualityComparer<object>
        {
            bool IEqualityComparer<object>.Equals(object a, object b) => ReferenceEquals(a, b);
            int IEqualityComparer<object>.GetHashCode(object o) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o);
        }
    }
}
