using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;

namespace HCML.Utility
{
    public static class Expr
    {

        public static string ValueLikeParameter(string value)
        {
            string expr  = string.Empty;
            expr = String.Concat("'%", Uri.EscapeDataString(value.Replace("'", "''")), "%'");
            return expr;
        }
        /// <summary>
        /// Format value to suitable expression format.
        /// </summary>
        public static string Value(object value)
        {
            string expr = string.Empty;
            if (Expr.IsNull(value))
            {
                expr = "null";
            }
            else if (value is string)
            {
                expr = (string)value;
                expr = String.Concat("'", expr.Replace("'", "''"), "'");
            }
            else if (value is DateTime)
            {
                DateTime timeValue = (DateTime)value;
                expr = String.Concat("#", timeValue.ToString("yyyy-MM-dd HH\\:mm\\:ss.fff"), "#");
            }
            else if (value is decimal)//per Jeremy emial on 10/2/2008
                expr = ((decimal)value).ToString(System.Globalization.CultureInfo.InvariantCulture);
            else if (value is double)//per Jeremy emial on 10/2/2008
                expr = ((double)value).ToString(System.Globalization.CultureInfo.InvariantCulture);
            else
            {
                expr = value.ToString();
            }
            return expr;
        }

        public static string Value(string value, Type type)
        {
            return Value(value, type, true);
        }

        public static string Value(string value, Type type, bool emptyIsNull)
        {
            string expr = string.Empty;
            if (string.IsNullOrEmpty(value) || value == "<null>")
            {
                if (!emptyIsNull && value == string.Empty && type == typeof(string))
                    expr = "''";
                else
                    expr = "null";
            }
            else if (type == typeof(string))
            {
                expr = String.Concat("'", value.Replace("'", "''"), "'");
            }
            else if (type == typeof(DateTime))
            {
                DateTime timeValue;
                if (DateTime.TryParse(value, out timeValue))
                    expr = String.Concat("#", timeValue.ToString("yyyy-MM-dd HH\\:mm\\:ss.fff"), "#");
                else
                    expr = value;
            }
            else
            {
                expr = value;
            }
            return expr;
        }

        /// <summary>
        /// Converts all of your arguments into the proper expression format.
        /// </summary>
        /// <example>
        /// <code>
        /// string filter = Expr.Format("position = {0} AND begtime > {1}", position, begtime);
        /// </code>
        /// </example>
        /// <remarks>Authored By: Kris McGinnes</remarks>
        public static string Format(string format, params object[] args)
        {
            List<string> strArgs = new List<string>();
            foreach (object arg in args)
            {
                if (arg is Array)
                {
                    object[] objArray = arg as object[];
                    if (objArray != null)
                    {
                        for (int i = 0; i < objArray.Length; i++)
                            objArray[i] = Expr.Value(objArray[i]);
                        strArgs.Add(string.Join(",", (string[])objArray));
                    }
                }
                else
                    strArgs.Add(Expr.Value(arg));
            }
            return string.Format(format, (object[])strArgs.ToArray());
        }

        public static string ToString(this object value, string formatString)
        {
            if (Expr.IsNull(value))
                return "";
            else if (string.IsNullOrEmpty(formatString))
                return value.ToString();
            else if (value is string)
                return (string)value;
            else if (value is DateTime)
                return ((DateTime)value).ToString(formatString);
            else if (Expr.IsNumericValue(value))
                return Convert.ToDouble(value).ToString(formatString);
            else
                return value.ToString();
        }

        public static string ToDbValue(object value)//req311183
        {
            string dbValue = default(string);
            if (Expr.IsNull(value))
            {
                dbValue = string.Empty;
            }
            else if (value is string)
            {
                dbValue = (string)value;
            }
            else if (value is DateTime)
            {
                DateTime timeValue = (DateTime)value;
                dbValue = timeValue.ToString("yyyy-MM-dd HH\\:mm\\:ss.fff");
            }
            else if (value is decimal)//per Jeremy emial on 10/2/2008
                dbValue = ((decimal)value).ToString(System.Globalization.CultureInfo.InvariantCulture);
            else if (value is double)//per Jeremy emial on 10/2/2008
                dbValue = ((double)value).ToString(System.Globalization.CultureInfo.InvariantCulture);
            else
            {
                dbValue = value.ToString();
            }
            return dbValue;
        }

