using Kingdee.BOS.Orm.DataEntity;
using System.Collections.Generic;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS;
using System.Linq;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.Base
{
    /// <summary>
    /// 辅助属性信息
    /// </summary>
    public class AuxProperty
    {
        #region

        /// <summary>
        /// 辅助属性内码
        /// </summary>
        public virtual long AuxPropertyId { get; set; } = 0;

        /// <summary>
        /// 辅助属性编码
        /// </summary>
        public virtual string AuxPropertyNumber
        {
            get
            {
                if (this.AuxPropertyDataList != null && AuxPropertyDataList.Count > 0)
                {
                    return string.Join(";", this.AuxPropertyDataList.Where(p => !string.IsNullOrWhiteSpace(p.AuxPropertyItemDataNumber)).Select(p => $"{p.AuxPropertyItemName}:{p.AuxPropertyItemDataNumber}"));
                }

                return string.Empty;
            }
        }

        /// <summary>
        /// 辅助属性名称
        /// </summary>
        public virtual string AuxPropertyName
        {
            get
            {
                if (this.AuxPropertyDataList != null && AuxPropertyDataList.Count > 0)
                {
                    return string.Join(";", this.AuxPropertyDataList.Where(p => !string.IsNullOrWhiteSpace(p.AuxPropertyItemDataName)).Select(p => $"{p.AuxPropertyItemName}:{p.AuxPropertyItemDataName}"));
                }

                return string.Empty;
            }
        }

        /// <summary>
        /// 辅助属性全名称（编码+名称）
        /// </summary>
        public virtual string AuxPropertyFullName
        {
            get
            {
                if (this.AuxPropertyDataList != null && AuxPropertyDataList.Count > 0)
                {
                    return string.Join(";", this.AuxPropertyDataList.Where(p => !string.IsNullOrWhiteSpace(p.AuxPropertyItemDataId)).Select(p => $"{p.AuxPropertyItemName}({p.AuxPropertyItemNumber}):{p.AuxPropertyItemDataName}({p.AuxPropertyItemDataNumber})"));
                }

                return string.Empty;
            }
        }

        /// <summary>
        /// 辅助属性值集合
        /// </summary>
        public virtual List<AuxPropertyData> AuxPropertyDataList { get; set; } = new List<AuxPropertyData>();

        #endregion
    }

    /// <summary>
    /// 辅助属性值信息
    /// </summary>
    public class AuxPropertyData
    {
        #region

        /// <summary>
        /// 辅助属性内码
        /// </summary>
        public virtual long AuxPropertyId { get; set; } = 0;

        /// <summary>
        /// 辅助属性项编码（字段名称）
        /// </summary>
        public virtual string AuxPropertyItemNumber { get; set; } = string.Empty;

        /// <summary>
        /// 辅助属性项名称
        /// </summary>
        public virtual string AuxPropertyItemName { get; set; } = string.Empty;

        /// <summary>
        /// 辅助属性项值内码
        /// </summary>
        public virtual string AuxPropertyItemDataId { get; set; } = string.Empty;

        /// <summary>
        /// 辅助属性项值编码
        /// </summary>
        public virtual string AuxPropertyItemDataNumber { get; set; } = string.Empty;

        /// <summary>
        /// 辅助属性项值名称
        /// </summary>
        public virtual string AuxPropertyItemDataName { get; set; } = string.Empty;

        #endregion
    }

    /// <summary>
    /// 辅助属性项信息
    /// </summary>
    public class AuxPropertyItem
    {
        #region

        /// <summary>
        /// 辅助属性项编码（字段名称）
        /// </summary>
        public virtual string AuxPropertyItemNumber { get; set; } = string.Empty;

        /// <summary>
        /// 辅助属性项名称
        /// </summary>
        public virtual string AuxPropertyItemName { get; set; } = string.Empty;

        #endregion
    }

    /// <summary>
    /// 辅助属性项值信息
    /// </summary>
    public class AuxPropertyItemData
    {
        #region


        /// <summary>
        /// 辅助属性项值内码
        /// </summary>
        public virtual string AuxPropertyItemDataId { get; set; } = string.Empty;

        /// <summary>
        /// 辅助属性项值编码
        /// </summary>
        public virtual string AuxPropertyItemDataNumber { get; set; } = string.Empty;

        /// <summary>
        /// 辅助属性项值名称
        /// </summary>
        public virtual string AuxPropertyItemDataName { get; set; } = string.Empty;

        #endregion
    }

    /// <summary>
    /// 辅助属性领域服务
    /// </summary>
    public class AuxPropertyService
    {
        private readonly Context _Context;
        /// <summary>
        /// 上下文对象
        /// </summary>
        public virtual Context Context
        {
            get { return this._Context; }
        }

        public AuxPropertyService(Context context)
        {
            this._Context = context;
        }


        /// <summary>
        /// 获取辅助属性信息
        /// </summary>
        /// <param name="auxPropertyId"></param>
        /// <returns></returns>
        public virtual AuxProperty GetAuxPropertyById(long auxPropertyId)
        {
            if (!(auxPropertyId > 0))
            {
                return null;
            }

            //获取辅助属性信息集合
            List<AuxProperty> auxPropertyList = this.GetAuxPropertyListByIdList(new List<long> { auxPropertyId });

            if (!(auxPropertyList != null && auxPropertyList.Count > 0))
            {
                return null;
            }

            return auxPropertyList[0];
        }

        /// <summary>
        /// 获取辅助属性信息集合
        /// </summary>
        /// <param name="auxPropertyIdList"></param>
        /// <returns></returns>
        public virtual List<AuxProperty> GetAuxPropertyListByIdList(List<long> auxPropertyIdList)
        {
            if (!(auxPropertyIdList != null && auxPropertyIdList.Count > 0))
            {
                return new List<AuxProperty>();
            }

            auxPropertyIdList = auxPropertyIdList.Where(p => p > 0).Distinct().OrderBy(p => p).ToList();

            if (!(auxPropertyIdList != null && auxPropertyIdList.Count > 0))
            {
                return new List<AuxProperty>();
            }

            string strSql = $@"/*dialect*/
SELECT * 
FROM   T_BD_FLEXSITEMDETAILV
WHERE  FID IN ({string.Join(",", auxPropertyIdList)})
ORDER BY FID ASC;";

            DynamicObjectCollection dynamicObjectCollection = DBServiceHelper.ExecuteDynamicObject(this._Context, strSql);

            if (!(dynamicObjectCollection != null && dynamicObjectCollection.Count > 0))
            {
                return new List<AuxProperty>();
            }

            //获取辅助属性项信息集合
            List<AuxPropertyItem> auxPropertyItemList = this.GetAuxPropertyItemList();

            if (!(auxPropertyItemList != null && auxPropertyItemList.Count > 0))
            {
                return new List<AuxProperty>();
            }

            //获取辅助属性值信息集合
            List<AuxPropertyData> auxPropertyDataList = new List<AuxPropertyData>();

            foreach (DynamicObject dynamicObject in dynamicObjectCollection)
            {
                foreach (AuxPropertyItem auxPropertyItem in auxPropertyItemList)
                {
                    string auxPropertyItemDataId = dynamicObject.GetPropertyValue<string>(auxPropertyItem.AuxPropertyItemNumber);

                    if (string.IsNullOrWhiteSpace(auxPropertyItemDataId))
                    {
                        continue;
                    }

                    auxPropertyDataList.Add(new AuxPropertyData
                    {
                        AuxPropertyId = dynamicObject.GetPropertyValue<long>("FID"),

                        AuxPropertyItemNumber = auxPropertyItem.AuxPropertyItemNumber,
                        AuxPropertyItemName = auxPropertyItem.AuxPropertyItemName,

                        AuxPropertyItemDataId = auxPropertyItemDataId,
                        AuxPropertyItemDataNumber = string.Empty,
                        AuxPropertyItemDataName = string.Empty
                    });
                }
            }

            if (!(auxPropertyDataList != null && auxPropertyDataList.Count > 0))
            {
                return new List<AuxProperty>();
            }

            //获取辅助属性项值信息集合
            List<AuxPropertyItemData> auxPropertyItemDataList = this.GetAuxPropertyItemDataListByIdList(auxPropertyDataList.Select(p => p.AuxPropertyItemDataId).Distinct().ToList());

            if (!(auxPropertyItemDataList != null && auxPropertyItemDataList.Count > 0))
            {
                return new List<AuxProperty>();
            }

            //获取辅助属性信息集合
            List<AuxProperty> auxPropertyList = new List<AuxProperty>();

            foreach (long auxPropertyId in auxPropertyIdList)
            {
                List<AuxPropertyData> auxPropertyDataFind = auxPropertyDataList.FindAll(p => p.AuxPropertyId == auxPropertyId);

                if (!(auxPropertyDataFind != null && auxPropertyDataFind.Count > 0))
                {
                    continue;
                }

                foreach (AuxPropertyData auxPropertyData in auxPropertyDataFind)
                {
                    AuxPropertyItemData auxPropertyItemData = auxPropertyItemDataList.Find(p => p.AuxPropertyItemDataId == auxPropertyData.AuxPropertyItemDataId);

                    if (auxPropertyItemData != null)
                    {
                        auxPropertyData.AuxPropertyItemDataNumber = auxPropertyItemData.AuxPropertyItemDataNumber;
                        auxPropertyData.AuxPropertyItemDataName = auxPropertyItemData.AuxPropertyItemDataName;
                    }
                }

                auxPropertyDataFind = auxPropertyDataFind.Where(p => !(string.IsNullOrWhiteSpace(p.AuxPropertyItemDataNumber) && string.IsNullOrWhiteSpace(p.AuxPropertyItemDataName))).OrderBy(p => p.AuxPropertyItemNumber).ToList();

                if (!(auxPropertyDataFind != null && auxPropertyDataFind.Count > 0))
                {
                    continue;
                }

                auxPropertyList.Add(new AuxProperty
                {
                    AuxPropertyId = auxPropertyId,
                    AuxPropertyDataList = auxPropertyDataFind
                });
            }

            return auxPropertyList;
        }


        /// <summary>
        /// 获取辅助属性项信息集合
        /// </summary>
        /// <returns></returns>
        public virtual List<AuxPropertyItem> GetAuxPropertyItemList()
        {
            string strSql = $@"/*dialect*/
SELECT a.FFLEXNUMBER       AS AuxPropertyItemNumber,
       ISNULL(b.FNAME, '') AS AuxPropertyItemName
FROM   T_BD_FLEXAUXPROPERTY AS a
       LEFT OUTER JOIN T_BD_FLEXAUXPROPERTY_L AS b
         ON a.FID = b.FID
            AND b.FLOCALEID = 2052
WHERE  a.FFORMID = 'BD_FLEXAUXPROPERTY'
       AND a.FDOCUMENTSTATUS = 'C'
       AND a.FFORBIDSTATUS = 'A'
ORDER BY a.FFLEXNUMBER ASC;";

            DynamicObjectCollection dynamicObjectCollection = DBServiceHelper.ExecuteDynamicObject(this._Context, strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
            {
                return dynamicObjectCollection.Select(p => new AuxPropertyItem
                {
                    AuxPropertyItemNumber = p.GetPropertyValue<string>("AuxPropertyItemNumber"),
                    AuxPropertyItemName = p.GetPropertyValue<string>("AuxPropertyItemName")
                }).OrderBy(p => p.AuxPropertyItemNumber).ToList();
            }

            return new List<AuxPropertyItem>();
        }

        /// <summary>
        /// 获取辅助属性项值信息集合
        /// </summary>
        /// <param name="auxPropertyItemDataIdList"></param>
        /// <returns></returns>
        public virtual List<AuxPropertyItemData> GetAuxPropertyItemDataListByIdList(List<string> auxPropertyItemDataIdList)
        {
            if (!(auxPropertyItemDataIdList != null && auxPropertyItemDataIdList.Count > 0))
            {
                return new List<AuxPropertyItemData>();
            }

            auxPropertyItemDataIdList = auxPropertyItemDataIdList.Where(p => !string.IsNullOrWhiteSpace(p)).Distinct().OrderBy(p => p).ToList();

            if (!(auxPropertyItemDataIdList != null && auxPropertyItemDataIdList.Count > 0))
            {
                return new List<AuxPropertyItemData>();
            }

            string strSql = $@"/*dialect*/
SELECT a.FENTRYID               AS AuxPropertyItemDataId,
       a.FNUMBER                AS AuxPropertyItemDataNumber,
       ISNULL(b.FDATAVALUE, '') AS AuxPropertyItemDataName
FROM   T_BAS_ASSISTANTDATAENTRY AS a
       LEFT OUTER JOIN T_BAS_ASSISTANTDATAENTRY_L AS b
         ON a.FENTRYID = b.FENTRYID
            AND b.FLOCALEID = 2052
WHERE  a.FENTRYID IN ('{string.Join("','", auxPropertyItemDataIdList)}')
ORDER BY a.FENTRYID ASC;";

            DynamicObjectCollection dynamicObjectCollection = DBServiceHelper.ExecuteDynamicObject(this._Context, strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
            {
                return dynamicObjectCollection.Select(p => new AuxPropertyItemData
                {
                    AuxPropertyItemDataId = p.GetPropertyValue<string>("AuxPropertyItemDataId"),
                    AuxPropertyItemDataNumber = p.GetPropertyValue<string>("AuxPropertyItemDataNumber"),
                    AuxPropertyItemDataName = p.GetPropertyValue<string>("AuxPropertyItemDataName")
                }).OrderBy(p => p.AuxPropertyItemDataId).ToList();
            }

            return new List<AuxPropertyItemData>();
        }
    }
}