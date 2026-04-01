using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;

namespace MHX
{
    /// <summary>
    /// NX3 Component Excel Import/Export (ClosedXML 기반, 라이선스 프리)
    /// NuGet: ClosedXML
    /// </summary>
    public static class Nx3Excel
    {
        // =========================================================
        // Public API (Multi-Sheet)
        // =========================================================

        /// <summary>
        /// 하나의 엑셀(.xlsx)에 6개 시트(Wire/Resistor/Thermistor/Diode/Capacitor/Custom)로 저장
        /// - 숫자/DateTime은 타입 유지
        /// - enum은 문자열(이름) 저장
        /// - 대용량(10만+) 고려: 리플렉션 캐시 + 최소 스타일
        /// </summary>
        /// <param name="xlsxPath">저장할 xlsx 경로</param>
        /// <param name="sf">현재 데이터</param>
        /// <param name="progress">(done,total,phase) 진행률 콜백</param>
        public static void ExportWorkbook(string xlsxPath, nFile sf, Action<int, int, string>? progress = null)
        {
            if (sf == null) throw new ArgumentNullException(nameof(sf));

            Directory.CreateDirectory(Path.GetDirectoryName(xlsxPath) ?? ".");

            using var wb = new XLWorkbook();

            // 전체 행 수 합산(대략)
            int total = (sf.wlist?.Count ?? 0)
                        + (sf.rlist?.Count ?? 0)
                        + (sf.thlist?.Count ?? 0)
                        + (sf.dlist?.Count ?? 0)
                        + (sf.clist?.Count ?? 0)
                        + (sf.culist?.Count ?? 0);

            int done = 0;
            progress?.Invoke(done, Math.Max(1, total), "Export");

            done += WriteSheetFast(wb, "Wire", sf.wlist, done, total, progress);
            done += WriteSheetFast(wb, "Resistor", sf.rlist, done, total, progress);
            done += WriteSheetFast(wb, "Thermistor", sf.thlist, done, total, progress);
            done += WriteSheetFast(wb, "Diode", sf.dlist, done, total, progress);
            done += WriteSheetFast(wb, "Capacitor", sf.clist, done, total, progress);
            done += WriteSheetFast(wb, "Custom", sf.culist, done, total, progress);

            wb.SaveAs(xlsxPath);
            progress?.Invoke(Math.Max(1, total), Math.Max(1, total), "Export");
        }

        /// <summary>
        /// 엑셀(.xlsx)에서 6개 시트를 읽어 sf에 반영
        /// - enum 문자열/숫자 모두 허용
        /// - nullable 빈값이면 null
        /// - DateTime: 셀 DateTime / OADate(숫자) / 문자열 모두 처리
        /// - Import 후 sf.components 및 타입별 리스트 자동 동기화(= AddComponent 사용)
        /// </summary>
        public static void ImportWorkbook(string xlsxPath, nFile sf, Action<int, int, string>? progress = null)
        {
            if (sf == null) throw new ArgumentNullException(nameof(sf));

            using var wb = new XLWorkbook(xlsxPath);

            // 먼저 각 시트별 row count를 합산(UsedRange 기반)
            int total = 0;
            total += GetDataRowCount(wb, "Wire");
            total += GetDataRowCount(wb, "Resistor");
            total += GetDataRowCount(wb, "Thermistor");
            total += GetDataRowCount(wb, "Diode");
            total += GetDataRowCount(wb, "Capacitor");
            total += GetDataRowCount(wb, "Custom");

            int done = 0;
            progress?.Invoke(done, Math.Max(1, total), "Import");

            // 기존 데이터 클리어(components + 타입 리스트)
            sf.components.Clear();
            sf.RebuildTypedListsFromComponents(); // typed clear

            // 읽어서 AddComponent로 동기화
            done += ReadAndAdd<Wire>(wb, "Wire", sf, done, total, progress);
            done += ReadAndAdd<Resistor>(wb, "Resistor", sf, done, total, progress);
            done += ReadAndAdd<Thermistor>(wb, "Thermistor", sf, done, total, progress);
            done += ReadAndAdd<Diode>(wb, "Diode", sf, done, total, progress);
            done += ReadAndAdd<Capacitor>(wb, "Capacitor", sf, done, total, progress);
            done += ReadAndAdd<Custom>(wb, "Custom", sf, done, total, progress);

            progress?.Invoke(Math.Max(1, total), Math.Max(1, total), "Import");
        }

