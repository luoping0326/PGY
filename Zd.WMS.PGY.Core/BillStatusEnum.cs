using System.ComponentModel;

namespace Zd.WMS.PGY.Core
{
    /// <summary>
    /// 申请单据业务状态枚举
    /// </summary>
    public enum BillStatusEnum
    {
        /// <summary>
        /// 计划
        /// </summary>
        [Description("计划")]
        计划 = 0,

        /// <summary>
        /// 下达
        /// </summary>
        [Description("下达")]
        下达 = 1,

        /// <summary>
        /// 挂起
        /// </summary>
        [Description("挂起")]
        挂起 = 2,

        /// <summary>
        /// 关闭
        /// </summary>
        [Description("关闭")]
        关闭 = 3,
    }

    /// <summary>
    /// 申请单据行完成类型枚举
    /// </summary>
    public enum BillCompleteTypeEnum
    {
        /// <summary>
        /// 尚未结束
        /// </summary>
        [Description("尚未结束")]
        尚未结束 = 0,

        /// <summary>
        /// 人工结束
        /// </summary>
        [Description("人工结束")]
        人工结束 = 1,
    }

    /// <summary>
    /// 操作方向枚举
    /// </summary>
    public enum OperateDirectionEnum
    {
        /// <summary>
        /// 正向操作（下达、挂起、关闭、结束执行）
        /// </summary>
        [Description("正向")]
        正向 = 0,

        /// <summary>
        /// 反向操作（反下达、反挂起、反关闭、反结束执行）
        /// </summary>
        [Description("反向")]
        反向 = 1,
    }
}