        public static string PascalCase(string value)
        {
            value = value.Trim();
            if (value.Length == 0) return value;
            string pascal = value.Substring(0, 1).ToUpper() + value.Substring(1).ToLower();
            return pascal;
        }


        public static string CamelCase(string value)
        {
            value = value.Trim();
            if (value.Length == 0) return value;
            string camel = value.Substring(0, 1).ToLower() + value.Substring(1);
            return camel;
        }

        /// <summary>
        /// Convert string to LowerCase.
        /// </summary>
        public static string Lower(string strParam)
        {
            return strParam.ToLower();
        }

        /// <summary>
        /// Convert string to UpperCase.
        /// </summary>
        public static string Upper(string strParam)
        {
            return strParam.ToUpper();
        }

        /// <summary>
        /// Convert string to ProperCase.
        /// </summary>
        public static string PCase(string strParam)
        {
            string strProper = strParam.Substring(0, 1).ToUpper();
            strParam = strParam.Substring(1).ToLower();
            string strPrev = "";

            for (int iIndex = 0; iIndex < strParam.Length; iIndex++)
            {
                if (iIndex > 1)
                {
                    strPrev = strParam.Substring(iIndex - 1, 1);
                }
                if (strPrev.Equals(" ") ||
                    strPrev.Equals("\t") ||
                    strPrev.Equals("\n") ||
                    strPrev.Equals("."))
                {
                    strProper += strParam.Substring(iIndex, 1).ToUpper();
                }
                else
                {
                    strProper += strParam.Substring(iIndex, 1);
                }
            }
            return strProper;
        }

        /// <summary>
        /// Function to Reverse the string.
        /// </summary>
        public static string Reverse(string strParam)
        {
            return strParam.Length == 1 ? strParam : Reverse(strParam.Substring(1)) + strParam.Substring(0, 1);
        }

