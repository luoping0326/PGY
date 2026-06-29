using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core;
using Kingdee.BOS.Orm.DataEntity;

using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.OEM;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.BOS
{

    public class BomService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public BomService(Context context) : base(context, FormConstants.BD_Customer)
        {

        }

        /// <summary>
        /// 创建Customer
        /// </summary>
        /// <returns></returns>
        public virtual BOM CreateCustomer()
        {
            return new BOM(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual BOM LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new BOM(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 根据bomId获取Bom下层物料列表
        /// </summary>
        /// <returns></returns>
        public virtual DynamicObjectCollection LoadMaterialIdListByBomId(long bomId, long materialId)
        {

            string sql = $@"/*dialect*/
-- 循环替代递归，适合超深层级BOM
DECLARE @Result TABLE (MaterialId bigint);
-- 第一层数据
INSERT INTO @Result
SELECT DISTINCT t3.FMATERIALID
FROM dbo.T_ENG_BOM t1
JOIN dbo.T_ENG_BOMCHILD t3 ON t1.FID = t3.FID
WHERE t1.FID = {bomId} AND t1.FMATERIALID = {materialId} AND t1.FFORBIDSTATUS = 'A';

-- 循环查询下级
WHILE @@ROWCOUNT > 0
BEGIN
    INSERT INTO @Result
    SELECT DISTINCT t3.FMATERIALID
    FROM dbo.T_ENG_BOM t1
    JOIN dbo.T_ENG_BOMCHILD t3 ON t1.FID = t3.FID
    WHERE t1.FFORBIDSTATUS = 'A'
      AND t1.FMATERIALID IN (SELECT MaterialId FROM @Result)
      AND t3.FMATERIALID NOT IN (SELECT MaterialId FROM @Result);   
END

-- 最终结果
SELECT DISTINCT MaterialId FROM @Result;
";

            return DBUtils.ExecuteDynamicObject(this.Context,sql); 

        }

        /// <summary>
        /// 根据bomId获取Bom下层明细行ID列表
        /// </summary>
        /// <returns></returns>
        public virtual DynamicObjectCollection LoadEntryIdListByBomId(long bomId)
        {
            string sql = $@"/*dialect*/
-- 循环替代递归，适合超深层级BOM
DECLARE @TopBomID INT = {bomId};
with cte as
(
	-- 顶层BOM
	select 
		t3.FENTRYID,
		t1.FMATERIALID as 父项物料ID,
		t3.FMATERIALID as 子项物料ID,
		t3.FBOMID,
		t1.FID as BOM内码,
		0 as BOM层次
	from dbo.T_ENG_BOM t1
	join T_ENG_BOMCHILD t3 on t1.fid = t3.FID
	where t1.FID = @TopBomID 
	  and t1.FFORBIDSTATUS = 'A'

	union all

	-- 递归下层
	select  
		t3.FENTRYID,
		t1.FMATERIALID as 父项物料ID,
		t3.FMATERIALID as 子项物料ID,
		t3.FBOMID,
		t1.FID as BOM内码,
		p.BOM层次+1 as BOM层次
	from cte P
	join dbo.T_ENG_BOM t1 on t1.FMATERIALID = p.子项物料ID
	join T_ENG_BOMCHILD t3 on t1.fid = t3.FID
	where t1.FFORBIDSTATUS = 'A' 
),
cte2 as
(
	select 
		FENTRYID,
		dense_rank() over(
			partition by 父项物料ID 
			order by 
				case when FBOMID = BOM内码 then 0 else 1 end, 
				BOM内码 desc
		) as RN
	from cte
)
select distinct FENTRYID 
from cte2 
where RN = 1 
order by FENTRYID;
";
            return DBUtils.ExecuteDynamicObject(this.Context, sql);

        }

        /// <summary>
        /// 根据materialId获取bomId
        /// </summary>
        /// <returns></returns>
        public virtual DynamicObjectCollection LoadIdByMaterialId(long materialId, long orgId)
        {

            string sql = $@"/*dialect*/
-- 根据物料内码+组织内码获取最新BOM的BOMID
SELECT TOP 1 
    t1.FID
FROM 
    T_ENG_BOM t1
WHERE 
    t1.FMATERIALID = 100326
    AND t1.FUSEORGID = 1  
    AND t1.FForbidStatus = 'A'  -- 未禁用
    AND t1.FDOCUMENTSTATUS = 'C'
-- 优先按版本号降序，再按修改时间降序（确保最新）
ORDER BY FNUMBER DESC
";

            return DBUtils.ExecuteDynamicObject(this.Context, sql);

        }
    }
}
