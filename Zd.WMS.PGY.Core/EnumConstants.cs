using System;

namespace Zd.WMS.PGY.Core
{
    /// <summary>
    /// 库存操作类型
    /// </summary>
    public enum StockOperateTypeEnum
    {
        /// <summary>
        /// 入库
        /// </summary>
        入库 = 1,
        /// <summary>
        /// 出库
        /// </summary>
        出库 = 2,
        /// <summary>
        /// 调拨
        /// </summary>
        调拨 = 3
    }

    /// <summary>
    /// 条码前缀类型
    /// </summary>
    public class BarcodePrefix
    {
        /// <summary>
        /// 仓库
        /// </summary>
        public static readonly string 仓库 = "CK";

        /// <summary>
        /// 仓位
        /// </summary>
        public static readonly string 仓位 = "CW";
    }

    /// <summary>
    /// 单据行来源
    /// </summary>
    public enum RowComeFromEnum
    {
        /// <summary>
        /// 复制来的
        /// </summary>
        Copy = 0,
        /// <summary>
        /// 凭空新增的
        /// </summary>
        Create = 1,
        /// <summary>
        /// 选单来的
        /// </summary>
        Draw = 2,
    }

    /// <summary>
    /// 物料属性
    /// </summary>
    public class ErpClsIDEnum
    {
        /// <summary>
        /// 外购（序号：1）
        /// </summary>
        public static readonly string 外购 = "1";

        /// <summary>
        /// 自制（序号：2）
        /// </summary>
        public static readonly string 自制 = "2";

        /// <summary>
        /// 委外（序号：3）
        /// </summary>
        public static readonly string 委外 = "3";

        /// <summary>
        /// 配置（序号：4）
        /// </summary>
        public static readonly string 配置 = "4";

        /// <summary>
        /// 资产（序号：5）
        /// </summary>
        public static readonly string 资产 = "5";

        /// <summary>
        /// 特征（序号：6）
        /// </summary>
        public static readonly string 特征 = "6";

        /// <summary>
        /// 费用（序号：7）
        /// </summary>
        public static readonly string 费用 = "7";

        /// <summary>
        /// 虚拟（序号：8）
        /// </summary>
        public static readonly string 虚拟 = "8";

        /// <summary>
        /// 服务（序号：9）
        /// </summary>
        public static readonly string 服务 = "9";

        /// <summary>
        /// 一次性（序号：10）
        /// </summary>
        public static readonly string 一次性 = "10";

        /// <summary>
        /// 模型（序号：11）
        /// </summary>
        public static readonly string 模型 = "11";

        /// <summary>
        /// 产品系列（序号：12）
        /// </summary>
        public static readonly string 产品系列 = "12";

        /// <summary>
        /// 根据序号值获取对应的枚举项名称
        /// </summary>
        /// <param name="value">序号值（对应图片中"序号"列）</param>
        /// <returns>枚举项名称（对应图片中"枚举项名称"列）</returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "1":
                    name = "外购";
                    break;
                case "2":
                    name = "自制";
                    break;
                case "3":
                    name = "委外";
                    break;
                case "4":
                    name = "配置";
                    break;
                case "5":
                    name = "资产";
                    break;
                case "6":
                    name = "特征";
                    break;
                case "7":
                    name = "费用";
                    break;
                case "8":
                    name = "虚拟";
                    break;
                case "9":
                    name = "服务";
                    break;
                case "10":
                    name = "一次性";
                    break;
                case "11":
                    name = "模型";
                    break;
                case "12":
                    name = "产品系列";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 条码类型
    /// </summary>
    public class BarcodeTypeEnum
    {
        /// <summary>
        /// 物料条码
        /// </summary>
        public static readonly string 物料码 = "1";
        /// <summary>
        /// 周转条码
        /// </summary>
        public static readonly string 产品SN码 = "2";
        /// <summary>
        /// 单件码
        /// </summary>
        public static readonly string 单件码 = "3";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "1":
                    name = "物料条码";
                    break;
                case "2":
                    name = "周转条码";
                    break;
                case "3":
                    name = "单件码";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 条码类型前缀
    /// </summary>
    public class BarcodeTypePreEnum
    {
        /// <summary>
        /// 物料条码
        /// </summary>
        public static readonly string 物料条码 = "TMZD";
        /// <summary>
        /// 周转条码
        /// </summary>
        public static readonly string 周转条码 = "ZZTM";
    }

    /// <summary>
    /// 条码主档条码类型
    /// </summary>
    public class BarCodeTypeEnum
    {
        /// <summary>
        /// 包装条码
        /// </summary>
        public static readonly string 包装条码 = "PackageBarCode";

        /// <summary>
        /// 物品条码
        /// </summary>
        public static readonly string 物品条码 = "MaterialBarCode";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "PackageBarCode":
                    name = "包装条码";
                    break;
                case "MaterialBarCode":
                    name = "物品条码";
                    break;
            }

