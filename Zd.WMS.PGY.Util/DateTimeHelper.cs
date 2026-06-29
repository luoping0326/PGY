using System;

namespace Zd.WMS.PGY.Util
{
    /// <summary>
    /// 时间操作类
    /// </summary>
    public class DateTimeHelper
    {
        /// <summary>
        /// 获取星期信息
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static int GetWeekDay(DateTime dateTime)
        {
            int result = 0;
            int dayOfWeek = (int)dateTime.DayOfWeek;

            switch (dayOfWeek)
            {
                case 0:
                    result = 7;
                    break;
                case 1:
                    result = 1;
                    break;
                case 2:
                    result = 2;
                    break;
                case 3:
                    result = 3;
                    break;
                case 4:
                    result = 4;
                    break;
                case 5:
                    result = 5;
                    break;
                case 6:
                    result = 6;
                    break;

            }
            return result;
        }

        /// <summary>
        /// 获取时间间隔
        /// </summary>
        /// <param name="dateTime1"></param>
        /// <param name="dateTime2"></param>
        /// <returns></returns>
        public static TimeSpan DateDiff(DateTime dateTime1, DateTime dateTime2)
        {
            TimeSpan timeSpan1 = new TimeSpan(dateTime1.Ticks);
            TimeSpan timeSpan2 = new TimeSpan(dateTime2.Ticks);
            return timeSpan1.Subtract(timeSpan2).Duration();
        }

        /// <summary>
        /// 根据年份，周次,起始星期几（即从星期几开始算 1-7），取该周次的开始时间和结束时间（周一开始）
        /// </summary>
        /// <param name="year">年份</param>
        /// <param name="week">周次</param>
        /// <param name="startDayOfWeek">起始星期几（即从星期几开始算 1-7）</param>
        /// <param name="weekFirstDate"></param>
        /// <param name="weekLastDate"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static bool GetDaysOfWeeks(int year, int week, int startDayOfWeek, out DateTime weekFirstDate, out DateTime weekLastDate)
        {
            weekFirstDate = DateTime.MinValue;
            weekLastDate = DateTime.MinValue;

            if (year < 1700 || year > 9999)
            {
                //"年份超限"
                //return false;

                throw new Exception("年份超限，请输入1700-9999之间的年份！");
            }

            if (week < 1 || week > 53)
            {
                //"周数错误"
                //return false;

                throw new Exception("周数错误，请输入1-53之间的周次！");
            }

            if (startDayOfWeek < 1 || startDayOfWeek > 7)
            {
                //"起始星期数"
                //return false;

                throw new Exception("起始星期数错误，请输入1-7之间的星期数（即从星期几开始计算周次）！");
            }

            DateTime startDay = new DateTime(year, 1, 1); //该年第一天
            DateTime endDay = new DateTime(year + 1, 1, 1).AddMilliseconds(-1);
            int dayOfWeek = 0;

            if (Convert.ToInt32(startDay.DayOfWeek.ToString("d")) > 0)
            {
                dayOfWeek = Convert.ToInt32(startDay.DayOfWeek.ToString("d")); //该年第一天为星期几
            }

            if (startDayOfWeek == 7)
            {
                startDayOfWeek = 0;
            }

            if (week == 1)
            {
                weekFirstDate = startDay;

                if (dayOfWeek == startDayOfWeek)
                {
                    weekLastDate = weekFirstDate.AddDays(6);
                }
                else
                {
                    weekLastDate = weekFirstDate.AddDays(startDayOfWeek - dayOfWeek + 6);
                }
            }
            else
            {
                weekFirstDate = startDay.AddDays((startDayOfWeek - dayOfWeek) + (week - 1) * 7); //index周的起始日期
                weekLastDate = weekFirstDate.AddDays(6);
                //if (last > endDay)
                //{
                //  last = endDay;
                //}
            }

            if (weekFirstDate > endDay) //startDayOfWeeks不在该年范围内
            {
                //"输入周数大于本年最大周数";
                //return false;

                throw new Exception("输入周数大于本年最大周数!");
            }

            return true;
        }

        /// <summary>
        /// 获取两个时间的间隔小时数
        /// </summary>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public static double GetDurationHours(DateTime beginTime, DateTime endTime)
        {
            TimeSpan ts = new TimeSpan(beginTime.Ticks);
            return new TimeSpan(endTime.Ticks).Subtract(ts).TotalHours;
        }
    }
}