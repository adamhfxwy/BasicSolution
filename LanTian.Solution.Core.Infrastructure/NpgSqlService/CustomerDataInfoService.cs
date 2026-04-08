using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LanTian.Solution.Core.Infrastructure.NpgSqlService
{
    public class CustomerDataInfoService : ICustomerDataInfoService
    {
        /// <summary>
        /// 仓储对象
        /// </summary>
        private readonly IRepository<LanTianCustomerDataInfo> _repository;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="repository">仓储依赖注入</param>
        public CustomerDataInfoService(IRepository<LanTianCustomerDataInfo> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// 新增
        /// </summary>
        public async Task<Tuple<long, string>> AddAsync(
            CustomerDataInfoChangeModel model,
            CancellationToken cancellationToken = default)
        {
            // 判断名称是否重复（未删除状态下）
            bool exists = await _repository.AnyAsync(
                x => x.CustomerName == model.CustomerName 
                && x.ProjectName == model.ProjectName 
                && x.ExpirationDate ==Convert.ToDateTime(model.ExpirationDate)  
                && x.WinningBidder == model.WinningBidder 
                && x.IsDeleted == IsDeletedEnum.未删除,
                cancellationToken);

            if (exists)
                return Tuple.Create(0L, "客户项目信息不能重复");


            // 创建实体
            var entity = new LanTianCustomerDataInfo(
                    model.LevelId,
                    model.CustomerName,
                    model.Region,
                    model.UnitNature,
                    model.ProjectCategoryId,
                    model.ProjectNumber,
                    model.ProjectName,
                    model.EmployeeId,
                    model.ProjectYear,
                    model.Content,                   
                    model.WinningBidder,                 
                    string.IsNullOrEmpty(model.SigningDate) ? null : Convert.ToDateTime(model.SigningDate),
                    string.IsNullOrEmpty(model.ExpirationDate) ? null : Convert.ToDateTime(model.ExpirationDate),
                    model.ServicePeriod,                   
                    model.AgentUnit,
                    model.AgentUnitContact,                   
                    model.IsPay,
                    model.WebsiteLink,
                    model.AgencyFee,
                    model.Budget,
                    model.PaymentCollection,
                    model.WinningAmount
                );

            // 插入数据库（立即保存）
            entity = await _repository.InsertAsync(entity, true, cancellationToken);

            return Tuple.Create(entity.Id, "success");
        }

        /// <summary>
        /// 编辑
        /// </summary>
        public async Task<Tuple<bool, string>> EditAsync(
            CustomerDataInfoChangeModel model,
            CancellationToken cancellationToken = default)
        {
            // 1. 查询原数据
            var obj = await _repository.FindAsync(model.Id!.Value);

            if (obj == null)
                return Tuple.Create(false, "数据不存在");

            #region 2. 计算“最终值”（关键点）

            // 如果前端没传，就用原值
            string customerName = model.CustomerName ?? obj.CustomerName;
            string projectName = model.ProjectName ?? obj.ProjectName;
            string winningBidder = model.WinningBidder ?? obj.WinningBidder;

            // 1. 定义为可空类型（避免默认值污染）
            DateTime? expirationDate = obj.ExpirationDate;

            // 2. 如果前端传了值，进行解析
            if (!string.IsNullOrEmpty(model.ExpirationDate))
            {
                if (!DateTime.TryParse(model.ExpirationDate, out var parsedDate))
                {
                    return Tuple.Create(false, "合同到期时间格式错误");
                }

                expirationDate = parsedDate;
            }

            // 3. 统一唯一性校验
            bool exists = await _repository.AnyAsync(
                x => x.Id != obj.Id &&
                     x.IsDeleted == IsDeletedEnum.未删除 &&
                     x.CustomerName == customerName &&
                     x.ProjectName == projectName &&
                     x.WinningBidder == winningBidder &&

                     // 关键：处理 nullable DateTime 比较
                     (
                         (x.ExpirationDate == expirationDate) ||
                         (x.ExpirationDate == null && expirationDate == null)
                     ),
                cancellationToken);

            if (exists)
            {
                return Tuple.Create(false, "该客户+项目+到期时间+中标单位组合已存在");
            }

            #endregion

            #region 4. 更新字段（只更新有变化的）

            if (!string.IsNullOrEmpty(model.CustomerName))
                obj.ChangeCustomerName(model.CustomerName);

            if (!string.IsNullOrEmpty(model.ProjectName))
                obj.ChangeProjectName(model.ProjectName);

            if (!string.IsNullOrEmpty(model.ExpirationDate))
                obj.ChangeExpirationDate(Convert.ToDateTime(model.ExpirationDate));

            if (!string.IsNullOrEmpty(model.WinningBidder))
                obj.ChangeWinningBidder(model.WinningBidder);

            if (model.LevelId.HasValue && model.LevelId > 0)
                obj.ChangeLevelId(model.LevelId.Value);

            if (!string.IsNullOrEmpty(model.Region))
                obj.ChangeRegion(model.Region);

            if (!string.IsNullOrEmpty(model.UnitNature))
                obj.ChangeUnitNature(model.UnitNature);


            if (model.ProjectCategoryId.HasValue && model.ProjectCategoryId > 0)
                obj.ChangeProjectCategoryId(model.ProjectCategoryId.Value);

            if (!string.IsNullOrEmpty(model.ProjectNumber))
                obj.ChangeProjectNumber(model.ProjectNumber);


            if (model.EmployeeId.HasValue && model.EmployeeId > 0)
                obj.ChangeEmployeeId(model.EmployeeId.Value);

            if (model.ProjectYear.HasValue)
                obj.ChangeProjectYear(model.ProjectYear.Value);

            if (!string.IsNullOrEmpty(model.Content))
                obj.ChangeContent(model.Content);

            if (model.Budget.HasValue)
                obj.ChangeBudget(model.Budget.Value);



            if (model.WinningAmount.HasValue)
            {
                obj.ChangeWinningAmount(model.WinningAmount.Value);
                obj.ChangePaymentProgress();
            }        

            if (!string.IsNullOrEmpty(model.SigningDate))
                obj.ChangeSigningDate(Convert.ToDateTime(model.SigningDate));

            if (!string.IsNullOrEmpty(model.ServicePeriod))
                obj.ChangeServicePeriod(model.ServicePeriod);            
              
            if (!string.IsNullOrEmpty(model.AgentUnit))
                obj.ChangeAgentUnit(model.AgentUnit);

            if (!string.IsNullOrEmpty(model.AgentUnitContact))
                obj.ChangeAgentUnitContact(model.AgentUnitContact);

            if (model.AgencyFee.HasValue)
                obj.ChangeAgencyFee(model.AgencyFee.Value);

            if (model.IsPay.HasValue)
                obj.ChangeIsPay(model.IsPay.Value);

            if (!string.IsNullOrEmpty(model.WebsiteLink))
                obj.ChangeWebsiteLink(model.WebsiteLink);

            #endregion

            #region 5. 保存

            await _repository.UpdateAsync(obj, true, cancellationToken);

            return Tuple.Create(true, "success");

            #endregion
        }
        ///// <summary>
        ///// 编辑
        ///// </summary>
        //public async Task<Tuple<bool, string>> EditAsync(
        //    CustomerDataInfoChangeModel model,
        //    CancellationToken cancellationToken = default)
        //{
        //    // 根据主键查询实体
        //    var obj = await _repository.FindAsync(model.Id!.Value);

        //    if (obj == null)
        //        return new Tuple<bool, string>(false, "数据不存在");

        //    if (!string.IsNullOrEmpty(model.CustomerName))
        //    {
        //        // 判断名称是否重复（未删除状态下）
        //        bool exists = await _repository.AnyAsync(
        //            x =>x.CustomerName == model.CustomerName
        //            && x.ProjectName == obj.ProjectName
        //            && x.ExpirationDate == obj.ExpirationDate
        //            && x.WinningBidder == obj.WinningBidder
        //                && x.Id != obj.Id &&
        //                x.IsDeleted == IsDeletedEnum.未删除,
        //            cancellationToken);

        //        if (exists)
        //        {
        //            return new Tuple<bool, string>(false, "客户名称不能重复");
        //        }

        //        obj.ChangeCustomerName(model.CustomerName);
        //    }
        //    if (!string.IsNullOrEmpty(model.ProjectName))
        //    {
        //        // 判断名称是否重复（未删除状态下）
        //        bool exists = await _repository.AnyAsync(
        //            x => x.CustomerName == obj.CustomerName
        //            && x.ProjectName == model.ProjectName
        //            && x.ExpirationDate == obj.ExpirationDate
        //            && x.WinningBidder == obj.WinningBidder
        //                && x.Id != obj.Id &&
        //                x.IsDeleted == IsDeletedEnum.未删除,
        //            cancellationToken);

        //        if (exists)
        //        {
        //            return new Tuple<bool, string>(false, "项目名称不能重复");
        //        }

        //        obj.ChangeProjectName(model.ProjectName);
        //    }
        //    if (!string.IsNullOrEmpty(model.ExpirationDate))
        //    {
        //        // 判断名称是否重复（未删除状态下）
        //        bool exists = await _repository.AnyAsync(
        //            x => x.CustomerName == obj.CustomerName
        //            && x.ProjectName == obj.ProjectName
        //            && x.ExpirationDate == Convert.ToDateTime(model.ExpirationDate)
        //            && x.WinningBidder == obj.WinningBidder
        //                && x.Id != obj.Id &&
        //                x.IsDeleted == IsDeletedEnum.未删除,
        //            cancellationToken);

        //        if (exists)
        //        {
        //            return new Tuple<bool, string>(false, "合同到期时间不能重复");
        //        }

        //        obj.ChangeExpirationDate(Convert.ToDateTime(model.ExpirationDate));
        //    }
        //    if (!string.IsNullOrEmpty(model.WinningBidder))
        //    {
        //        // 判断名称是否重复（未删除状态下）
        //        bool exists = await _repository.AnyAsync(
        //            x => x.CustomerName == obj.CustomerName
        //            && x.ProjectName == obj.ProjectName
        //            && x.ExpirationDate == obj.ExpirationDate
        //            && x.WinningBidder == model.WinningBidder
        //                && x.Id != obj.Id &&
        //                x.IsDeleted == IsDeletedEnum.未删除,
        //            cancellationToken);

        //        if (exists)
        //        {
        //            return new Tuple<bool, string>(false, "中标单位不能重复");
        //        }

        //        obj.ChangeWinningBidder(model.WinningBidder);
        //    }
        //    // 更新数据库
        //    await _repository.UpdateAsync(obj, true, cancellationToken);

        //    return new Tuple<bool, string>(true, "success");
        //}

        /// <summary>
        /// 软删除
        /// </summary>
        public async Task<Tuple<bool, string>> RemoveAsync(
            long id,
            CancellationToken cancellationToken = default)
        {
            var obj = await _repository.FindAsync(id);

            if (obj == null)
                return new Tuple<bool, string>(false, "数据不存在");

            // 调用BaseEntity中的软删除方法
            obj.ChangeIsDeleted();

            await _repository.UpdateAsync(obj, true, cancellationToken);

            return new Tuple<bool, string>(true, "success");
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        public async Task<Pagination<CustomerDataInfoDTO>> GetAsync(
            CustomerDataInfoQueryModel queryModel,
            CancellationToken cancellationToken = default)
        {
            var data = _repository.GetAllAsync();
            var now = DateTime.Now;
            var tuple = await CommonWhereBuilder.WhereBuilder(data, queryModel, cancellationToken);
            var list = await tuple.Item1.Select(x => new CustomerDataInfoDTO
            {
                Id = x.Id,              
                CreateTime = x.CreateTime,
                ServicePeriod = x.ServicePeriod,
                ExpirationDate = x.ExpirationDate,
                SigningDate = x.SigningDate,
                AgencyFee = x.AgencyFee,
                AgentUnit = x.AgentUnit,
                AgentUnitContact = x.AgentUnitContact,
                Budget=x.Budget,
                Content=x.Content,
                CustomerName=x.CustomerName,
                PaymentCollection=x.PaymentCollection,
                ProjectCategoryId=x.ProjectCategoryId,
                ProjectCategoryName= x.ProjectCategoryInfo.CategoryName,
                EmployeeId=x.EmployeeId,
                EmployeeName= x.Employee.RealName,
                IsPay= (int)x.IsPay,
                IsPayStr = x.IsPay.ToString(),
                PaymentProgress=x.PaymentProgress,
                PaymentProgressStr = x.PaymentProgress.HasValue? $"{x.PaymentProgress}%":"0.00%",
                LevelId =x.LevelId,
                Level = x.FollowUpLevelInfo.Level,
                ProjectName = x.ProjectName,
                ProjectNumber =x.ProjectNumber,
                ProjectYear =x.ProjectYear,
                Region = x.Region,
                UnitNature = x.UnitNature,
                WebsiteLink = x.WebsiteLink,
                WinningAmount =x.WinningAmount,
                WinningBidder = x.WinningBidder,
                DiffDays = ToDTOUtils.GetDays(x.ExpirationDate)
            }).OrderBy(x => x.ExpirationDate >= now ? 0 : 1)  // 关键排序1：未来优先
                .ThenBy(x => x.ExpirationDate)                 // 关键排序2：时间升序
                .ToListAsync(cancellationToken);
            return new Pagination<CustomerDataInfoDTO> { List = list, Total = tuple.Item2, Code = 1 };
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        public async Task<CustomerDataInfoDTO?> GetByIdAsync(long id)
        {
            var obj = await _repository.FindAsync(id, x => x.Include(x => x.Employee).Include(x => x.ProjectCategoryInfo).Include(x => x.FollowUpLevelInfo));

            if (obj == null)
                return null;

            return ToDTOUtils.ToDTO(obj);
        }
        /// <summary>
        /// 根据条件获取一条数据
        /// </summary>
        /// <param name="queryModel"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<CustomerDataInfoDTO> GetByPropAsync(CustomerDataInfoQueryModel queryModel, CancellationToken cancellationToken = default)
        {
            var exp = await CommonWhereBuilder.WhereBuilderToExp<LanTianCustomerDataInfo, CustomerDataInfoQueryModel>(queryModel, cancellationToken);//<LantianSimCardInfo, SimCardInfoQueryModel>
            var obj = await _repository.FindAsync(exp, cancellationToken, x => x.Include(x => x.Employee).Include(x => x.ProjectCategoryInfo).Include(x => x.FollowUpLevelInfo));
            if (obj != null)
            {
                return ToDTOUtils.ToDTO(obj);
            }
            else
            {
                return null;
            }
        }
        /// <summary>
        /// 是否存在
        /// </summary>
        public async Task<bool> AnyAsync(
            CustomerDataInfoQueryModel queryModel,
            CancellationToken cancellationToken = default)
        {
            var exp = await CommonWhereBuilder
                .WhereBuilderToExp<LanTianCustomerDataInfo, CustomerDataInfoQueryModel>(
                    queryModel,
                    cancellationToken);

            return await _repository.AnyAsync(exp, cancellationToken);
        }

        /// <summary>
        /// 统计数量
        /// </summary>
        public async Task<int> CountAsync(
            CustomerDataInfoQueryModel queryModel,
            CancellationToken cancellationToken = default)
        {
            var exp = await CommonWhereBuilder
                .WhereBuilderToExp<LanTianCustomerDataInfo, CustomerDataInfoQueryModel>(
                    queryModel,
                    cancellationToken);

            return await _repository.GetCountAsync(exp, cancellationToken);
        }
        /// <summary>
        /// 改变回款金额
        /// </summary>
        /// <param name="id"></param>
        /// <param name="amount"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<Tuple<bool, string>> ChangePaymentCollectionAsync(long id, decimal amount, CancellationToken cancellationToken = default)
        {
            // 1. 查询原数据
            var obj = await _repository.FindAsync(id);

            if (obj == null)
                return Tuple.Create(false, "数据不存在");
            obj.ChangePaymentCollection(amount);
            obj.ChangePaymentProgress();
            // 更新数据库
            await _repository.UpdateAsync(obj, true, cancellationToken);
            return new Tuple<bool, string>(true, "success");
        }
    }
}