            return name;
        }
    }


    /// <summary>
    /// 单据状态
    /// </summary>
    public class DocumentStatusEnum
    {
        /// <summary>
        /// 暂存
        /// </summary>
        public static readonly string 暂存 = "Z";
        /// <summary>
        /// 创建
        /// </summary>
        public static readonly string 创建 = "A";
        /// <summary>
        /// 审核中
        /// </summary>
        public static readonly string 审核中 = "B";
        /// <summary>
        /// 已审核
        /// </summary>
        public static readonly string 已审核 = "C";
        /// <summary>
        /// 重新审核
        /// </summary>
        public static readonly string 重新审核 = "D";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "Z":
                    name = "暂存";
                    break;
                case "A":
                    name = "创建";
                    break;
                case "B":
                    name = "审核中";
                    break;
                case "C":
                    name = "已审核";
                    break;
                case "D":
                    name = "重新审核";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 禁用状态
    /// </summary>
    public class ForbidStatusEnum
    {
        /// <summary>
        /// 否
        /// </summary>
        public static readonly string 否 = "A";
        /// <summary>
        /// 是
        /// </summary>
        public static readonly string 是 = "B";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "A":
                    name = "否";
                    break;
                case "B":
                    name = "是";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 数采加工类型
    /// </summary>
    public class DcProcessTypeEnum
    {
        /// <summary>
        /// 正常加工
        /// </summary>
        public static readonly string 正常加工 = "v93103wo763";
        /// <summary>
        /// 返修
        /// </summary>
        public static readonly string 返修 = "r9j69noq198";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "v93103wo763":
                    name = "正常加工";
                    break;
                case "r9j69noq198":
                    name = "返修";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 工序序列类型
    /// </summary>
    public class SeqTypeEnum
    {
        /// <summary>
        /// 主干序列
        /// </summary>
        public static readonly string 主干序列 = "M";
        /// <summary>
        /// 并行序列
        /// </summary>
        public static readonly string 并行序列 = "P";
        /// <summary>
        /// 返修序列
        /// </summary>
        public static readonly string 返修序列 = "R";
        /// <summary>
        /// 替代序列
        /// </summary>
        public static readonly string 替代序列 = "A";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "M":
                    name = "主干序列";
                    break;
                case "P":
                    name = "并行序列";
                    break;
                case "R":
                    name = "返修序列";
                    break;
                case "A":
                    name = "替代序列";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// MES_汇报方式
    /// </summary>
    public class ReportWayEnum
    {
        /// <summary>
        /// 数采自动汇报
        /// </summary>
        public static readonly string 数采自动汇报 = "1";
        /// <summary>
        /// 人工汇报
        /// </summary>
        public static readonly string 人工汇报 = "2";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "1":
                    name = "数采自动汇报";
                    break;
                case "2":
                    name = "人工汇报";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// MES_来料状态
    /// </summary>
    public class IncomingTypeEnum
    {
        /// <summary>
        /// OK
        /// </summary>
        public static readonly string OK = "1";
        /// <summary>
        /// NG
        /// </summary>
        public static readonly string NG = "2";
    }

    /// <summary>
    /// MES_汇报类型
    /// </summary>
    public class ReportTypeEnum
    {
        /// <summary>
        /// 首件汇报
        /// </summary>
        public static readonly string 首件汇报 = "1";
        /// <summary>
        /// 普通汇报
        /// </summary>
        public static readonly string 普通汇报 = "2";
        /// <summary>
        /// 返工汇报
        /// </summary>
        public static readonly string 返工汇报 = "3";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "1":
                    name = "首件汇报";
                    break;
                case "2":
                    name = "普通汇报";
                    break;
                case "3":
                    name = "返工汇报";
                    break;
            }

            return name;
        }
    }


    /// <summary>
    /// MES_处置措施
    /// </summary>
    public class HandleTypeEnum
    {
        /// <summary>
        /// 待返工
        /// </summary>
        public static readonly string 待返工 = "1";
        /// <summary>
        /// 工废
        /// </summary>
        public static readonly string 工废 = "2";
        /// <summary>
        /// 料废
        /// </summary>
        public static readonly string 料废 = "3";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "1":
                    name = "待返工";
                    break;
                case "2":
                    name = "工废";
                    break;
                case "3":
                    name = "料废";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// MES_采集方式
    /// </summary>
    public class CaptureTypeEnum
    {
        /// <summary>
        /// 自动采集
        /// </summary>
        public static readonly string 自动采集 = "1";
        /// <summary>
        /// 手工汇报
        /// </summary>
        public static readonly string 手工汇报 = "2";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "1":
                    name = "自动采集";
                    break;
                case "2":
                    name = "手工汇报";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 布尔类型
    /// </summary>
    public enum BooleanEnum
    {
        /// <summary>
        /// 否
        /// </summary>
        否 = 0,
        /// <summary>
        /// 是
        /// </summary>
        是 = 1
    }

