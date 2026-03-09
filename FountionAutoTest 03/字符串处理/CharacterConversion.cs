using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Numerics;
using System.Reflection;
using System.Windows.Forms;

namespace HDXPCBAFunctionTest
{
    class CharacterConversion
    {
        #region  字符串转换

        public string ArrayToHexStr(byte[] bytes) // 十六进制数组转换成十六进制字符串   
        {
            string returnstr = "";
            if (bytes != null)
            {
                for (int i = 0; i < bytes.Length; i++)
                {
                    returnstr += bytes[i].ToString("X2");
                }
            }
            return returnstr;
        }

        public byte HexStrToByte(string str)   // 单个十六进制字符串转换成byte 
        {
            byte by = Convert.ToByte(str, 16);
            return by;
        }

        public byte[] IntToArray(string number)  // 十进制转换成byte[]
        {
            int value = Convert.ToInt32(number);
            byte[] intBytes = BitConverter.GetBytes(value);
            Array.Reverse(intBytes); // Because the hex-file is little-endian
            byte[] resultBytes = intBytes;
            return resultBytes;
        }

        public byte[] HexStrToArray(string s) // 十六进制字符串转换成数组
        {
            s = s.Replace(" ", "");
            byte[] buffer = new byte[s.Length / 2];
            for (int i = 0; i < s.Length; i += 2)
            {
                buffer[i / 2] = Convert.ToByte(s.Substring(i, 2), 16);
            }
            return buffer;
        }

        public string ArrayToStr(byte[] bytes) // 数组转换成字符串
        {
            string rdata = Encoding.UTF8.GetString(bytes);
            return rdata;
        }

        public byte[] StrToArray(string str)   // 字符串转换成数组
        {
            byte[] rdata = Encoding.UTF8.GetBytes(str);
            return rdata;
        }

        public long HexStrToInt(string str)  // 字符串转换成长整形
        {
            long num = Int64.Parse(str, System.Globalization.NumberStyles.HexNumber);
            return num;
        }
        public string IntToHexStr(long rdata) // int 类型转变成十六进制字符串
        {
            string s = rdata.ToString("X2");
            return s;
        }

        public string StrToVariableName(object _object, string varName) // 将字符串转变成变量名并获取对应的值
        {
            string varValue = null;
            try
            {
                if (!string.IsNullOrEmpty(varName))
                {

                    var myFieldInfo = _object.GetType().GetField(varName);
                    if (myFieldInfo != null)
                    {
                        if (myFieldInfo.GetValue(_object) != null) varValue = myFieldInfo.GetValue(_object).ToString();

                    }
                }
            }
            catch (Exception ex)
            {
                //(ex.ToString());
                //throw;
            }

            return varValue;
        }
        #endregion

