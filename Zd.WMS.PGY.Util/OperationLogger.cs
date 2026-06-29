using System.IO;
using System;

namespace Zd.WMS.PGY.Util
{
    /// <summary>
    /// 操作日志
    /// </summary>
    public sealed class OperationLogger
    {
        /// <summary>
        /// 写入日志
        /// </summary>
        /// <param name="message"></param>
        public static void WriteLog(string message)
        {
            try
            {
                DateTime dateTime = DateTime.Now;

                string filePath = $@"{AppDomain.CurrentDomain.BaseDirectory}\ZhideeLog";

                if (!Directory.Exists(filePath))
                {
                    Directory.CreateDirectory(filePath);
                }

                DeleteLog(filePath);

                filePath += $@"\{dateTime:yyyyMMdd}.txt";

                StreamWriter streamWriter = new StreamWriter(filePath, true);
                streamWriter.WriteLine($@"{dateTime:HH:mm:ss}：{message}\r\n");
                streamWriter.Close();
            }
            catch
            { }
        }

        /// <summary>
        /// 删除日志
        /// </summary>
        /// <param name="filePath"></param>
        public static void DeleteLog(string filePath)
        {
            try
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(filePath);

                //获取文件夹下所有的文件
                foreach (FileInfo fileInfo in directoryInfo.GetFiles())
                {
                    //判断文件日期是否小于指定日期，是则删除
                    if (fileInfo.CreationTime < DateTime.Now.AddDays(-60))
                    {
                        fileInfo.Delete();
                    }
                }
            }
            catch
            { }
        }
    }
}