        // =========================================================
        // Backward compatibility (single sheet "Components")
        // =========================================================
        // 공통 컬럼 + 타입별 컬럼(필요시 추가 가능)
        private static readonly string[] Headers =
        {
            "Type","Name","FCard","FPin","SCard","SPin","Tolerance",
            "WireColor","RValue","RUnit",
            "ThRMin","ThRMinUnit","ThRMax","ThRMaxUnit",
            "DiodeVf_mV",
            "CapCValue","CapUnit",
            "CustomVolt","CustomCurrentIndex",
            "Description"
        };

        public static void ExportComponents(string xlsxPath, IEnumerable<ComponentBase> components)
        {
            if (components == null) components = Enumerable.Empty<ComponentBase>();

            Directory.CreateDirectory(Path.GetDirectoryName(xlsxPath) ?? ".");

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Components");

            // Header
            for (int c = 0; c < Headers.Length; c++)
                ws.Cell(1, c + 1).Value = Headers[c];

            int row = 2;
            foreach (var comp in components)
            {
                ws.Cell(row, 1).Value = comp.ComponentType;
                ws.Cell(row, 2).Value = comp.Name;
                ws.Cell(row, 3).Value = comp.FCard;
                ws.Cell(row, 4).Value = comp.FPin;
                ws.Cell(row, 5).Value = comp.SCard;
                ws.Cell(row, 6).Value = comp.SPin;
                ws.Cell(row, 7).Value = comp.Tolerance;

                // type specific
                if (comp is Wire w)
                {
                    ws.Cell(row, 8).Value = w.WireColor;
                    ws.Cell(row, 9).Value = w.RValue;
                    ws.Cell(row, 10).Value = w.UnitValue;
                }
                else if (comp is Resistor r)
                {
                    ws.Cell(row, 9).Value = r.RValue;
                    ws.Cell(row, 10).Value = r.UnitValue;
                }
                else if (comp is Thermistor th)
                {
                    ws.Cell(row, 11).Value = th.RMin;
                    ws.Cell(row, 12).Value = th.RUnitMin;
                    ws.Cell(row, 13).Value = th.RMax;
                    ws.Cell(row, 14).Value = th.RUnitMax;
                }
                else if (comp is Diode d)
                {
                    ws.Cell(row, 15).Value = d.Vf_mV;
                }
                else if (comp is Capacitor cap)
                {
                    ws.Cell(row, 16).Value = cap.CValue;
                    ws.Cell(row, 17).Value = cap.UnitValue;
                }
                else if (comp is Custom cu)
                {
                    ws.Cell(row, 18).Value = cu.Volt;
                    ws.Cell(row, 19).Value = cu.CurrentIndex;
                }

                ws.Cell(row, 20).Value = string.IsNullOrWhiteSpace(comp.Description)
                    ? comp.BuildDescription()
                    : comp.Description;

                row++;
            }

            ws.Range(1, 1, Math.Max(1, row - 1), Headers.Length).SetAutoFilter();
            ws.Columns().AdjustToContents();
            wb.SaveAs(xlsxPath);
        }

