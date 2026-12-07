using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace TraceDebug
{
    public class DigOut
    {
        public static Dictionary<string, int> Maxis { get; set; } = new Dictionary<string, int>();

        public Queue<PropertyInfo> Queue { get; set; } = new Queue<PropertyInfo>();

        public DigOut()
        {
            /*
                File.AppendAllText(): agrega texto al final.
                File.AppendAllLines(): agrega varias líneas.
                File.WriteAllText(): sobrescribe el contenido existente.
             */



        }


        public string AddTitles1(object obj, int tabs = 0)
        {
            string result = string.Empty;
            tabs = Math.Abs(tabs);

            result += $"{Environment.NewLine}{new string('\t', tabs)}{obj.GetType().Name}";
            result += $"{Environment.NewLine}{new string('\t', tabs)}MDCU. |";
            foreach (var prop in obj.GetType().GetProperties())
            {
                Maxis[prop.Name] = prop.Name.Length;

                int max1 = prop.Name.Length;
                int max2 = 0;
                max2 = $"{prop.GetValue(obj)}".Length;

                Maxis[prop.Name] = (max1 > max2) ? max1 : max2;
                result += $" {prop.Name.PadRight(Maxis[prop.Name], ' ')} |";
            }
            result += $"{Environment.NewLine}";
            return result;
        }


        public string ResultProperty(PropertyInfo prop, object obj)
        {
            string result = string.Empty;

            switch (prop.PropertyType)
            {
                case Type t when t == typeof(string):
                    result = $"{prop.GetValue(obj)}";
                    result = result.Replace("\n", " ").Replace("\r\n", " ").Replace("\r", " ");
                    break;
                case Type t when Nullable.GetUnderlyingType(t) != null:
                    result = $"{prop.GetValue(obj)}";
                    break;
                case Type t when t == typeof(List<string>):
                    var lista = (List<string>)prop.GetValue(obj);
                    string cadena = string.Join(",", lista);
                    int totalElementos = lista.Count;
                    result = $"[{totalElementos}] {cadena}";
                    break;
                case Type t when t.IsGenericType:
                    result = $"{t.GetGenericArguments()[0]}";

                    this.Queue.Enqueue(prop);

                    if (prop.GetValue(obj) is IEnumerable enumerable)
                    {
                        result += $"({enumerable.Cast<object>().Count()})";
                    }
                    break;
                case Type t when t.IsArray:
                    var arrayValue = prop.GetValue(obj) as Array;
                    if (arrayValue != null)
                    {
                        result = string.Join(",", arrayValue
                            .Cast<object>()
                            .Select(x => x?.ToString()));
                    }
                    break;
                case Type t when t == typeof(byte[]):
                    var valor = prop.GetValue(obj);
                    if (valor is byte[] datos && datos.Length > 0)
                    {
                        result = $"{string.Join(" ", datos.Take(10).Select(b => b.ToString("X2")))}";
                    }
                    break;
                //case Type t when t.IsClass
                //    && !t.IsGenericType
                //    && t != typeof(string)
                //    && !typeof(IEnumerable).IsAssignableFrom(t):
                //    this.Queue.Enqueue(prop);
                //    // Clase creada: cPersona, cMascota, etc.
                //    break;
                default:
                    result = $"{prop.GetValue(obj)}";
                    break;
            }

            return result;
        }


    }
}
