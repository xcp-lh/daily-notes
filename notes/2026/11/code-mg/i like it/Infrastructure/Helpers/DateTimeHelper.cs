using System;

namespace Infrastructure.Helpers
{
  public class DateTimeHelper
  {
		public static string FriendlyDate(DateTime? date)
		{
			if (!date.HasValue) return string.Empty;

			string strDate = date.Value.ToString("yyyy-MM-dd");
			string vDate = string.Empty;
			if(DateTime.Now.ToString("yyyy-MM-dd")==strDate)
			{
				vDate = "今天";
			}
			else if (DateTime.Now.AddDays(1).ToString("yyyy-MM-dd") == strDate)
			{
				vDate = "明天";
			}
			else if (DateTime.Now.AddDays(2).ToString("yyyy-MM-dd") == strDate)
			{
				vDate = "后天";
			}
			else if (DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd") == strDate)
			{
				vDate = "昨天";
			}
			else if (DateTime.Now.AddDays(2).ToString("yyyy-MM-dd") == strDate)
			{
				vDate = "前天";
			}
			else
			{
				vDate = strDate;
			}

			return vDate;
		}
  }


    public class DateTimeCalculator
    {
        // 计算两个 DateTime? 之间的天数差（可空版本）
        public static int? GetDaysDifference(DateTime? startDate, DateTime? endDate)
        {
            // 检查是否有任一参数为 null
            if (!startDate.HasValue || !endDate.HasValue)
                return null;

            // 计算时间差
            TimeSpan difference = endDate.Value - startDate.Value;
            return difference.Days;
        }

        // 将 TimeSpan? 添加到 DateTime?（可空版本）
        public static DateTime? AddTimeSpan(DateTime? baseDate, TimeSpan? timeSpan)
        {
            // 检查是否有任一参数为 null
            if (!baseDate.HasValue || !timeSpan.HasValue)
                return null;

            return baseDate.Value.Add(timeSpan.Value);
        }

        // 计算并应用时间差（完整流程）
        public static DateTime? CalculateAndApplyOffset(
            DateTime? date1, DateTime? date2, DateTime? baseDate)
        {
            // 计算 date1 和 date2 之间的时间差
            TimeSpan? difference = CalculateTimeSpan(date1, date2);

            // 如果时间差为 null，则返回 null
            if (difference == null)
                return null;

            // 将时间差应用到 baseDate
            return baseDate?.Add(difference.Value);
        }

        // 计算两个 DateTime? 之间的 TimeSpan（可空版本）
        public static TimeSpan? CalculateTimeSpan(DateTime? startDate, DateTime? endDate)
        {
            if (!startDate.HasValue || !endDate.HasValue)
                return null;

            return endDate.Value - startDate.Value;
        }
    }
}




