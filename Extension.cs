// Copyright (c) 2026 J-Alz
// This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
// If a copy of the MPL was not distributed with this file, You can obtain one at https://mozilla.org/MPL/2.0/.

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace TraceDebug
{
    public static class Extension
    {
        public static string _env = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        public static string _path = Path.Combine(_env,"Debug");

        private static void CreateDocument(string name, string content, bool reset)
        {
            Directory.CreateDirectory(_path);
            string path = Path.Combine(_path, $"{name}.log");

            if (reset)
            {
                File.Delete(path);
            }

            if (!File.Exists(path))
            {
                File.Create(path).Dispose();
            }

            File.AppendAllText(path, content);

            //Se puede usar FileWriteAllText para escribir una sola el texto. ojo
        }

        //Data
        public static void TraceRows(this DataRow[] rows, bool reset = true)
        {
            string content = new Core().TraceRows(rows);
            CreateDocument("DATA",content,reset);
        } 

        public static void TraceRow(this DataRow row, bool reset = true)
        {
            string content = new Core().TraceRow(row);
            CreateDocument("DATA", content, reset);
        } 

        public static void TraceTable(this DataTable dt, bool reset = true)
        {
            string content = new Core().TraceTable(dt);
            CreateDocument("DATA", content, reset);
        } 

        public static void TraceSet(this DataSet ds,bool reset = true)
        {
            string content = new Core().TraceSet(ds);
            CreateDocument("DATA", content, reset);
        }

        public static void TraceReader(this IDataReader dr,bool reset = true)
        {
            string content = new Core().TraceReader(dr);
            CreateDocument("DATA", content, reset);
        } 

        //Exception
        public static void TraceException(this Exception e,bool reset = true)
        {
            string content = new Core().TraceException(e);
            CreateDocument("EXCEPTION", content, reset);
        } 

        //Types
        public static void TraceString(this string str,bool reset = true)
        {
            string content = new Core().TraceLines(str);
            CreateDocument("TYPES", content, reset);
        } 

        public static void TraceChars(this string str,bool reset = true)
        {
            string content = new Core().TraceChars(str);
            CreateDocument("TYPES", content, reset);
        } 

        public static void TraceBytes(this byte[] bytes,bool reset = true)
        {
            string content = new Core().TraceBytes(bytes);
            CreateDocument("TYPES", content, reset);
        } 

        public static void TraceSizeBytes(this object obj,bool reset = true)
        {
            string content = new Core().TraceSizeBytes(obj);
            CreateDocument("TYPES", content, reset);
        } 

        //Collections
        public static void TraceArray(this object[] array,bool reset = true)
        {
            string content = new Core().TraceArray(array);
            CreateDocument("COLLECTIONS", content, reset);
        }

        public static void TraceListT<T>(List<T> list, bool reset = true) where T : class
        {
            string content = new Core().TraceList(list);
            CreateDocument("COLLECTIONS", content, reset);
        }

        public static void TraceListObject(List<object> list,bool reset = true)
        {
            string content = new Core().TraceList(list);
            CreateDocument("COLLECTIONS", content, reset);
        }

        public static void TraceListString(List<string> list,bool reset = true)
        {
            string content = new Core().TraceList(list);
            CreateDocument("COLLECTIONS", content, reset);
        }

        //XML
        public static void TraceXml<T>(T obj,bool reset = true)
        {
            string content = new Core().TraceXml(obj);
            CreateDocument("RESULT", content, reset);
        }

        public static void TraceXml<T>(T Tclass, bool reset = true,bool indent = false, bool omit_declaration = true)
        {
            string content = new Core().TraceXml(Tclass,indent,omit_declaration);
            CreateDocument("RESULT", content, reset);
        }

        //Models
        public static void TraceModelList<T>(this List<T> list,bool reset = true)
        {
            string content = new Core().DumpLineList(list.Select(x => (object)x).ToList());
            CreateDocument("MODELS", content, reset);
        }

        public static void TraceModel(this object model,bool reset = true)
        {
            string content = new Core().DumpObj(model);
            CreateDocument("MODELS", content, reset);
        }

    }
}