        public static List<ComponentBase> ImportComponents(string xlsxPath)
        {
            var result = new List<ComponentBase>();

            using var wb = new XLWorkbook(xlsxPath);
            var ws = wb.Worksheets.FirstOrDefault(w => string.Equals(w.Name, "Components", StringComparison.OrdinalIgnoreCase))
                     ?? wb.Worksheet(1);

            int row = 2;
            while (!ws.Cell(row, 1).IsEmpty())
            {
                string type = ws.Cell(row, 1).GetString().Trim();
                string name = ws.Cell(row, 2).GetString().Trim();

                byte fCard = ToByte(ws.Cell(row, 3),0);
                byte fPin = ToByte(ws.Cell(row, 4),0);
                byte sCard = ToByte(ws.Cell(row, 5),0);
                byte sPin = ToByte(ws.Cell(row, 6),0);
                byte tol = ToByte(ws.Cell(row, 7), 0);

                var comp = CreateByType(type);
                comp.Name = name;
                comp.FCard = fCard;
                comp.FPin = fPin;
                comp.SCard = sCard;
                comp.SPin = sPin;
                comp.Tolerance = tol;

                // type specific
                if (comp is Wire w)
                {
                    w.WireColor = ws.Cell(row, 8).GetString();
                    w.RValue = (float)ToDouble(ws.Cell(row, 9));
                    w.UnitValue = ToByte(ws.Cell(row, 10), 1);
                }
                else if (comp is Resistor r)
                {
                    r.RValue = (float)ToDouble(ws.Cell(row, 9));
                    r.UnitValue = ToByte(ws.Cell(row, 10), 1);
                }
                else if (comp is Thermistor th)
                {
                    th.RMin = (float)ToDouble(ws.Cell(row, 11));
                    th.RUnitMin = ToByte(ws.Cell(row, 12), 1);
                    th.RMax = (float)ToDouble(ws.Cell(row, 13));
                    th.RUnitMax = ToByte(ws.Cell(row, 14), 1);
                }
                else if (comp is Diode d)
                {
                    d.Vf_mV = ToUShort(ws.Cell(row, 15));
                }
                else if (comp is Capacitor cap)
                {
                    cap.CValue = (float)ToDouble(ws.Cell(row, 16));
                    cap.UnitValue = ToByte(ws.Cell(row, 17), 2);
                }
                else if (comp is Custom cu)
                {
                    cu.Volt = (float)ToDouble(ws.Cell(row, 18));
                    cu.CurrentIndex = ToByte(ws.Cell(row, 19), 6);
                }

                comp.Description = ws.Cell(row, 20).GetString();
                if (string.IsNullOrWhiteSpace(comp.Description))
                    comp.Description = comp.BuildDescription();

                result.Add(comp);
                row++;
            }

            return result;
        }

        private static ComponentBase CreateByType(string type)
        {
            switch (type)
            {
                case "Wire": return new Wire();
                case "Resistor": return new Resistor();
                case "Thermistor": return new Thermistor();
                case "Diode": return new Diode();
                case "Capacitor": return new Capacitor();
                case "Custom": return new Custom();
                default:
                    // 알 수 없는 타입은 Custom으로 흡수
                    return new Custom { Description = $"UnknownType={type}" };
            }
        }

        private static ushort ToUShort(IXLCell cell)
        {
            if (cell.DataType == XLDataType.Number)
            {
                var d = cell.GetDouble();
                if (d < 0) return 0;
                if (d > ushort.MaxValue) return ushort.MaxValue;
                return (ushort)d;
            }

            var s = cell.GetString().Trim();
            if (ushort.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v))
                return v;

            if (ushort.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out v))
                return v;

