using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FountionAutoTest.Common
{
    public class TraceLogListener
    {
		public static void InitLog()
		{
			try
			{
				string logpath = Path.Combine(Environment.CurrentDirectory, "OutPut");
				if (!Directory.Exists(logpath))
					Directory.CreateDirectory(logpath);
				string logFileName = Path.Combine(logpath, DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + "_DetailLog.log");
				//DeleteLogFile(logFileName, 1024 * 1024 * 3);//大于3M则清除
				TextWriterTraceListener traceLister = new TimeTextWriterTraceListener(logFileName);
				traceLister.TraceOutputOptions |= TraceOptions.DateTime;
				Trace.AutoFlush = true;
				Trace.Listeners.Add(traceLister);//注册Trace监听
			}
			catch (Exception)
			{

			}
		}

		public static void DeleteLogFile(string fileName, long fileSize)
		{
			if (!File.Exists(fileName))
				return;
			try
			{
				var fileInfo = new System.IO.FileInfo(fileName);
				long fileInfoSize = fileInfo.Length;
				if (fileInfoSize > fileSize)
				{
					File.Delete(fileName);
				}
			}
			catch
			{
			}
		}

		internal class TimeTextWriterTraceListener : TextWriterTraceListener
		{
			public TimeTextWriterTraceListener(string fileName)
				: base(fileName)
			{
			}

			public override void WriteLine(string message)
			{
				if (string.IsNullOrEmpty(message))
					return;

				try
				{
					if ((this.TraceOutputOptions & TraceOptions.DateTime) == TraceOptions.DateTime && message.IndexOf("========") == -1)
					{
						base.Write(DateTime.Now.ToString());
						base.Write(" ");
					}
					base.WriteLine(message);
				}
				catch (Exception)
				{
				}
			}
		}
    }
}