        #region 字符串判断
        /// <summary>
        /// 判断字符串是不是都是数字
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public bool isOrNumber(string str)
        {
            try
            {
                double namber = double.Parse(str);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        /// <summary>
        /// 判断输入的字符串是否只包含数字和英文字母
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool IsNumAndEnCh(string input)
        {
            string pattern = @"^[A-Za-z0-9]+$";

            Regex regex = new Regex(pattern);
            return regex.IsMatch(input);
        }

        #endregion

        #region 字符串截取
        /// <summary>
        /// 字符串截取
        /// </summary>
        /// <param name="strdata">需要截取的字符串</param>
        /// <param name="keyword">截取开始的字符串</param>
        /// <param name="startchar">分割符</param>
        /// <param name="number">需要第几个数据</param>
        /// <returns></returns>
        public string StrSplit(string strdata, string keyword, string startchar, int number)    // 字符串截取  
        {
            string radata = null;
            int nlen = strdata.IndexOf(keyword);
            if (nlen >= 0)
            {
                radata = strdata.Substring(nlen);
                radata = radata.Split(startchar)[number].Trim();
            }

            return radata;
        }
       public string StrSplit(string strdata, string keyword)  //  MES 截取专用 
        {
            string radata = "";
            try
            {
                radata = strdata.Split(keyword)[1];
                if (radata.Length > 0)
                {
                    radata = radata.Split('<')[0].Trim();
                }
            }

            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
            }
            return radata;
        }   
        public string StrSubstring(string strdata,int starIndex,int Length)
        {
            string redata = "";
            if (strdata.Length>starIndex)
            {
              redata = strdata.Substring(starIndex, Length);
            }
            
            return redata;
        }
        /// <summary>
        ///     截取两个子字符中间的字符
        /// </summary>
        /// <param name="sourse"></param>
        /// <param name="startStr"></param>
        /// <param name="endStr"></param>
        /// <returns></returns>
        public string GetMidStr(string sourse, string startStr, string endStr)
        {
            var result = string.Empty;
            try
            {
                if (startStr != null)
                {
                    //var startIndex = sourse.IndexOf(startStr, StringComparison.Ordinal);
                    //if (startIndex == -1)
                    //    return result;
                    //var tmpStr = sourse.Split(startStr)[1];
                    //if (tmpStr.Length > 0 && endStr != null)
                    //{
                    //    var endIndex = tmpStr.IndexOf(endStr, StringComparison.Ordinal);
                    //    if (endIndex == -1)
                    //        return result;
                    //    result = tmpStr.Split(endStr)[0].Trim();
                    //}
                    //else
                    //{
                    //    return tmpStr;
                    //}


                    result = sourse.Split(startStr)[1];
                    if (result.Length > 0)
                    {
                        result = result.Split(endStr)[0].Trim();
                    }
                }
                else
                {
                    var tmpStr = sourse;
                    if (endStr != null)
                    {
                        var endIndex = tmpStr.IndexOf(endStr, StringComparison.Ordinal);
                        if (endIndex == -1)
                            return result;
                        result = tmpStr.Remove(endIndex);
                    }
                }
            }
            catch (Exception ex)
            {
                string s = ex.ToString();
                //Console.WriteLine(ex.ToString());
                //throw ex;
            }
            return result;
        }
        #endregion

        #region 字符替换
        public string StrReplace(string sourcestr, string oldstr, string newstr)
        {
            string str = "";
            if (sourcestr.Contains(oldstr))
            {
                str = sourcestr.Replace(oldstr, newstr);
            }
            else
            {
                str = sourcestr;
            }
            return str;
        }

        #endregion
        /// <summary>
        /// 比较测试值
        /// </summary>
        /// <param name="str">数据源</param>
        /// <param name="keyword">数据源包含的关键字</param>
        /// <param name="starword">截取字符串开始位置</param>
        /// <param name="endword">截取字符串结束位置</param>
        /// <param name="valuemax">最大测试值</param>
        /// <param name="valuemin">最小测试值</param>
        /// <param name="testvalue">测试值</param>
        /// <returns></returns>
        public bool CompareTestValue(string str, string keyword, string starword, string endword, string valuemax, string valuemin, ref string testvalue)
        {
            string value = "";
            //(rdata, "NA", "<string xmlns=\"http://tempuri.org/\">", "</string>", "NA", "NA", ref redata);
            
            if (starword != "NA" && endword != "NA")
            {
                if (str.Contains("NG:"))
                {
                    value = GetMidStr(str, "NG:", endword).Trim();
                    

                }
                else
                {
                    if (!str.Contains(starword) && !str.Contains(endword))
                    {
                        testvalue = "";
                        return false;
                    }
                    
                    value = GetMidStr(str, starword, endword).Trim();
                }

            }
            else if (starword != "NA" && endword == "NA")
            {
                //value = StrSplit(str, starword, starword, 1);
                if (!str.Contains(starword) )
                {
                    testvalue = "";
                    return false;
                }
                value = str.Split(starword)[1].Trim();
            }
            else if (starword == "NA" && endword != "NA")
            {
                if (!str.Contains(endword))
                {
                    testvalue = "";
                    return false;
                }
                // value = StrSplit(str, endword, endword, 0);
                value = str.Split(endword)[0].Trim();
            }
            else
            {
                value = str;
            }

            testvalue = value.Trim();
            
            if (valuemax == "NA" && valuemin == "NA")
            {
                #region 半成品、Throughput、整机听音测试OK，MES上传异常。
                if (str.Contains(keyword) || keyword == "NA")
                {
                    //testvalue = "OK";
                    return true;
                }
                testvalue = value;
                return false;
                #endregion


            }
            else
            {
                if (value != null && value != "")
                {
                    double v = Convert.ToDouble(value);
                    if (valuemax != "NA" && valuemin != "NA")
                    {
                        if (Convert.ToDouble(valuemax) >= v && v >= Convert.ToDouble(valuemin))
                        {
                            return true;
                        }
                        return false;
                    }
                    else if (valuemax != "NA" && valuemin == "NA")
                    {
                        if (Convert.ToDouble(valuemax) >= v)
                        {
                            return true;
                        }
                        return false;
                    }
                    else if (valuemax == "NA" && valuemin != "NA")
                    {
                        if (v >= Convert.ToDouble(valuemin))
                        {
                            return true;
                        }
                        return false;
                    }
                }
                return false;
            }

        }
    }
}
