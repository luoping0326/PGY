using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.Metadata.FormElement;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm;
using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Core.Bill;
using Kingdee.BOS.Core;
using Kingdee.BOS;
using System;

namespace Zd.WMS.PGY.Util
{
    /// <summary>
    /// 表单视图
    /// </summary>
    public class BillViewHelper
    {
        /// <summary>
        /// 获取BillView，用于后台模拟手动单据输入
        /// </summary>
        /// <param name="context">上下文对象。</param>
        /// <param name="formId">业务对象唯一标识</param>
        /// <returns>返回IBillView对象，它的操作方法形同表单插件</returns>
        public static IBillView CreateBillView(Context context, string formId, string billTypeId = "")
        {
            //获取元数据模型
            FormMetadata formMetadata = (FormMetadata)MetaDataServiceHelper.Load(context, formId);

            /******创建单据打开参数*************/
            Form form = formMetadata.BusinessInfo.GetForm();

            BillOpenParameter billOpenParameter = new BillOpenParameter(form.Id, string.Empty)
            {
                Context = context,
                ServiceName = form.FormServiceName,
                PageId = Guid.NewGuid().ToString(),
                FormMetaData = formMetadata,
                LayoutId = formMetadata.GetLayoutInfo().Id,
                Status = OperationStatus.ADDNEW,
                PkValue = null,
                CreateFrom = CreateFrom.Default,
                ParentId = 0,
                GroupId = string.Empty,
                DefaultBillTypeId = string.IsNullOrEmpty(billTypeId) || string.IsNullOrWhiteSpace(billTypeId) ? null : billTypeId,
                DefaultBusinessFlowId = null
            };

            //设置参数，主业务组织修改时，不提示，直接创建新单
            billOpenParameter.SetCustomParameter("ShowConfirmDialogWhenChangeOrg", false);
            billOpenParameter.SetCustomParameter(FormConst.PlugIns, form.CreateFormPlugIns());

            //获取表单服务商
            IResourceServiceProvider resourceServiceProvider = formMetadata.BusinessInfo.GetForm().GetFormServiceProvider(true);

            IBillViewService billViewService = resourceServiceProvider.GetService(typeof(IDynamicFormView)) as IBillViewService;
            //初始化视图
            billViewService.Initialize(billOpenParameter, resourceServiceProvider);

            //表单视图
            IBillView billView = (IBillView)billViewService;
            //创建新的模型数据
            billView.CreateNewModelData();
            //主动触发插件的OnLoad事件
            billView.GetService<DynamicFormViewPlugInProxy>().FireOnLoad();

            //返回元数据
            if (form.FormIdDynamicProperty != null)
            {
                form.FormIdDynamicProperty.SetValue(billView.Model.DataObject, form.Id);
            }

            return billView;
        }

        /// <summary>
        /// 获取BillView，用于后台模拟手动单据输入
        /// </summary>
        /// <param name="context">上下文对象。</param>
        /// <param name="formId">业务对象唯一标识</param>
        /// <returns>返回IBillView对象，它的操作方法形同表单插件</returns>
        public static IDynamicFormView CreateDynamicFormView(Context context, string formId)
        {
            // 读取单据的元数据
            FormMetadata formMetadata = MetaDataServiceHelper.Load(context, formId) as FormMetadata;

            Form form = formMetadata.BusinessInfo.GetForm();

            // 创建用于引入数据的单据view
            Type type = Type.GetType("Kingdee.BOS.Web.DynamicForm.DynamicWebFormView,Kingdee.BOS.Web");

            // 开始初始化billView：
            // 指定FormId, LayoutId
            BillOpenParameter billOpenParameter = new BillOpenParameter(form.Id, formMetadata.GetLayoutInfo().Id)
            {
                // 数据库上下文
                Context = context,
                // 本单据模型使用的MVC框架
                ServiceName = form.FormServiceName,
                // 随机产生一个不重复的PageId，作为视图的标识
                PageId = Guid.NewGuid().ToString(),
                // 元数据
                FormMetaData = formMetadata,
                // 界面状态：新增 (修改、查看)
                Status = OperationStatus.ADDNEW,
                // 单据主键：不需要设置主键
                PkValue = null,
                // 界面创建目的：普通无特殊目的 （为工作流、为下推、为复制等）
                CreateFrom = CreateFrom.Default,
                // 基础资料分组维度：基础资料允许添加多个分组字段，每个分组字段会有一个分组维度
                // 具体分组维度Id，请参阅 form.FormGroups 属性
                GroupId = string.Empty,
                // 基础资料分组：如果需要为新建的基础资料指定所在分组，请设置此属性
                ParentId = 0,
                // 单据类型
                DefaultBillTypeId = string.Empty,
                // 业务流程
                DefaultBusinessFlowId = string.Empty
            };

            // 主业务组织改变时，不用弹出提示界面
            billOpenParameter.SetCustomParameter("ShowConfirmDialogWhenChangeOrg", false);

            // 插件
            List<AbstractDynamicFormPlugIn> abstractDynamicFormPlugInList = form.CreateFormPlugIns();
            billOpenParameter.SetCustomParameter(FormConst.PlugIns, abstractDynamicFormPlugInList);

            PreOpenFormEventArgs preOpenFormEventArgs = new PreOpenFormEventArgs(context, billOpenParameter);
            foreach (var abstractDynamicFormPlugIn in abstractDynamicFormPlugInList)
            {// 触发插件PreOpenForm事件，供插件确认是否允许打开界面
                abstractDynamicFormPlugIn.PreOpenForm(preOpenFormEventArgs);
            }

            if (preOpenFormEventArgs.Cancel == true)
            {// 插件不允许打开界面
                // 本案例不理会插件的诉求，继续....
            }

            // 创建视图加载参数对象，指定各种参数，如FormId, 视图(LayoutId)等
            // 动态领域模型服务提供类，通过此类，构建MVC实例
            IDynamicFormViewService dynamicFormViewService = (IDynamicFormViewService)Activator.CreateInstance(type);
            dynamicFormViewService.Initialize(billOpenParameter, form.GetFormServiceProvider());

            IDynamicFormView dynamicFormView = (IDynamicFormView)dynamicFormViewService;
            dynamicFormView.Model.DataObject = new DynamicObject(formMetadata.BusinessInfo.GetDynamicObjectType());

            return dynamicFormView;
        }
    }
}