        /// <summary>
        /// Function to Test for Palindrome.
        /// </summary>
        public static bool IsPalindrome(string strParam)
        {
            int iLength, iHalfLen;
            iLength = strParam.Length - 1;
            iHalfLen = iLength / 2;
            for (int iIndex = 0; iIndex <= iHalfLen; iIndex++)
            {
                if (strParam.Substring(iIndex, 1) != strParam.Substring(iLength - iIndex, 1))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Function to get string from beginning.
        /// </summary>
        public static string Left(string strParam, int iLen)
        {
            return iLen > 0 ? strParam.Substring(0, iLen) : strParam;
        }

        /// <summary>
        /// Function to get string from end.
        /// </summary>
        public static string Right(string strParam, int iLen)
        {
            return iLen > 0 ? strParam.Substring(strParam.Length - iLen, iLen) : strParam;
        }

        /// <summary>
        /// Function to count no.of occurences of Substring in Main string.
        /// </summary>
        public static int CharCount(string strSource, string strToCount)
        {
            int iCount = 0;
            int iPos = strSource.IndexOf(strToCount);
            while (iPos != -1)
            {
                iCount++;
                strSource = strSource.Substring(iPos + 1);
                iPos = strSource.IndexOf(strToCount);
            }
            return iCount;
        }

        /// <summary>
        /// Function to count no.of occurences of Substring in Main string.
        /// </summary>
        public static int CharCount(string strSource, string strToCount, bool IgnoreCase)
        {
            return IgnoreCase ? CharCount(strSource.ToLower(), strToCount.ToLower()) : CharCount(strSource, strToCount);
        }

        /// <summary>
        /// Function Trim the string to contain Single between words.
        /// </summary>
        public static string ToSingleSpace(string strParam)
        {
            int iPosition = strParam.IndexOf("  ");
            return iPosition == -1 ? strParam : ToSingleSpace(strParam.Substring(0, iPosition) + strParam.Substring(iPosition + 1));
        }

        /// <summary>
        /// Function Replace string function.
        /// </summary>
        public static string Replace(string strText, string strFind, string strReplace)
        {
            int iPos = strText.IndexOf(strFind);
            string strReturn = "";
            while (iPos != -1)
            {
                strReturn += strText.Substring(0, iPos) + strReplace;
                strText = strText.Substring(iPos + strFind.Length);
                iPos = strText.IndexOf(strFind);
            }
            if (strText.Length > 0)
                strReturn += strText;
            return strReturn;
        }

        public static void ToLowerName(DataSet ds)
        {
            ds.DataSetName = ds.DataSetName.ToLower();
            foreach (DataTable dt in ds.Tables)
            {
                dt.TableName = dt.TableName.ToLower();
                foreach (DataColumn dc in dt.Columns)
                {
                    dc.ColumnName = dc.ColumnName.ToLower();
                }
            }
        }

        public static bool IsNaturalNumber(String strNumber)
        {
            Regex objNotNaturalPattern = new Regex("[^0-9]");
            Regex objNaturalPattern = new Regex("0*[1-9][0-9]*");

            return !objNotNaturalPattern.IsMatch(strNumber) &&
                objNaturalPattern.IsMatch(strNumber);
        }

        public static bool IsWholeNumber(string strNumber)
        {
            Regex objNotWholePattern = new Regex("[^0-9]");

            return !objNotWholePattern.IsMatch(strNumber);
        }

        public static bool IsInteger(string strNumber)
        {
            Regex objNotIntPattern = new Regex("[^0-9-]");
            Regex objIntPattern = new Regex("^-[0-9]+$|^[0-9]+$");

            return !objNotIntPattern.IsMatch(strNumber) &&
                objIntPattern.IsMatch(strNumber);
        }

        public static bool IsPositiveNumber(string strNumber)
        {
            Regex objNotPositivePattern = new Regex("[^0-9.]");
            Regex objPositivePattern = new Regex("^[.][0-9]+$|[0-9]*[.]*[0-9]+$");
            Regex objTwoDotPattern = new Regex("[0-9]*[.][0-9]*[.][0-9]*");

            return !objNotPositivePattern.IsMatch(strNumber) &&
                objPositivePattern.IsMatch(strNumber) &&
                !objTwoDotPattern.IsMatch(strNumber);
        }

        public static bool IsNumber(string strNumber)
        {
            Regex objNotNumberPattern = new Regex("[^0-9.-]");
            Regex objTwoDotPattern = new Regex("[0-9]*[.][0-9]*[.][0-9]*");
            Regex objTwoMinusPattern = new Regex("[0-9]*[-][0-9]*[-][0-9]*");
            String strValidRealPattern = "^([-]|[.]|[-.]|[0-9])[0-9]*[.]*[0-9]+$";
            String strValidIntegerPattern = "^([-]|[0-9])[0-9]*$";
            Regex objNumberPattern = new Regex("(" + strValidRealPattern + ")|(" + strValidIntegerPattern + ")");

            return !objNotNumberPattern.IsMatch(strNumber) &&
                !objTwoDotPattern.IsMatch(strNumber) &&
                !objTwoMinusPattern.IsMatch(strNumber) &&
                objNumberPattern.IsMatch(strNumber);
        }

        public static bool IsAlpha(string strToCheck)
        {
            Regex objAlphaPattern = new Regex("[^a-zA-Z]");

            return !objAlphaPattern.IsMatch(strToCheck);
        }

        public static bool IsAlphaNumeric(string strToCheck)
        {
            Regex objAlphaNumericPattern = new Regex("[^a-zA-Z0-9]");

            return !objAlphaNumericPattern.IsMatch(strToCheck);
        }

        public static bool IsNull(object o)
        {
            return o == null || o == DBNull.Value;
        }

        public static bool IsEqual(object o1, object o2)
        {
            bool o1Null = IsNull(o1);
            bool o2Null = IsNull(o2);
            if (o1Null && o2Null)
                return true;
            else if (o1Null != o2Null)
                return false;
            else
                return o1.Equals(o2);
        }

        public static bool IsNullOrEmpty(object o)
        {
            return IsNull(o) || o.ToString().Trim().Length == 0;
        }

        public static bool IsNullOrEmptyOrZero(object o)
        {
            return IsNullOrEmpty(o) || (IsNumericValue(o) && Convert.ToDouble(o) == 0.0D);
        }

        public static bool IsEqualWithNull(string s1, string s2)
        {
            bool s1Null = IsNullOrEmpty(s1);
            bool s2Null = IsNullOrEmpty(s2);
            if (s1Null && s2Null)
                return true;
            else if (s1Null != s2Null)
                return false;
            else
                return (s1 == s2);
        }

        public static bool IsNumericValue(object o)
        {
            return IsNumericDataType(o.GetType());
        }

        public static bool IsNumericDataType(Type dataType)
        {
            return (dataType == typeof(int) || dataType == typeof(long) || dataType == typeof(decimal) || dataType == typeof(double));
        }

        public static bool IsNullableType(Type theType)
        {
            return (theType.IsGenericType && theType.GetGenericTypeDefinition().Equals(typeof(Nullable<>)));
        }

        public static Type GetUnderlyingType(Type theType)
        {
            return Expr.IsNullableType(theType) ? Nullable.GetUnderlyingType(theType) : theType;
        }

        public const string TempNamespace = "http://tempuri.org/";

        public const string AdjustUtcPattern = @"(?<DATE>\d{4}-\d{2}-\d{2})(?<TIME>T(\d{2}:\d{2}:\d{2}.\d{7}|\d{2}:\d{2}:\d{2}))(?<TZ>[+-]\d{2}:\d{2})";
        public const string AdjustUtcReplacement = "${DATE}${TIME}";
        public static string AdjustUtcXml(string xmlString)
        {
            return Regex.Replace(xmlString, AdjustUtcPattern, AdjustUtcReplacement);
        }

        public static StringDictionary ParseArguments(string[] Args)
        {
            StringDictionary Parameters = new StringDictionary();
            Regex Spliter = new Regex(@"^-{1,2}|^/|=", RegexOptions.IgnoreCase | RegexOptions.Compiled);//req294751 remove "|:" from "^-{1,2}|^/|=|:"
            Regex Remover = new Regex(@"^['""]?(.*?)['""]?$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
            string Parameter = null;
            string[] Parts;
            foreach (string Txt in Args)
            {
                // Look for new parameters (-,/ or --) and a possible enclosed value (=,:)
                Parts = Spliter.Split(Txt, 3);
                switch (Parts.Length)
                {
                    // Found a value (for the last parameter found (space separator))
                    case 1:
                        if (Parameter != null)
                        {
                            if (!Parameters.ContainsKey(Parameter))
                            {
                                Parts[0] = Remover.Replace(Parts[0], "$1");
                                Parameters.Add(Parameter, Parts[0]);
                            }
                            Parameter = null;
                        }
                        // else Error: no parameter waiting for a value (skipped)
                        break;
                    // Found just a parameter
                    case 2:
                        // The last parameter is still waiting. With no value, set it to true.
                        if (Parameter != null)
                        {
                            if (!Parameters.ContainsKey(Parameter)) Parameters.Add(Parameter, "true");
                        }
                        Parameter = Parts[1];
                        break;
                    // Parameter with enclosed value
                    case 3:
                        // The last parameter is still waiting. With no value, set it to true.
                        if (Parameter != null)
                        {
                            if (!Parameters.ContainsKey(Parameter)) Parameters.Add(Parameter, "true");
                        }
                        Parameter = Parts[1];
                        // Remove possible enclosing characters (",')
                        if (!Parameters.ContainsKey(Parameter))
                        {
                            Parts[2] = Remover.Replace(Parts[2], "$1");
                            Parameters.Add(Parameter, Parts[2]);
                        }
                        Parameter = null;
                        break;
                }
            }
            // In case a parameter is still waiting
            if (Parameter != null)
            {
                if (!Parameters.ContainsKey(Parameter)) Parameters.Add(Parameter, "true");
            }
            return Parameters;
        }

        public static StringDictionary ParseQueryString(string queryString)
        {
            StringDictionary queryDictionary = new StringDictionary();
            queryString = queryString.TrimStart(' ', '?');
            if (!queryString.EndsWith("&")) queryString += "&";
            string expr = "(?<name>[^=&]+)=(?<value>[^&]+)&";
            Regex r = new Regex(expr, RegexOptions.IgnoreCase | RegexOptions.Compiled);
            foreach (Match match in r.Matches(queryString))
            {
                string name = match.Result("${name}");
                string value = match.Result("${value}");
                queryDictionary.Add(name, value);
            }
            return queryDictionary;
        }

        public static string UriPathNoQuery(Uri uri)
        {
            UriBuilder ub = new UriBuilder(uri);
            List<string> segments = new List<string>(ub.Uri.Segments);
            if (!segments[segments.Count - 1].EndsWith("/"))
                segments[segments.Count - 1] = "";
            ub.Path = String.Join("", segments.ToArray());
            ub.Query = "";
            return ub.Uri.AbsoluteUri;
        }

        public static int ParseColumnClause(string columnClause, List<string> columnList)
        {
            columnList.Clear();
            string[] splitclause = columnClause.Split(',');
            int count = 0;
            string columnname = String.Empty;
            foreach (string eachclause in splitclause)
            {
                count += (eachclause.Split('(').Length - 1);
                count -= (eachclause.Split(')').Length - 1);
                columnname += eachclause.Trim();
                if (count > 0)
                    columnname += ",";
                else
                {
                    if (columnname.Length > 0) columnList.Add(columnname);
                    count = 0;
                    columnname = String.Empty;
                }
            }
            return columnList.Count;
        }

        public static bool ParseSelectSql(string selectSql, ref string with, ref string select, ref string from, ref string where, ref string groupBy, ref string having, ref string orderBy)
        {
            selectSql = selectSql.Replace("\n", " ").Replace("\r", " ");
            with = select = from = where = groupBy = having = orderBy = string.Empty;
            int idx = selectSql.ToUpper().IndexOf("SELECT ");
            if (idx >= 0)
            {
                int wIdx = selectSql.ToUpper().IndexOf("WITH ");//case339994
                if (wIdx >= 0 && wIdx < idx)
                {
                    int idx2 = selectSql.ToUpper().IndexOf("SELECT ", idx + 7);
                    if (idx2 >= 0 && idx2 > wIdx)
                    {
                        with = selectSql.Substring(wIdx, idx2 - wIdx);
                        idx = idx2;
                    }
                    else
                    {
                        int idx3 = selectSql.LastIndexOf(')');
                        if (idx3 >= 0)
                            selectSql.Substring(0, idx3);
                        else
                            idx = wIdx;
                    }
                }
                selectSql = selectSql.Substring(idx).Trim();
                idx = selectSql.ToUpper().IndexOf(" ORDER BY ");
                if (idx >= 0)
                {
                    orderBy = selectSql.Substring(idx).Trim();
                    selectSql = selectSql.Substring(0, idx).Trim();
                }
                idx = selectSql.ToUpper().IndexOf(" HAVING ");
                if (idx >= 0)
                {
                    having = selectSql.Substring(idx).Trim();
                    selectSql = selectSql.Substring(0, idx).Trim();
                }
                idx = selectSql.ToUpper().IndexOf(" GROUP BY ");
                if (idx >= 0)
                {
                    groupBy = selectSql.Substring(idx).Trim();
                    selectSql = selectSql.Substring(0, idx).Trim();
                }
                idx = selectSql.ToUpper().IndexOf(" WHERE ");
                if (idx >= 0)
                {
                    where = selectSql.Substring(idx).Trim();
                    selectSql = selectSql.Substring(0, idx).Trim();
                }
                idx = selectSql.ToUpper().IndexOf(" FROM ");
                if (idx >= 0)
                {
                    from = selectSql.Substring(idx).Trim();
                    select = selectSql.Substring(0, idx).Trim();
                }
                return true;
            }
            return false;
        }

        public static object ConvertToType(string value, Type type)
        {
            object convertedValue = null;

            if (string.IsNullOrEmpty(value)) return convertedValue;

            if (type == typeof(string))
            {
                convertedValue = value;
            }
            else if (type == typeof(bool))
            {
                if (value.Equals("1") || value.Equals("true", StringComparison.OrdinalIgnoreCase))//Add IgnoreCase per Case: 341084 templatedefault.view default set to TRUE/FALSE vs. 0/1 (National C ...)
                    convertedValue = true;
                else
                    convertedValue = false;
            }
            else if (type == typeof(DateTime))
            {
                DateTime val;
                if (DateTime.TryParse(value, out val))
                    convertedValue = val;
                else
                    convertedValue = null;
            }
            else if (type == typeof(int))
            {
                //convertedValue = Convert.ToInt32(value);
                int val;
                if (int.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out val))
                    convertedValue = val;
                else
                    convertedValue = null;
            }
            else if (type == typeof(decimal))
            {
                //convertedValue = Convert.ToDecimal(value);
                decimal val;
                if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out val))
                    convertedValue = val;
                else
                    convertedValue = null;
            }
            else if (type == typeof(double))
            {
                //convertedValue = Convert.ToDouble(value);
                double val;
                if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out val))
                    convertedValue = val;
                else
                    convertedValue = null;
            }
            else
                convertedValue = value;