    /// <summary>
    /// 操作类型
    /// </summary>
    public enum OperateTypeEnum
    {
        /// <summary>
        /// 反向操作
        /// </summary>
        反向 = -1,
        /// <summary>
        /// 正向操作
        /// </summary>
        正向 = 1
    }


    /// <summary>
    /// 操作结果
    /// </summary>
    public enum OperateResultEnum
    {
        /// <summary>
        /// 未知
        /// </summary>
        未知 = 0,
        /// <summary>
        /// 成功
        /// </summary>
        成功 = 1,
        /// <summary>
        /// 失败
        /// </summary>
        失败 = 2
    }

    /// <summary>
    /// 操作终端类型
    /// </summary>
    public enum TerminalTypeEnum
    {
        /// <summary>
        /// 人机界面
        /// </summary>
        HMI = 1,
        /// <summary>
        /// 手持终端
        /// </summary>
        PDA = 2
    }

    /// <summary>
    /// 模板类型
    /// </summary>
    public class LabelModelTypeEnum
    {
        /// <summary>
        /// K3Cloud模板
        /// </summary>
        public static readonly string K3Cloud = "0";
        /// <summary>
        /// BarTender模板
        /// </summary>
        public static readonly string BarTender = "1";
        /// <summary>
        /// CodeSoft模板
        /// </summary>
        public static readonly string CodeSoft = "2";
    }

    /// <summary>
    /// 标签类型
    /// </summary>
    public class LabelTypeEnum
    {
        /// <summary>
        /// 原材料标签
        /// </summary>
        public static readonly string 原材料标签 = "1";
        /// <summary>
        /// 周转条码标签
        /// </summary>
        public static readonly string 周转条码标签 = "2";
        /// <summary>
        /// 成品标签
        /// </summary>
        public static readonly string 成品标签 = "3";
        /// <summary>
        /// 包装条码标签
        /// </summary>
        public static readonly string 包装条码标签 = "4";
    }

    /// <summary>
    /// 条码状态类型
    /// </summary>
    public class BarcodeStatusEnum
    {
        /// <summary>
        /// 生成
        /// </summary>
        public static readonly string 生成 = "1";
        /// <summary>
        /// 入库
        /// </summary>
        public static readonly string 入库 = "2";
        /// <summary>
        /// 出库
        /// </summary>
        public static readonly string 出库 = "3";
        /// <summary>
        /// 失效
        /// </summary>
        public static readonly string 失效 = "9";
    }
    

    /// <summary>
    /// 单据操作
    /// </summary>
    public class BillOperationEnum
    {
        /// <summary>
        /// 保存
        /// </summary>
        public static readonly string 保存 = "Save";
        /// <summary>
        /// 提交
        /// </summary>
        public static readonly string 提交 = "Submit";
        /// <summary>
        /// 审核
        /// </summary>
        public static readonly string 审核 = "Audit";
    }

    /// <summary>
    /// 下推状态
    /// </summary>
    public class PushStatusEnum
    {
        /// <summary>
        /// 未下推
        /// </summary>
        public static readonly string 未下推 = "0";
        /// <summary>
        /// 部分下推
        /// </summary>
        public static readonly string 部分下推 = "1";
        /// <summary>
        /// 全部下推
        /// </summary>
        public static readonly string 全部下推 = "2";
    }

    /// <summary>
    /// 设备状态类型
    /// </summary>
    public class EquipmentStatusEnum
    {
        /// <summary>
        /// 空闲
        /// </summary>
        public static readonly string 空闲 = "1";
        /// <summary>
        /// 占用
        /// </summary>
        public static readonly string 占用 = "2";
        /// <summary>
        /// 异常
        /// </summary>
        public static readonly string 异常 = "9";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="key">状态值</param>
        /// <returns>状态名称</returns>
        public static string GetName(string key)
        {
            switch (key)
            {
                case "1":
                    return "空闲";
                case "2":
                    return "占用";
                case "9":
                    return "异常";
                default:
                    return "";
            }
        }
    }

