using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using System.Linq;
using Kingdee.BOS.Core.BusinessFlow;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Util;
using Zd.WMS.PGY.Dto.BOS;
using Kingdee.BOS.ServiceHelper;

namespace Zd.WMS.PGY.Service.BOS
{
    /// <summary> 
    /// 物料 
    /// </summary>  

    public class MaterialService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public MaterialService(Context context) : base(context, FormConstants.BD_Material)
        {

        }

        /// <summary>
        /// 创建Material
        /// </summary>
        /// <returns></returns>
        public virtual Material CreateMaterial()
        {
            return new Material(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual Material LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new Material(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByNumber
        /// </summary>
        /// <param name="useOrgId">useOrgId</param>
        /// <param name="number">number</param>
        /// <returns></returns>
        public virtual Material LoadByNumber(long useOrgId, string number)
        {
            if (useOrgId > 0 && !string.IsNullOrWhiteSpace(number))
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FUSEORGID = {useOrgId} AND FNUMBER = '{number}'");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return new Material(dynamicObjectCollection[0], this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<Material> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FMATERIALID IN ({string.Join(",", pkIdList)})");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<Material>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
                }

                return new List<Material>();
            }

            return new List<Material>();
        }

        /// <summary>
        /// 根据使用组织内码和物料编码获取物料信息集合（模糊匹配）
        /// </summary>
        /// <param name="useOrgId"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        public virtual List<Material> LoadByNumberFuzzy(long useOrgId, string number)
        {
            if (useOrgId > 0 && !string.IsNullOrWhiteSpace(number))
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FUSEORGID = {useOrgId} AND FNUMBER LIKE '%{number}%'");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<Material>(dynamicObjectCollection, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByFilter
        /// </summary>
        /// <param name="input">input</param>
        /// <returns></returns>
        public virtual List<Material> LoadByFilter(MaterialInput input)
        {
            string sqlStr = $" FUSEORGID = {input.OrgId} ";

            if (!string.IsNullOrWhiteSpace(input.MaterialNumber))
            {
                sqlStr += $" AND FNUMBER LIKE '%{input.MaterialNumber}%' ";
            }

            if (!string.IsNullOrWhiteSpace(input.MaterialName))
            {
                sqlStr += $" AND FNAME LIKE '%{input.MaterialName}%' ";
            }

            if (!string.IsNullOrWhiteSpace(input.Specification))
            {
                sqlStr += $" AND FSPECIFICATION LIKE '%{input.Specification}%' ";
            }

            if (!string.IsNullOrWhiteSpace(input.SearchInfo))
            {
                sqlStr += $" AND (FNUMBER LIKE '%{input.SearchInfo}%' OR FNAME LIKE '%{input.SearchInfo}%' OR FSPECIFICATION LIKE '%{input.SearchInfo}%' ";
            }

            DynamicObject[] dynamicObjectCollection = base.LoadByFilterString(sqlStr);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
            {
                return InstanceHelper.BatchInstanceModel<Material>(dynamicObjectCollection, this.Context);
            }

            return null;
        }

        /// <summary>
        /// 转换MaterialToOutputDto
        /// </summary>
        /// <param name="material">material</param>
        /// <returns></returns>
        public virtual MaterialOutput ConvertMaterialToOutputDto(Material material)
        {
            if (material != null)
            {
                return new MaterialOutput
                {
                    MaterialId = material.Id,
                    MaterialNumber = material.Number,
                    MaterialName = material.Name,

                    OldNumber = material.OldNumber,
                    Specification = material.Specification,
                    MnemonicCode = material.MnemonicCode,

                    BaseUnitId = material.BaseUnitId,
                    BaseUnitNumber = material.BaseUnitNumber,
                    BaseUnitName = material.BaseUnitName,

                    MaterialGroupId = material.MaterialGroupId,
                    MaterialGroupNumber = material.MaterialGroupNumber,
                    MaterialGroupName = material.MaterialGroupName
                };
            }

            return null;
        }

        /// <summary>
        /// 转换MaterialToOutputDto
        /// </summary>
        /// <param name="materialList">materialList</param>
        /// <returns></returns>
        public virtual List<MaterialOutput> ConvertMaterialToOutputDto(List<Material> materialList)
        {
            if (materialList != null && materialList.Count > 0)
            {
                return materialList.Select(p => this.ConvertMaterialToOutputDto(p)).ToList();
            }

            return new List<MaterialOutput>();
        }

        /// <summary>
        /// 获取物料信息集合
        /// </summary>
        /// <param name="whereString"></param>
        /// <returns></returns>
        public List<MaterialOutput> GetMaterialOutputList(MaterialInput input)
        {
            string whereString = $"WHERE t1.FDOCUMENTSTATUS = 'C' AND t1.FUSEORGID = {input.OrgId}";

            if (!string.IsNullOrWhiteSpace(input.MaterialNumber))
            {
                whereString += $" AND t1.FNUMBER LIKE '%{input.MaterialNumber}%' ";
            }

            if (!string.IsNullOrWhiteSpace(input.MaterialName))
            {
                whereString += $" AND t2.FNAME LIKE '%{input.MaterialName}%' ";
            }

            if (!string.IsNullOrWhiteSpace(input.Specification))
            {
                whereString += $" AND t2.FSPECIFICATION LIKE '%{input.Specification}%' ";
            }

            if (!string.IsNullOrWhiteSpace(input.SearchInfo))
            {
                whereString += $" AND (t1.FNUMBER LIKE '%{input.SearchInfo}%' OR t2.FNAME LIKE '%{input.SearchInfo}%' OR t2.FSPECIFICATION LIKE '%{input.SearchInfo}%') ";
            }

            string strSql = $@"/*dialect*/
SELECT 
	t1.FMATERIALID			AS MaterialId
	,t1.FNUMBER				AS MaterialNumber
	,t1.FOLDNUMBER			AS OldNumber
	,t2.FNAME				AS MaterialName
	,t2.FSPECIFICATION		AS Specification
	,t1.FMNEMONICCODE		AS MnemonicCode
	,t4.FISBASEUNIT			AS BaseUnitId
	,t4.FNUMBER				AS BaseUnitNumber
	,t41.FNAME				AS BaseUnitName
	,t5.FID					AS MaterialGroupId
	,t5.FNUMBER				AS MaterialGroupNumber
	,t51.FNAME				AS MaterialGroupName
FROM
T_BD_MATERIAL AS t1
       LEFT OUTER JOIN T_BD_MATERIAL_L AS t2
         ON t1.FMATERIALID = t2.FMATERIALID
            AND t2.FLOCALEID = 2052

		LEFT JOIN T_BD_MATERIALBASE t3
		ON t1.FMATERIALID = t3.FMATERIALID

		LEFT OUTER JOIN T_BD_UNIT AS t4
	     ON t3.FBASEUNITID= t4.FUNITID
	   LEFT OUTER JOIN T_BD_UNIT_L AS t41
	     ON t3.FBASEUNITID = t41.FUNITID
		    AND t41.FLOCALEID = 2052

		LEFT JOIN T_BD_MATERIALGROUP t5
		ON t1.FMATERIALGROUP = t5.FID
		LEFT OUTER JOIN T_BD_MATERIALGROUP_L AS t51
	     ON t5.FID = t51.FID
		    AND t51.FLOCALEID = 2052
{whereString}
ORDER BY t1.FMATERIALID ASC;";

            DynamicObjectCollection dynamicObjectCollection = DBServiceHelper.ExecuteDynamicObject(this.Context, strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
            {
                return dynamicObjectCollection.Select(p => new MaterialOutput
                {
                    MaterialId = p.GetPropertyValue<long>("MaterialId"),
                    MaterialNumber = p.GetPropertyValue<string>("MaterialNumber"),
                    MaterialName = p.GetPropertyValue<string>("MaterialName"),

                    OldNumber = p.GetPropertyValue<string>("OldNumber"),
                    Specification = p.GetPropertyValue<string>("Specification"),
                    MnemonicCode = p.GetPropertyValue<string>("MnemonicCode"),

                    BaseUnitId = p.GetPropertyValue<long>("BaseUnitId"),
                    BaseUnitNumber = p.GetPropertyValue<string>("BaseUnitNumber"),
                    BaseUnitName = p.GetPropertyValue<string>("BaseUnitName"),

                    MaterialGroupId = p.GetPropertyValue<long>("MaterialGroupId"),
                    MaterialGroupNumber = p.GetPropertyValue<string>("MaterialGroupNumber"),
                    MaterialGroupName = p.GetPropertyValue<string>("MaterialGroupName")
                }).ToList();
            }

            return new List<MaterialOutput>();
        }
    }
}