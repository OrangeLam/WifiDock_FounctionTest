using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HDXPCBAFunctionTest.测试设备驱动
{

    class LED_Analyzer
    {
        // LB2103指令 capture&getrgbi##  例如 capture&getrgbi2  capture&gethsi## 例如 capture&gethsi2
        // iCAT指令 Get CH01.RGB    Get CH01.HSI 或者  Get CH01.HSI2
        CharacterConversion CharacterConversion = new CharacterConversion();
        public int[] LED_GetRGBIOrHSI(string RGBI)
        {
            string[] getgrbi;
            int[] rgbvalue = new int[4];
            if (RGBI.Contains("%"))
            {
                RGBI = RGBI.Split('%')[1];
                getgrbi = RGBI.Split(',');
            }
            else
            {
                getgrbi = RGBI.Split(' ');
            }

            for (int i = 0; i < getgrbi.Length; i++)
            {
                if (getgrbi[i]!=""&&CharacterConversion.isOrNumber(getgrbi[i]))
                {
                    rgbvalue[i] = Convert.ToInt32(getgrbi[i]);
                }
            }

            return rgbvalue;

        }

        //LB2103指令 指令 亮度 getintensity2    波长 getwaveLength2     getcct1
        // iCAT指令 亮度 Get CH01.Int    光照度 Get CH01.Lux   波长 Get CH01.Wavelength   Get CH01.CCT
        public int LED_GetSingleParameter(string intensity)
        {
            if(intensity.Contains("%"))
            {
                intensity = intensity.Split('%')[1];
            }
            return Convert.ToInt32(intensity);
        }

        // LB2103指令 指令 getxy01    getuv01
        // iCAT指令 Get CH01.xy   Get CH01.uv
        public void LED_GetDoubleParameter(string xy,out float x,out float y)
        {
            string[] getgrbi;
            if (xy.Contains("%"))
            {
                xy = xy.Split('%')[1];
                getgrbi = xy.Split(',');
            }
            else
            {
                getgrbi = xy.Split(' ');
            }
            x = Convert.ToSingle(getgrbi[0]);
            y = Convert.ToSingle(getgrbi[0]);

        }

        // 指令getfreq## S  例如 getfreq01 2
        public void LED_LB2103_GetFreq(string RGBI, out float freq,out int num,out int red, out int green, out int blue, out float hue, out int intensity)
        {
            string[] getgrbi = RGBI.Split(' ');
            freq = Convert.ToSingle(getgrbi[0]);
            num = Convert.ToInt32(getgrbi[1]);
            red = Convert.ToInt32(getgrbi[2]);
            green = Convert.ToInt32(getgrbi[3]);
            blue = Convert.ToInt32(getgrbi[4]);
            hue = Convert.ToSingle(getgrbi[5]);
            intensity = Convert.ToInt32(getgrbi[6]);

        }

        public bool LED_iCAT_GetFreq(string RGBI, out float hue, out int saturation, out int intensity,out float freq )
        {
            string[] getgrbi=new string[5];
            if (RGBI.Contains("%"))
            {
                RGBI = RGBI.Split('%')[1];
                getgrbi = RGBI.Split(',');
            }

            hue = Convert.ToSingle(getgrbi[0]);
            saturation = Convert.ToInt32(getgrbi[1]);
            intensity = Convert.ToInt32(getgrbi[2]);
            freq = Convert.ToInt32(getgrbi[4]);
            if(getgrbi[3]=="N")
            {
                return false;
            }
            return true;
        }

    }
}