    /// <summary>
    /// MFG_生产类型
    /// </summary>
    public class MFG_ProduceTypeEnum
    {
        /// <summary>
        /// 普通生产
        /// </summary>
        public static readonly string 普通生产 = "C";
        /// <summary>
        /// 柔性生产
        /// </summary>
        public static readonly string 柔性生产 = "F";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "C":
                    name = "普通生产";
                    break;
                case "F":
                    name = "柔性生产";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// MFG_设备运行状态
    /// </summary>
    public class MFG_EquipmentStatusEnum
    {
        /// <summary>
        /// 空闲
        /// </summary>
        public static readonly string 空闲 = "A";
        /// <summary>
        /// 占用
        /// </summary>
        public static readonly string 占用 = "B";
        /// <summary>
        /// 加工
        /// </summary>
        public static readonly string 加工 = "C";
        /// <summary>
        /// 关机
        /// </summary>
        public static readonly string 关机 = "D";
        /// <summary>
        /// 异常停机
        /// </summary>
        public static readonly string 异常停机 = "E";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "A":
                    name = "空闲";
                    break;
                case "B":
                    name = "占用";
                    break;
                case "C":
                    name = "加工";
                    break;
                case "D":
                    name = "关机";
                    break;
                case "E":
                    name = "异常停机";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// MFG_扫描特征码
    /// </summary>
    public class MFG_ScanFeatureCodeEnum
    {
        /// <summary>
        /// 无
        /// </summary>
        public static readonly string 无 = "N";
        /// <summary>
        /// 产生单件跟踪号
        /// </summary>
        public static readonly string 产生单件跟踪号 = "G";
        /// <summary>
        /// 绑定产品
        /// </summary>
        public static readonly string 绑定产品 = "B";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "N":
                    name = "无";
                    break;
                case "G":
                    name = "产生单件跟踪号";
                    break;
                case "B":
                    name = "绑定产品";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 工序类型（工序计划）
    /// </summary>
    public class SFC_OperationPlanning_SequenceTypeEnum
    {
        /// <summary>
        /// 主干序列
        /// </summary>
        public static readonly string 主干序列 = "M";
        /// <summary>
        /// 并行序列
        /// </summary>
        public static readonly string 并行序列 = "P";
        /// <summary>
        /// 替代序列
        /// </summary>
        public static readonly string 替代序列 = "A";
        /// <summary>
        /// 返修序列
        /// </summary>
        public static readonly string 返修序列 = "R";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "M":
                    name = "主干序列";
                    break;
                case "P":
                    name = "并行序列";
                    break;
                case "A":
                    name = "替代序列";
                    break;
                case "R":
                    name = "返修序列";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 对齐方式（工序计划）
    /// </summary>
    public class SFC_OperationPlanning_SequenceAlignmentEnum
    {
        /// <summary>
        /// 同时开始
        /// </summary>
        public static readonly string 同时开始 = "S";
        /// <summary>
        /// 同时结束
        /// </summary>
        public static readonly string 同时结束 = "E";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "S":
                    name = "同时开始";
                    break;
                case "E":
                    name = "同时结束";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 关键工序（工序计划）
    /// </summary>
    public class SFC_OperationPlanning_KeyOperEnum
    {
        /// <summary>
        /// 是
        /// </summary>
        public static readonly string 是 = "Y";
        /// <summary>
        /// 否
        /// </summary>
        public static readonly string 否 = "N";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "Y":
                    name = "是";
                    break;
                case "N":
                    name = "否";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 操作类型（工序计划）
    /// </summary>
    public class SFC_OperationPlanning_OperateTypeEnum
    {
        /// <summary>
        /// 工序汇报
        /// </summary>
        public static readonly string 工序汇报 = "SFC_GXHB";
        /// <summary>
        /// 工序转移
        /// </summary>
        public static readonly string 工序转移 = "SFC_GXZY";
        /// <summary>
        /// 返修汇报
        /// </summary>
        public static readonly string 返修汇报 = "SFC_FXHB";
        /// <summary>
        /// 委外转出
        /// </summary>
        public static readonly string 委外转出 = "SFC_WWZC";
        /// <summary>
        /// 委外转入
        /// </summary>
        public static readonly string 委外转入 = "SFC_WWZR";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "SFC_GXHB":
                    name = "工序汇报";
                    break;
                case "SFC_GXZY":
                    name = "工序转移";
                    break;
                case "SFC_FXHB":
                    name = "返修汇报";
                    break;
                case "SFC_WWZC":
                    name = "委外转出";
                    break;
                case "SFC_WWZR":
                    name = "委外转入";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 工序计划->工序列表->状态
    /// </summary>
    public enum SFC_OperationPlanning_OperStatusEnum
    {
        /// <summary>
        /// 创建
        /// </summary>
        创建 = 0,
        /// <summary>
        /// 计划
        /// </summary>
        计划 = 1,
        /// <summary>
        /// 计划确认
        /// </summary>
        计划确认 = 2,
        /// <summary>
        /// 下达
        /// </summary>
        下达 = 3,
        /// <summary>
        /// 开工
        /// </summary>
        开工 = 4,
        /// <summary>
        /// 完工
        /// </summary>
        完工 = 5,
        /// <summary>
        /// 关闭
        /// </summary>
        关闭 = 6
    }

