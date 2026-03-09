using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace FountionAutoTest
{
    class ZMCCD
    {
		[DllImport("RSiocu.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern void MySleep(int dwMs);

		[DllImport("RSiocu.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern bool IocuRS_GetRGBI(int ichannel, ref int ired, ref int igreen, ref int iblue, ref int intiIntensity, bool autoInit = true);

		[DllImport("RSiocu.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern bool IocuRS_GetRGBC(int ichannel, ref int ired, ref int igreen, ref int iblue, ref int c, bool autoInit = true);

		[DllImport("RSiocu.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern int IocuRS_InitCCD();

		[DllImport("RSiocu.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern void IocuRS_CloseCCD();

		[DllImport("RSiocu.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern bool IocuRS_GetPower(int cuSeq, int port, int freqMHz, ref double power);

		public static bool zmCCDReadPower(string port,string freqMHZ,ref double power )
        {
			if(IocuRS_GetPower(0,Convert.ToInt32(power), Convert.ToInt32(freqMHZ), ref power))
            {
				return true;
            }
			return false;
        }

	}
}
