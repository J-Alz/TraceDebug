// Copyright (c) 2026 J-Alz
// This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
// If a copy of the MPL was not distributed with this file, You can obtain one at https://mozilla.org/MPL/2.0/.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace TraceDebug
{
    internal partial class Core
    {
        StringBuilder _sb { get; set; } = new StringBuilder();

        public string _pathModel { get; set; }
        public string _pathData { get; set; }
        public string _pathException { get; set; }
        public string _pathTypes { get; set; }
        public string _pathCollections { get; set; }
        public string _pathResult { get; set; }

        public string _env = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Debug");


        public Core()
        {
            string env = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Debug");
            Directory.CreateDirectory(env);

        }



        public string TraceProperty(object obj,int tabs = 0, int n = 0)
        {
            var dig = new DigOut();
            var sb = new StringBuilder();
            try 
            {
                var props = obj.GetType().GetProperties();
                tabs = Math.Abs(tabs);
                sb.Append($"{new string('\t', tabs)}{n:D4}. |");

                foreach (var prop in props)
                {
                    string result = dig.ResultProperty(prop,obj);

                    int max = DigOut.Maxis[prop.Name];
                    if (!string.IsNullOrWhiteSpace(result))
                    {
                        if (result.Length > 3)
                        {
                            result = result.Length <= max ? result : result.Substring(0, max - 3) + "...";
                        }
                    }
                    sb.Append($" {result.PadRight(max, ' ')} |");
                }

                while(dig.Queue.Count > 0)
                {
                    var prop = dig.Queue.Dequeue();

                    object value = prop.GetValue(obj);
                    //Console.WriteLine(value.GetType());
                    if (value is IEnumerable enumerable)
                    {
                        string sec = string.Empty;

                        int index = 0;
                        foreach (var item in enumerable)
                        {
                            if (index == 0)
                            {
                                sec += dig.AddTitles1(item, tabs + 1);
                            }

                            sec += $"{TraceProperty(item, tabs + 1, index++)}{Environment.NewLine}";
                        }

                        sb.Append(sec);
                    }
                }


            }
            catch(Exception e)
            {
                e.TraceException(true);
            }
            
            return sb.ToString();
        }





        public string DumpBlock<T>(T model) where T : class
        {
            StringBuilder sb = new StringBuilder();

            if (model == null)
            {
                sb.AppendLine($"{model.GetType().Name} is null");
                return sb.ToString();
            }

            sb.AppendLine($"[{model.GetType().Name.ToUpper()}]");

            var props = model.GetType().GetProperties();
            int max = props.Max(x => x.Name.Length);
            foreach (var prop in props)
            {
                sb.Append($"  {prop.Name.PadRight(max, '.')}..: ");
                var type = prop.PropertyType;
                object value = prop.GetValue(model, null);

                switch (type)
                {
                    case Type t when t == typeof(string):
                        sb.Append($"{prop.GetValue(model)}");
                        break;
                    case Type t when Nullable.GetUnderlyingType(t) != null:
                        sb.Append($"{prop.GetValue(model)}");
                        break;
                    case Type t when t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>):
                        //if (prop.PropertyType.IsGenericType)
                        //if (prop.PropertyType.GetGenericTypeDefinition() == typeof(List<>))
                        //Type type2 = prop.PropertyType.GetGenericArguments()[0];
                        //var lista = prop.GetValue(model) as System.Collections.IEnumerable;
                        //if (lista != null)
                        //{
                        //    foreach (var element in lista)
                        //    {
                        //        result += $"{element}";
                        //    }
                        //}
                        break;
                    case Type t when t.IsArray:
                        var arrayValue = prop.GetValue(model) as Array;
                        if (arrayValue != null)
                        {
                            sb.Append(
                                string.Join(",", arrayValue
                                .Cast<object>()
                                .Select(x => x?.ToString()))
                                );
                        }
                        break;
                    case Type t when t == typeof(byte[]):
                        var valor = prop.GetValue(model);
                        if (valor is byte[] datos && datos.Length > 0)
                        {
                            sb.Append($"{string.Join(" ", datos.Take(10).Select(b => b.ToString("X2")))}");

                        }
                        break;
                    default:
                        sb.Append($"{prop.GetValue(model)}");
                        break;
                }

                sb.AppendLine();
            }

            return sb.ToString();
        }

        public string DumpLineList(List<object> list)
        {
            string token = "";
            try
            {
                if (list == null) return "ERROR";

                string titles = string.Empty;
                if (list.Count > 0)
                {
                    var dig = new DigOut();

                    titles = dig.AddTitles1(list[0]);
                    _sb.Append(titles);
                }

                int n = 0;
                foreach (var unit in list)
                {
                    var props = unit.GetType().GetProperties();
                    token = unit.GetType().Name;
                    string result = TraceProperty(unit, 0, n);
                    _sb.AppendLine(result);
                    n++;
                }
            }
            catch (Exception e)
            {
                _sb.Append(e.Message);
            }

            return _sb.ToString();
        }

        public string DumpObj(object obj)
        {
            string token = "";
            try
            {
                if (obj == null) return "ERROR";

                var props = obj.GetType().GetProperties();

                var dig = new DigOut();

                string titles = dig.AddTitles1(obj);
                _sb.Append(titles);

                string result = TraceProperty(obj, 0, 0);
                _sb.Append(result);

            }
            catch (Exception e)
            {
                _sb.Append(e.Message);
            }

            return _sb.ToString();
        }


        public string TraceArray(object[] array, string name = null)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"ARRAY: {name}");
            int pos = 0;
            foreach (object element in array)
            {
                sb.AppendLine($"{pos:D2}.[{element.ToString().Length:D3}] {element}");
                pos++;
            }
            return sb.ToString();
        }

        //No funciona para clases
        public string TraceList<T>(List<T> list, string name = "") where T : class
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"CDU. LIST {name}");
            foreach (T item in list)
            {
                sb.AppendLine(this.DumpBlock(item));
            }
            return sb.ToString();
        }

        public string TraceList(List<object> list, string name = "")
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"CDU. LIST {name}");
            int n = 0;
            foreach (object str in list)
            {
                sb.AppendLine($"{n:D2}|{str}");
                n++;
            }
            return sb.ToString();
        }

        public string TraceList(List<string> list, string name = "")
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"CDU. LIST {name}");
            int n = 0;
            foreach (string str in list)
            {
                sb.AppendLine($"{n:D2}|{str}");
                n++;
            }
            return sb.ToString();
        }


        public string TraceRow(DataRow row, string name = null)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"-----ROW {name} -----\n");
            Dictionary<DataColumn, int> lengths = new Dictionary<DataColumn, int>();
            foreach (DataColumn col in row.Table.Columns)
            {
                int max = col.ColumnName.Length;
                max = Math.Max(max, row[col].ToString().Length);
                lengths[col] = max;
            }

            sb.Append(" MCDU. ");
            foreach (DataColumn col in row.Table.Columns)
            {
                sb.Append($"{col.ColumnName.PadRight(lengths[col] + 2)}");
            }
            sb.AppendLine();

            sb.Append("$ 0001| ");
            foreach (DataColumn col in row.Table.Columns)
            {
                sb.Append($"{row[col].ToString().PadRight(lengths[col] + 2)}");
            }
            sb.AppendLine();

            return sb.ToString();
        }

        public string TraceRows(DataRow[] rows, string name = null)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"-----ROW {name} -----\n");
            Dictionary<DataColumn, int> lengths = new Dictionary<DataColumn, int>();
            DataRow row = rows[0];
            foreach (DataColumn col in row.Table.Columns)
            {
                int max = col.ColumnName.Length;
                max = Math.Max(max, row[col].ToString().Length);
                lengths[col] = max;
            }
            //Terminar de agregar para que se puedan escribir a partir de Datatable.Rows
            sb.Append(" MCDU. ");
            foreach (DataColumn col in row.Table.Columns)
            {
                sb.Append($"{col.ColumnName.PadRight(lengths[col] + 2)}");
            }
            sb.AppendLine();

            sb.Append("$ 0001| ");
            foreach (DataColumn col in row.Table.Columns)
            {
                sb.Append($"{row[col].ToString().PadRight(lengths[col] + 2)}");
            }
            sb.AppendLine();
            return sb.ToString();
        }

        public string TraceTable(DataTable dt, string name = null)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"----- TABLE {name} -----\n");
            if (dt.Rows.Count == 0)
            {
                sb.AppendLine("TABLE ROWS 0");
                return sb.ToString();
            }

            Dictionary<DataColumn, int> lengths = new Dictionary<DataColumn, int>();
            foreach (DataColumn col in dt.Columns)
            {
                //Debo revisar el funcionamiento de esto
                int max = col.ColumnName.Length;
                foreach (DataRow row in dt.Rows)
                {
                    max = Math.Max(max, row[col].ToString().Length);
                }
                lengths[col] = max;
            }

            sb.Append(" MCDU. ");
            foreach (DataColumn col in dt.Columns)
            {
                sb.Append($"{col.ColumnName.PadRight(lengths[col] + 2)}");
            }
            sb.AppendLine("");

            //Revisar posibilidad de hacer uso de for sin each
            int count = 0;
            foreach (DataRow row in dt.Rows)
            {
                sb.Append($" {count:D4}| ");
                foreach (DataColumn col in dt.Columns)
                {
                    sb.Append($"{row[col].ToString().PadRight(lengths[col] + 2)}");
                }
                count++;
                sb.AppendLine("");
            }

            return sb.ToString();
        }

        public string TraceSet(DataSet ds)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("----- DATASET -----\n");
            foreach (DataTable dt in ds.Tables)
            {
                sb.AppendLine($"----- TABLE {dt.TableName} -----");

                Dictionary<DataColumn, int> lengths = new Dictionary<DataColumn, int>();
                foreach (DataColumn col in dt.Columns)
                {
                    //Debo revisar el funcionamiento de esto
                    int max = col.ColumnName.Length;
                    foreach (DataRow row in dt.Rows)
                    {
                        max = Math.Max(max, row[col].ToString().Length);
                    }
                    lengths[col] = max;
                }

                sb.Append(" MCDU. ");
                foreach (DataColumn col in dt.Columns)
                {
                    sb.Append($"{col.ColumnName.PadRight(lengths[col] + 2)}");
                }
                sb.AppendLine("");

                //Revisar posibilidad de hacer uso de for sin each
                int count = 0;
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append($" {count:D4}| ");
                    foreach (DataColumn col in dt.Columns)
                    {
                        sb.Append($"{row[col].ToString().PadRight(lengths[col] + 2)}");
                    }
                    count++;
                    sb.AppendLine("");
                }
            }

            return sb.ToString();
        }

        public string TraceReader(IDataReader dr, string name = null)
        {
            //interfaz de DataReader y SqlDataReader
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"CDU. DATAREADER {name}");
            while (dr.Read())
            {
                int numCol = dr.FieldCount;
                for (int i = 0; i < numCol; i++)
                {
                    sb.Append($"\n{dr.GetName(i)}: {dr[i]} \t");
                }
                sb.AppendLine("");
            }

            return sb.ToString();
        }

        public string TraceLines(string str)
        {
            StringBuilder sb = new StringBuilder();
            string[] lines = str.Split('\n');
            foreach (string line in lines)
            {
                sb.AppendLine($"{line} -> {line.Length}");
            }

            return sb.ToString();
        }

        public string TraceChars(string str)
        {
            StringBuilder sb = new StringBuilder();
            char[] chares = str.ToCharArray();
            for (int pos = 0; pos < chares.Length; pos++)
            {
                sb.AppendLine($"{pos:D3}| {chares[pos]}");
            }
            return sb.ToString();
        }

        public string TraceBytes(byte[] valor)
        {
            StringBuilder sb = new StringBuilder();
            if (valor is byte[] datos && datos.Length > 0)
            {
                sb.AppendLine(string.Join(" ", datos.Take(10).Select(b => b.ToString("X2"))));
            }
            return sb.ToString();
        }

        public string TraceSizeBytes(object obj)
        {
            StringBuilder sb = new StringBuilder();
            using (var stream = new MemoryStream())
            {
                //No se recomienda el uso de BinaryFormatter por seguridad, ojo
                //por esas razones se hace uso solo dentro de DEBUG
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(stream, obj);

                long size = stream.Length;
                long kb = size / 1024;
                long mb = kb / 1024;
                long gb = mb / 1024;

                sb.AppendLine($"SIZE IN {obj.GetType()}");
                sb.AppendLine($"Bytes......: {size,12:N0}");
                sb.AppendLine($"KiloBytes..: {kb,12:N0}");
                sb.AppendLine($"MegaBytes..: {mb,12:N0}");
                sb.AppendLine($"GigaBytes..: {gb,12:N0}");

            }
            return sb.ToString();
        }

        public string TraceXml<T>(T obj)
        {
            StringBuilder sb = new StringBuilder();
            var serializer = new XmlSerializer(typeof(T));
            var settings = new XmlWriterSettings
            {
                Indent = true,
                Encoding = Encoding.UTF8,
                OmitXmlDeclaration = false
            };

            using (var sw = new StringWriter())
            using (var writer = XmlWriter.Create(sw, settings))
            {
                serializer.Serialize(writer, obj);
                sb.Append(sw.ToString());
            }
            return sb.ToString();
        }

        public string TraceXml<T>(T Tclass, bool indent = false, bool omit_declaration = true)
        {
            StringBuilder sb = new StringBuilder();
            //no se usa StringWriter produce UTF-16
            var serializer = new XmlSerializer(typeof(T));

            var settings = new XmlWriterSettings
            {
                Encoding = new UTF8Encoding(false),//evita el BOM
                Indent = indent,
                OmitXmlDeclaration = omit_declaration,
            };

            var ns = new XmlSerializerNamespaces();
            ns.Add("", "");

            using (var ms = new MemoryStream())
            using (var writer = XmlWriter.Create(ms, settings))
            {
                serializer.Serialize(writer, Tclass, ns);
                sb.Append(Encoding.UTF8.GetString(ms.ToArray()));
                return sb.ToString();
            }
        }

        public string TraceException(Exception e, string name = "")
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Exception {name} {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n");
            sb.AppendLine($"TIPO...{e.GetType().FullName}");
            sb.AppendLine($"MENSAJE...{e.Message}");
            sb.AppendLine($"Pila:{e.StackTrace}");
            if (e.InnerException != null)
            {
                sb.AppendLine($"INTERNA: \n {e.InnerException.Message}");
            }

            return sb.ToString();
        }

    }
}