    /// <summary>
    /// 工序控制码->检验方式
    /// </summary>
    public enum ENG_OptCtrlCode_CheckTypeEnum
    {
        /// <summary>
        /// 免检
        /// </summary>
        免检 = 1,
        /// <summary>
        /// 车间检验
        /// </summary>
        车间检验 = 2,
        /// <summary>
        /// 质量检验
        /// </summary>
        质量检验 = 3
    }

    /// <summary>
    /// 工序控制码->加工方式
    /// </summary>
    public enum ENG_OptCtrlCode_ProcessingMode
    {
        /// <summary>
        /// 厂内加工
        /// </summary>
        厂内加工 = 10,
        /// <summary>
        /// 委外加工
        /// </summary>
        委外加工 = 20,
        /// <summary>
        /// 厂内委外皆可
        /// </summary>
        厂内委外皆可 = 30
    }


    /// <summary>
    /// MFG_首检控制方式
    /// </summary>
    public class MFG_FirstInspectControlEnum
    {
        /// <summary>
        /// 严格控制
        /// </summary>
        public static readonly string 严格控制 = "A";
        /// <summary>
        /// 非严格控制
        /// </summary>
        public static readonly string 非严格控制 = "B";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "A":
                    name = "严格控制";
                    break;
                case "B":
                    name = "非严格控制";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// MFG_首检状态
    /// </summary>
    public class MFG_FirstInspectStatusEnum
    {
        /// <summary>
        /// 待检验
        /// </summary>
        public static readonly string 待检验 = "A";
        /// <summary>
        /// 首检中
        /// </summary>
        public static readonly string 首检中 = "B";
        /// <summary>
        /// 首检完成
        /// </summary>
        public static readonly string 首检完成 = "C";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "A":
                    name = "待检验";
                    break;
                case "B":
                    name = "首检中";
                    break;
                case "C":
                    name = "首检完成";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 工序控制码->返修方式
    /// </summary>
    public enum ENG_OptCtrlCode_ReworkTypeEnum
    {
        /// <summary>
        /// 返修工作台
        /// </summary>
        返修工作台 = 1,
        /// <summary>
        /// 直接返修
        /// </summary>
        直接返修 = 2,
        /// <summary>
        /// 不控制
        /// </summary>
        不控制 = 3
    }

    /// <summary>
    /// 工序控制码->工序汇报方式
    /// </summary>
    public enum ENG_OptCtrlCode_ReportModeEnum
    {
        /// <summary>
        /// 必须汇报
        /// </summary>
        必须汇报 = 10,
        /// <summary>
        /// 可选汇报
        /// </summary>
        可选汇报 = 20,
        /// <summary>
        /// 不用汇报
        /// </summary>
        不用汇报 = 40
    }

    /// <summary>
    /// 资源类别
    /// </summary>
    public enum ResourceCategoryEnum
    {
        /// <summary>
        /// 机器
        /// </summary>
        机器 = 10,
        /// <summary>
        /// 人员
        /// </summary>
        人员 = 20,
        /// <summary>
        /// 工装
        /// </summary>
        工装 = 30,
        /// <summary>
        /// 物料
        /// </summary>
        物料 = 40,
        /// <summary>
        /// 其他
        /// </summary>
        其他 = 50
    }