            return 0;
        }

        private static byte ToByte(IXLCell cell, byte defaultValue)
        {
            if (cell.DataType == XLDataType.Number)
            {
                var d = cell.GetDouble();
                if (d < byte.MinValue) return byte.MinValue;
                if (d > byte.MaxValue) return byte.MaxValue;
                return (byte)d;
            }

            var s = cell.GetString().Trim();
            if (byte.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v))
                return v;

            if (byte.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out v))
                return v;

            return defaultValue;
        }

        private static double ToDouble(IXLCell cell)
        {
            if (cell.DataType == XLDataType.Number)
                return cell.GetDouble();

            var s = cell.GetString().Trim();
            if (double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v))
                return v;

            if (double.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out v))
                return v;

            return 0;
        }

        // =========================================================
        // Multi-sheet internals
        // =========================================================

        private static readonly ConcurrentDictionary<Type, PropertyInfo[]> PropsCache = new();
        private static PropertyInfo[] GetProps(Type t)
            => PropsCache.GetOrAdd(t, _ => t.GetProperties(BindingFlags.Instance | BindingFlags.Public));

        private static int WriteSheetFast<T>(XLWorkbook wb, string sheetName, List<T> list,
            int doneBase, int total, Action<int, int, string>? progress)
        {
            var ws = wb.Worksheets.Add(sheetName);
            if (list == null || list.Count == 0)
                return 0;

            var props = GetProps(typeof(T));

            // Header
            for (int c = 0; c < props.Length; c++)
            {
                ws.Cell(1, c + 1).SetValue(props[c].Name);
                ws.Cell(1, c + 1).Style.Font.Bold = true;
            }

            int reportEvery = 500; // UI 갱신 간격(너무 자주 하면 느림)

            for (int r = 0; r < list.Count; r++)
            {
                var item = list[r]!;
                int row = r + 2;

                for (int c = 0; c < props.Length; c++)
                {
                    object? v = props[c].GetValue(item);
                    if (v == null)
                    {
                        ws.Cell(row, c + 1).Clear();
                        continue;
                    }

                    var t = Nullable.GetUnderlyingType(props[c].PropertyType) ?? props[c].PropertyType;

                    var cell = ws.Cell(row, c + 1);

                    if (t.IsEnum)
                        cell.SetValue(v.ToString() ?? "");
                    else if (t == typeof(DateTime))
                        cell.SetValue((DateTime)v);
                    else if (t == typeof(bool))
                        cell.SetValue((bool)v);
                    else if (IsNumericType(t))
                    {
                        // ClosedXML 최신 버전에서는 IXLCell.Value가 XLCellValue라 object를 직접 대입 불가
                        // 숫자는 명시적으로 double/decimal로 넣어 '숫자 셀'로 저장
                        if (t == typeof(decimal))
                            cell.SetValue(Convert.ToDecimal(v, CultureInfo.InvariantCulture));
                        else
                            cell.SetValue(Convert.ToDouble(v, CultureInfo.InvariantCulture));
                    }
                    else
                        cell.SetValue(v.ToString() ?? "");
                }

                if (progress != null)
                {
                    int done = doneBase + (r + 1);
                    if ((r + 1) % reportEvery == 0 || r + 1 == list.Count)
                        progress(done, Math.Max(1, total), $"Export:{sheetName}");
                }
            }

            // DateTime 컬럼 포맷 최소 적용(열 단위)
            for (int c = 0; c < props.Length; c++)
            {
                var t = Nullable.GetUnderlyingType(props[c].PropertyType) ?? props[c].PropertyType;
                if (t == typeof(DateTime))
                    ws.Column(c + 1).Style.DateFormat.Format = "yyyy-MM-dd HH:mm:ss";
            }

            // 대용량이면 AdjustToContents가 느릴 수 있으니 필요 시 주석 처리
            ws.Columns().AdjustToContents();
            ws.Range(1, 1, list.Count + 1, props.Length).SetAutoFilter();

            return list.Count;
        }

        private static int ReadAndAdd<T>(XLWorkbook wb, string sheetName, nFile sf,
            int doneBase, int total, Action<int, int, string>? progress)
            where T : ComponentBase, new()
        {
            if (!wb.Worksheets.Contains(sheetName)) return 0;
            var ws = wb.Worksheet(sheetName);
            var used = ws.RangeUsed();
            if (used == null) return 0;

            int firstRow = used.RangeAddress.FirstAddress.RowNumber;
            int firstCol = used.RangeAddress.FirstAddress.ColumnNumber;
            int lastRow = used.RangeAddress.LastAddress.RowNumber;
            int lastCol = used.RangeAddress.LastAddress.ColumnNumber;

            // header map (propName -> col)
            var headerMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int c = firstCol; c <= lastCol; c++)
            {
                var name = ws.Cell(firstRow, c).GetString()?.Trim();
                if (!string.IsNullOrEmpty(name) && !headerMap.ContainsKey(name))
                    headerMap[name] = c;
            }

            var props = GetProps(typeof(T));
            int count = 0;
            int reportEvery = 500;

            for (int r = firstRow + 1; r <= lastRow; r++)
            {
                if (ws.Cell(r, firstCol).IsEmpty()) break;

                var obj = new T();

                foreach (var p in props)
                {
                    if (!p.CanWrite) continue;
                    if (!headerMap.TryGetValue(p.Name, out int col)) continue;

                    var cell = ws.Cell(r, col);
                    object? raw = cell.Value;

                    object? converted = ExcelConvertEx.ConvertToType(raw, p.PropertyType);
                    try
                    {
                        if (converted == null && p.PropertyType.IsValueType && Nullable.GetUnderlyingType(p.PropertyType) == null)
                            continue;
                        p.SetValue(obj, converted);
                    }
                    catch
                    {
                        // ignore per-cell conversion errors
                    }
                }

                if (string.IsNullOrWhiteSpace(obj.Description))
                    obj.Description = obj.BuildDescription();

                sf.AddComponent(obj);
                count++;

                if (progress != null)
                {
                    int done = doneBase + count;
                    if (count % reportEvery == 0 || r == lastRow)
                        progress(done, Math.Max(1, total), $"Import:{sheetName}");
                }
            }

            return count;
        }

        private static int GetDataRowCount(XLWorkbook wb, string sheetName)
        {
            if (!wb.Worksheets.Contains(sheetName)) return 0;
            var ws = wb.Worksheet(sheetName);
            var used = ws.RangeUsed();
            if (used == null) return 0;
            int firstRow = used.RangeAddress.FirstAddress.RowNumber;
            int lastRow = used.RangeAddress.LastAddress.RowNumber;
            return Math.Max(0, lastRow - firstRow);
        }

        private static bool IsNumericType(Type t)
            => t == typeof(sbyte) || t == typeof(byte) || t == typeof(short) || t == typeof(ushort)
               || t == typeof(int) || t == typeof(uint) || t == typeof(long) || t == typeof(ulong)
               || t == typeof(float) || t == typeof(double) || t == typeof(decimal);

        private static class ExcelConvertEx
        {
            public static object? ConvertToType(object? raw, Type targetType)
            {
                if (raw == null) return GetDefaultOrNull(targetType);

                if (raw is XLCellValue xlv)
                {
                    if (xlv.IsBlank) return GetDefaultOrNull(targetType);

                    // XLCellValue에는 Value가 없음 → 타입별 getter 사용
                    if (xlv.IsText) raw = xlv.GetText();
                    else if (xlv.IsNumber) raw = xlv.GetNumber();
                    else if (xlv.IsDateTime) raw = xlv.GetDateTime();
                    else if (xlv.IsBoolean) raw = xlv.GetBoolean();
                    else if (xlv.IsError) raw = xlv.ToString();   // 에러 값은 문자열로
                    else raw = xlv.ToString();
                }

                if (raw is string s)
                {
                    s = s.Trim();
                    if (string.IsNullOrEmpty(s)) return GetDefaultOrNull(targetType);
                    raw = s;
                }

                var nonNullType = Nullable.GetUnderlyingType(targetType) ?? targetType;

                if (raw != null && nonNullType.IsInstanceOfType(raw))
                    return raw;

                if (nonNullType.IsEnum)
                {
                    if (raw is string es)
                    {
                        if (long.TryParse(es, NumberStyles.Integer, CultureInfo.InvariantCulture, out var enumNum))
                            return Enum.ToObject(nonNullType, enumNum);
                        return Enum.Parse(nonNullType, es, ignoreCase: true);
                    }
                    if (IsNumericObject(raw))
                    {
                        var l = Convert.ToInt64(raw, CultureInfo.InvariantCulture);
                        return Enum.ToObject(nonNullType, l);
                    }
                }

                if (nonNullType == typeof(DateTime))
                {
                    if (raw is double d) return DateTime.FromOADate(d);
                    if (raw is int i) return DateTime.FromOADate(i);
                    if (raw is string ds)
                    {
                        if (DateTime.TryParse(ds, CultureInfo.CurrentCulture, DateTimeStyles.None, out var dt) ||
                            DateTime.TryParse(ds, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                            return dt;
                        if (double.TryParse(ds, NumberStyles.Float, CultureInfo.InvariantCulture, out var dd))
                            return DateTime.FromOADate(dd);
                    }
                }

                if (nonNullType == typeof(int)) return ToInt(raw);
                if (nonNullType == typeof(short)) return (short)ToInt(raw);
                if (nonNullType == typeof(long)) return ToLong(raw);
                if (nonNullType == typeof(float)) return (float)ToDouble(raw);
                if (nonNullType == typeof(double)) return ToDouble(raw);
                if (nonNullType == typeof(decimal)) return ToDecimal(raw);
                if (nonNullType == typeof(bool)) return ToBool(raw);

                if (nonNullType == typeof(string)) return raw.ToString();

                try
                {
                    return Convert.ChangeType(raw, nonNullType, CultureInfo.InvariantCulture);
                }
                catch
                {
                    return GetDefaultOrNull(targetType);
                }
            }

            private static object? GetDefaultOrNull(Type t)
            {
                if (Nullable.GetUnderlyingType(t) != null) return null;
                if (!t.IsValueType) return null;
                return Activator.CreateInstance(t);
            }

            private static bool IsNumericObject(object v)
                => v is sbyte or byte or short or ushort or int or uint or long or ulong or float or double or decimal;

            private static int ToInt(object raw)
            {
                if (raw is string s)
                {
                    s = s.Replace(",", "");
                    if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i)) return i;
                    if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var d)) return (int)d;
                }
                return Convert.ToInt32(raw, CultureInfo.InvariantCulture);
            }

            private static long ToLong(object raw)
            {
                if (raw is string s)
                {
                    s = s.Replace(",", "");
                    if (long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i)) return i;
                    if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var d)) return (long)d;
                }
                return Convert.ToInt64(raw, CultureInfo.InvariantCulture);
            }

            private static double ToDouble(object raw)
            {
                if (raw is string s)
                {
                    s = s.Replace(",", "");
                    if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var d)) return d;
                    if (double.TryParse(s, NumberStyles.Float, CultureInfo.CurrentCulture, out d)) return d;
                }
                return Convert.ToDouble(raw, CultureInfo.InvariantCulture);
            }

            private static decimal ToDecimal(object raw)
            {
                if (raw is string s)
                {
                    s = s.Replace(",", "");
                    if (decimal.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var d)) return d;
                    if (decimal.TryParse(s, NumberStyles.Float, CultureInfo.CurrentCulture, out d)) return d;
                }
                return Convert.ToDecimal(raw, CultureInfo.InvariantCulture);
            }

            private static bool ToBool(object raw)
            {
                if (raw is string s)
                {
                    s = s.Trim().ToLowerInvariant();
                    if (s is "1" or "true" or "y" or "yes" or "on") return true;
                    if (s is "0" or "false" or "n" or "no" or "off") return false;
                }
                if (IsNumericObject(raw)) return Convert.ToInt32(raw, CultureInfo.InvariantCulture) != 0;
                return Convert.ToBoolean(raw, CultureInfo.InvariantCulture);
            }
        }
    }
}
