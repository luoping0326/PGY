using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS;
using System.Linq;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Util;
using Zd.WMS.PGY.Dto.BOS;

namespace Zd.WMS.PGY.Service.BOS
{
    /// <summary>
    /// 客户
    /// </summary>

    public class CustomerService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public CustomerService(Context context) : base(context, FormConstants.BD_Customer)
        {

        }

        /// <summary>
        /// 创建Customer
        /// </summary>
        /// <returns></returns>
        public virtual Customer CreateCustomer()
        {
            return new Customer(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual Customer LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new Customer(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 根据使用组织内码获取客户信息集合
        /// </summary>
        /// <param name="useOrgId"></param>
        /// <returns></returns>
        public virtual List<Customer> LoadByUseOrgId(long useOrgId)
        {
            string strSql = string.Empty;

            if (useOrgId > 0)
            {
                strSql = $"FUSEORGID = {useOrgId}";
            }

            DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData(strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
            {
                return InstanceHelper.BatchInstanceModel<Customer>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
            }

            return new List<Customer>();
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<Customer> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<Customer>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
                }
            }

            return new List<Customer>();
        }

        /// <summary>
        /// 根据内码集合，获取客户编码集合（仅ID和编码）
        /// </summary>
        /// <param name="pkIdList"></param>
        /// <returns></returns>
        public virtual DynamicObjectCollection GetCustomerNumberListByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count() > 0)
            {
                string strSql = $@"/*dialect*/
SELECT FCUSTID,
       FNUMBER
FROM   T_BD_CUSTOMER
WHERE  FCUSTID IN ({string.Join(",", pkIdList)})";

                return DBServiceHelper.ExecuteDynamicObject(this.Context, strSql);
            }

            return null;
        }

        /// <summary>
        /// 转换CustomerToOutputDto
        /// </summary>
        /// <param name="customer">customer</param>
        /// <returns></returns>
        public virtual CustomerOutput ConvertCustomerToOutputDto(Customer customer)
        {
            if (customer != null)
            {
                return new CustomerOutput
                {
                    CustomerId = customer.Id,
                    CustomerNumber = customer.Number,
                    CustomerName = customer.Name,

                    ShortName = customer.ShortName
                };
            }

            return null;
        }

        /// <summary>
        /// 转换CustomerToOutputDto
        /// </summary>
        /// <param name="customerList">customerList</param>
        /// <returns></returns>
        public virtual List<CustomerOutput> ConvertCustomerToOutputDto(List<Customer> customerList)
        {
            if (customerList != null && customerList.Count > 0)
            {
                return customerList.Select(p => this.ConvertCustomerToOutputDto(p)).ToList();
            }

            return new List<CustomerOutput>();
        }
    }
}