            return convertedValue;
        }

        public static string ParseMethodAndArguments(string script, ref string paramsString)
        {
            var matches = Regex.Match(script, @"\s*(?:\w+\s)*?([A-Za-z0-9_\.\\,\s[\]\<\>]+\s*\[?\]?)\s+(\w+)\s*\(([^\)]*)\)");
            if (matches.Success)
            {
                var methodName = matches.Groups[2].Value;
                paramsString = matches.Groups[3].Value;

                return methodName;
            }
            else
            {
                return "";
            }
        }

        public static List<Tuple<string, Type, object>> ParamStringToTuple(string paramsString)
        {
            var paramsList = new List<Tuple<string, Type, object>>();
            if (paramsString.Length > 2)
            {
                var paramsArray = paramsString.Split(',');
                for (int index = 0; index < paramsArray.Length; index++)
                {
                    paramsArray[index] = paramsArray[index].Trim();
                    var paramSplit = paramsArray[index].Split('=');
                    string val = null;
                    if (paramSplit.Length > 1)
                    {
                        paramsArray[index] = paramSplit[0].Trim();
                        val = paramSplit[1].Trim();
                    }
                    paramSplit = paramsArray[index].Split(' ');
                    string datatype = paramSplit[0];
                    string parameterName = (paramSplit[1].Length > 0) ? paramSplit[1] : paramSplit[2];
                    if (parameterName.Contains("[") && parameterName.Contains("]"))
                    {
                        datatype += parameterName;
                        parameterName = paramSplit[2];
                    }
                    if (!datatype.StartsWith("System.", StringComparison.OrdinalIgnoreCase)) datatype = "System." + datatype;
                    Type type = Type.GetType(datatype, false, true);
                    object arg = ConvertToType(val, type);
                    paramsList.Add(new Tuple<string, Type, object>(parameterName, type, arg));
                }
            }
            return paramsList;
        }

        public static object[] TupleToArgs(List<Tuple<string, Type, object>> args)
        {
            object[] arguments = new object[args.Count];
            for (int i = 0; i < args.Count; i++)
            {
                arguments[i] = args[i].Item3;
            }
            return arguments;
        }

        public static string ToShortGuid(this Guid newGuid)
        {
            string modifiedBase64 = Convert.ToBase64String(newGuid.ToByteArray())
                .Replace('+', '-').Replace('/', '_') // avoid invalid URL characters
                .Substring(0, 22);
            return modifiedBase64;
        }

        public static Guid ParseShortGuid(string shortGuid)
        {
            string base64 = shortGuid.Replace('-', '+').Replace('_', '/') + "==";
            Byte[] bytes = Convert.FromBase64String(base64);
            return new Guid(bytes);
        }
    }
}