    /// <summary>
    /// 工序汇报控制类型
    /// </summary>
    public class ERPReportControlEnum
    {
        public static readonly string 不控制 = "A";
        public static readonly string 警告 = "B";
        public static readonly string 严格控制 = "C";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "A":
                    name = "不控制";
                    break;
                case "B":
                    name = "警告";
                    break;
                case "C":
                    name = "严格控制";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// QM_检验结果
    /// </summary>
    public class InspectResultEnum
    {
        public static readonly string 合格 = "1";
        public static readonly string 不合格 = "2";
        public static readonly string 保留 = "3";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "1":
                    name = "合格";
                    break;
                case "2":
                    name = "不合格";
                    break;
                case "3":
                    name = "保留";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// QM_质检状态
    /// </summary>
    public class QCStatusEnum
    {
        public static readonly string 计划 = "1";
        public static readonly string 质检开始 = "2";
        public static readonly string 质检完成 = "3";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "1":
                    name = "计划";
                    break;
                case "2":
                    name = "质检开始";
                    break;
                case "3":
                    name = "质检完成";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// BOM子项类型
    /// </summary>
    public class BOMMaterialTypeEnum
    {
        public static readonly string 标准件 = "1";
        public static readonly string 返还件 = "2";
        public static readonly string 替代件 = "3";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "1":
                    name = "标准件";
                    break;
                case "2":
                    name = "返还件";
                    break;
                case "3":
                    name = "替代件";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 动态领域对象类型枚举值
    /// </summary>
    public class DynamicObjectElementType
    {
        /// <summary>
        /// 枚举对象
        /// </summary>
        public static readonly int EnumObject = 9;
    }
    /// <summary>
    /// 物料条码出入库业务类型
    /// </summary>
    public class BarcodeERPSourceBillTypeEnum
    {
        /// <summary>
        /// 采购订单
        /// </summary>
        public static readonly string 采购订单 = "PUR_PurchaseOrder";
        /// <summary>
        /// 收料通知单
        /// </summary>
        public static readonly string 收料通知单 = "PUR_ReceiveBill";
        /// <summary>
        /// 采购入库单
        /// </summary>
        public static readonly string 采购入库单 = "STK_InStock";
        /// <summary>
        /// 受托加工材料收料单
        /// </summary>
        public static readonly string 受托加工材料收料单 = "STK_OEMReceive";
        /// <summary>
        /// 生产用料清单
        /// </summary>
        public static readonly string 生产用料清单 = "PRD_PPBOM";
        /// <summary>
        /// 生产领料单
        /// </summary>
        public static readonly string 生产领料单 = "PRD_PickMtrl";
        /// <summary>
        /// 生产补料单
        /// </summary>
        public static readonly string 生产补料单 = "PRD_FeedMtrl";
        /// <summary>
        /// 销售订单
        /// </summary>
        public static readonly string 销售订单 = "SAL_SaleOrder";
        /// <summary>
        /// 销售出库单
        /// </summary>
        public static readonly string 销售出库单 = "SAL_OUTSTOCK";
        /// <summary>
        /// 退货通知单
        /// </summary>
        public static readonly string 退货通知单 = "SAL_RETURNNOTICE";
        /// <summary>
        /// 委外用料清单
        /// </summary>
        public static readonly string 委外用料清单 = "SUB_PPBOM";
        /// <summary>
        /// 委外领料单
        /// </summary>
        public static readonly string 委外领料单 = "SUB_PickMtrl";
        /// <summary>
        /// 委外补料单
        /// </summary>
        public static readonly string 委外补料单 = "SUB_FEEDMTRL";
        /// <summary>
        /// 生产退料单
        /// </summary>
        public static readonly string 生产退料单 = "PRD_ReturnMtrl";
        /// <summary>
        /// 委外退料单
        /// </summary>
        public static readonly string 委外退料单 = "SUB_RETURNMTRL";
        /// <summary>
        /// 采购退料单
        /// </summary>
        public static readonly string 采购退料单 = "PUR_MRB";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "PUR_PurchaseOrder":
                    name = "采购订单";
                    break;
                case "PUR_ReceiveBill":
                    name = "收料通知单";
                    break;
                case "STK_InStock":
                    name = "采购入库单";
                    break;

                case "STK_OEMReceive":
                    name = "受托加工材料收料单";
                    break;

                case "SAL_SaleOrder":
                    name = "销售订单";
                    break;
                case "SAL_OUTSTOCK":
                    name = "销售出库单";
                    break;
                case "SAL_RETURNNOTICE":
                    name = "退货通知单";
                    break;

                case "PRD_PPBOM":
                    name = "生产用料清单";
                    break;
                case "PRD_PickMtrl":
                    name = "生产领料单";
                    break;
                case "PRD_FeedMtrl":
                    name = "生产补料单";
                    break;

                case "SUB_PPBOM":
                    name = "委外用料清单";
                    break;
                case "SUB_PickMtrl":
                    name = "委外领料单";
                    break;
                case "SUB_FEEDMTRL":
                    name = "委外补料单";
                    break;
                case "PRD_ReturnMtrl":
                    name = "生产退料单";
                    break;
                case "SUB_RETURNMTRL":
                    name = "委外退料单";
                    break;
                case "PUR_MRB":
                    name = "采购退料单";
                    break;
            }

            return name;
        }

    }


    /// <summary>
    /// 货主类型
    /// </summary>
    public class ERPOwnerTypeEnum
    {
        /// <summary>
        /// 业务组织
        /// </summary>
        public static readonly string 业务组织 = "BD_OwnerOrg";
        /// <summary>
        /// 供应商
        /// </summary>
        public static readonly string 供应商 = "BD_Supplier";
        /// <summary>
        /// 客户
        /// </summary>
        public static readonly string 客户 = "BD_Customer";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "BD_OwnerOrg":
                    name = "业务组织";
                    break;
                case "BD_Supplier":
                    name = "供应商";
                    break;
                case "BD_Customer":
                    name = "客户";
                    break;
            }
            return name;
        }
    }

    /// <summary>
    /// 保管者类型
    /// </summary>
    public class ERPKeeperTypeEnum
    {
        /// <summary>
        /// 业务组织
        /// </summary>
        public static readonly string 业务组织 = "BD_KeeperOrg";
        /// <summary>
        /// 供应商
        /// </summary>
        public static readonly string 供应商 = "BD_Supplier";
        /// <summary>
        /// 客户
        /// </summary>
        public static readonly string 客户 = "BD_Customer";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "BD_KeeperOrg":
                    name = "业务组织";
                    break;
                case "BD_Supplier":
                    name = "供应商";
                    break;
                case "BD_Customer":
                    name = "客户";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// ERP入库订单类型
    /// </summary>
    public class ERPInStockOrderBillTypeEnum
    {
        /// <summary>
        /// 采购订单
        /// </summary>
        public static readonly string 采购订单 = "PUR_PurchaseOrder";
        /// <summary>
        /// 生产订单
        /// </summary>
        public static readonly string 生产订单 = "PRD_MO";
        /// <summary>
        /// 委外订单
        /// </summary>
        public static readonly string 委外订单 = "SUB_SUBREQORDER";
        /// <summary>
        /// 销售订单
        /// </summary>
        public static readonly string 销售订单 = "SAL_SaleOrder";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "PUR_PurchaseOrder":
                    name = "采购订单";
                    break;
                case "PRD_MO":
                    name = "生产订单";
                    break;
                case "SUB_SUBREQORDER":
                    name = "委外订单";
                    break;
                case "SAL_SaleOrder":
                    name = "销售订单";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// ERP出库订单类型
    /// </summary>
    public class ERPOutStockOrderBillTypeEnum
    {
        /// <summary>
        /// 采购订单
        /// </summary>
        public static readonly string 采购订单 = "PUR_PurchaseOrder";
        /// <summary>
        /// 生产订单
        /// </summary>
        public static readonly string 生产订单 = "PRD_MO";
        /// <summary>
        /// 委外订单
        /// </summary>
        public static readonly string 委外订单 = "SUB_SUBREQORDER";
        /// <summary>
        /// 销售订单
        /// </summary>
        public static readonly string 销售订单 = "SAL_SaleOrder";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "PUR_PurchaseOrder":
                    name = "采购订单";
                    break;
                case "PRD_MO":
                    name = "生产订单";
                    break;
                case "SUB_SUBREQORDER":
                    name = "委外订单";
                    break;
                case "SAL_SaleOrder":
                    name = "销售订单";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 入库类型
    /// </summary>
    public class InStockTypeEnum
    {
        /// <summary>
        /// 采购入库
        /// </summary>
        public static readonly string 采购入库 = "STK_InStock";
        /// <summary>
        /// 受托加工材料入库
        /// </summary>
        public static readonly string 受托加工材料入库 = "STK_OEMInStock";
        /// <summary>
        /// 生产入库
        /// </summary>
        public static readonly string 生产入库 = "PRD_INSTOCK";
        /// <summary>
        /// 简单生产入库
        /// </summary>
        public static readonly string 简单生产入库 = "SP_InStock";
        /// <summary>
        /// 生产退料
        /// </summary>
        public static readonly string 生产退料 = "PRD_ReturnMtrl";
        /// <summary>
        /// 简单生产退料
        /// </summary>
        public static readonly string 简单生产退料 = "SP_ReturnMtrl";
        /// <summary>
        /// 直接调拨
        /// </summary>
        public static readonly string 直接调拨 = "STK_TransferDirect";
        /// <summary>
        /// 分步式调入
        /// </summary>
        public static readonly string 分步式调入 = "STK_TRANSFERIN";
        /// <summary>
        /// 委外退料
        /// </summary>
        public static readonly string 委外退料 = "SUB_RETURNMTRL";
        /// <summary>
        /// 销售退货
        /// </summary>
        public static readonly string 销售退货 = "SAL_RETURNSTOCK";
        /// <summary>
        /// 其他入库
        /// </summary>
        public static readonly string 其他入库 = "STK_MISCELLANEOUS";
        /// <summary>
        /// 其他出库退货
        /// </summary>
        public static readonly string 其他出库退货 = "STK_MisDelivery";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "STK_InStock":
                    name = "采购入库";
                    break;
                case "STK_OEMInStock":
                    name = "受托加工材料入库";
                    break;
                case "PRD_INSTOCK":
                    name = "生产入库";
                    break;
                case "SP_InStock":
                    name = "简单生产入库";
                    break;
                case "PRD_ReturnMtrl":
                    name = "生产退料";
                    break;
                case "SP_ReturnMtrl":
                    name = "简单生产退料";
                    break;
                case "STK_TransferDirect":
                    name = "直接调拨";
                    break;
                case "STK_TRANSFERIN":
                    name = "分步式调入";
                    break;
                case "SUB_RETURNMTRL":
                    name = "委外退料";
                    break;
                case "SAL_RETURNSTOCK":
                    name = "销售退货";
                    break;
                case "STK_MISCELLANEOUS":
                    name = "其他入库";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 出库类型
    /// </summary>
    public class OutStockTypeEnum
    {
        /// <summary>
        /// 生产领料
        /// </summary>
        public static readonly string 生产领料 = "PRD_PickMtrl";
        /// <summary>
        /// 简单生产领料
        /// </summary>
        public static readonly string 简单生产领料 = "SP_PickMtrl";
        /// <summary>
        /// 生产补料
        /// </summary>
        public static readonly string 生产补料 = "PRD_FeedMtrl";
        /// <summary>
        /// 直接调拨
        /// </summary>
        public static readonly string 直接调拨 = "STK_TransferDirect";
        /// <summary>
        /// 分步式调出
        /// </summary>
        public static readonly string 分步式调出 = "STK_TRANSFEROUT";
        /// <summary>
        /// 委外领料
        /// </summary>
        public static readonly string 委外领料 = "SUB_PickMtrl";
        /// <summary>
        /// 委外补料
        /// </summary>
        public static readonly string 委外补料 = "SUB_FEEDMTRL";
        /// <summary>
        /// 销售出库
        /// </summary>
        public static readonly string 销售出库 = "SAL_OUTSTOCK";
        /// <summary>
        /// 其他出库
        /// </summary>
        public static readonly string 其他出库 = "STK_MisDelivery";
        /// <summary>
        /// 采购退料
        /// </summary>
        public static readonly string 采购退料 = "PUR_MRB";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "PRD_PickMtrl":
                    name = "生产领料";
                    break;
                case "SP_PickMtrl":
                    name = "简单生产领料";
                    break;
                case "PRD_FeedMtrl":
                    name = "生产补料";
                    break;
                case "STK_TransferDirect":
                    name = "直接调拨";
                    break;
                case "STK_TRANSFEROUT":
                    name = "分步式调出";
                    break;
                case "SUB_PickMtrl":
                    name = "委外领料";
                    break;
                case "SUB_FEEDMTRL":
                    name = "委外补料";
                    break;
                case "SAL_OUTSTOCK":
                    name = "销售出库";
                    break;
                case "STK_MisDelivery":
                    name = "其他出库";
                    break;
                case "PUR_MRB":
                    name = "采购退料";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 采购入库ERP源单类型
    /// </summary>
    public class STKInStockERPSourceBillTypeEnum
    {
        /// <summary>
        /// 采购订单
        /// </summary>
        public static readonly string 采购订单 = "PUR_PurchaseOrder";
        /// <summary>
        /// 收料通知单
        /// </summary>
        public static readonly string 收料通知单 = "PUR_ReceiveBill";
        /// <summary>
        /// 采购入库单
        /// </summary>
        public static readonly string 采购入库单 = "STK_InStock";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "PUR_PurchaseOrder":
                    name = "采购订单";
                    break;
                case "PUR_ReceiveBill":
                    name = "收料通知单";
                    break;
                case "STK_InStock":
                    name = "采购入库单";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 受托入库ERP源单类型
    /// </summary>
    public class STKOEMInStockERPSourceBillTypeEnum
    {
        /// <summary>
        /// 受托加工材料收料单
        /// </summary>
        public static readonly string 受托加工材料收料单 = "STK_OEMReceive";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "STK_OEMReceive":
                    name = "受托加工材料收料单";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 采购退料ERP源单类型
    /// </summary>
    public class PURMRBERPSourceBillTypeEnum
    {
        /// <summary>
        /// 采购订单
        /// </summary>
        public static readonly string 采购订单 = "PUR_PurchaseOrder";
        /// <summary>
        /// 收料通知单
        /// </summary>
        public static readonly string 收料通知单 = "PUR_ReceiveBill";
        /// <summary>
        /// 采购入库单
        /// </summary>
        public static readonly string 采购入库单 = "STK_InStock";
        /// <summary>
        /// 采购退料单
        /// </summary>
        public static readonly string 采购退料单 = "PUR_MRB";
        /// <summary>
        /// 退料申请单
        /// </summary>
        public static readonly string 退料申请单 = "PUR_MRAPP";

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetName(string value)
        {
            string name = string.Empty;

            switch (value)
            {
                case "PUR_PurchaseOrder":
                    name = "采购订单";
                    break;
                case "PUR_ReceiveBill":
                    name = "收料通知单";
                    break;
                case "STK_InStock":
                    name = "采购入库单";
                    break;
                case "PUR_MRB":
                    name = "采购退料单";
                    break;
                case "PUR_MRAPP":
                    name = "退料申请单";
                    break;
            }

            return name;
        }
    }

    /// <summary>
    /// 数据来源
    /// </summary>
    public enum DataSourceEnum
    {
        /// <summary>
        /// WMS扫描
        /// </summary>
        WMS扫描 = 1,
        /// <summary>
        /// 关联数据
        /// </summary>
        关联数据 = 2
    }
}