using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LanTian.Solution.Core.Infrastructure.NpgSqlService
{
    public class PaymentRecordService : IPaymentRecordService
    {
        /// <summary>
        /// 仓储对象
        /// </summary>
        private readonly IRepository<LanTianPaymentRecord> _repository;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="repository">仓储依赖注入</param>
        public PaymentRecordService(IRepository<LanTianPaymentRecord> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// 新增
        /// </summary>
        public async Task<Tuple<long, string>> AddAsync(
            PaymentRecordChangeModel model,
            CancellationToken cancellationToken = default)
        {
            // 创建实体
            var entity = new LanTianPaymentRecord(
                    Convert.ToDateTime(model.PaymentDate),
                    model.Amount.Value,
                    model.CustomerDataId.Value,
                    model.Remark
                );

            // 插入数据库（立即保存）
            entity = await _repository.InsertAsync(entity, true, cancellationToken);

            return  Tuple.Create(entity.Id, "success");
        }

        /// <summary>
        /// 编辑
        /// </summary>
        public async Task<Tuple<bool, string>> EditAsync(
            PaymentRecordChangeModel model,
            CancellationToken cancellationToken = default)
        {
            // 根据主键查询实体
            var obj = await _repository.FindAsync(model.Id!.Value);

            if (obj == null)
                return Tuple.Create(false, "数据不存在");

            if (!string.IsNullOrEmpty(model.Remark))
             obj.ChangeRemark(model.Remark);

            if (!string.IsNullOrEmpty(model.PaymentDate))
                obj.ChangePaymentDate(Convert.ToDateTime(model.PaymentDate));

            // 更新数据库
            await _repository.UpdateAsync(obj, true, cancellationToken);

            return Tuple.Create(true, "success");
        }

        /// <summary>
        /// 软删除
        /// </summary>
        public async Task<Tuple<bool, string>> RemoveAsync(
            long id,
            CancellationToken cancellationToken = default)
        {
            var obj = await _repository.FindAsync(id);

            if (obj == null)
                return Tuple.Create(false, "数据不存在");

            // 调用BaseEntity中的软删除方法
            obj.ChangeIsDeleted();

            await _repository.UpdateAsync(obj, true, cancellationToken);

            return Tuple.Create(true, "success");
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        public async Task<Pagination<PaymentRecordDTO>> GetAsync(
            PaymentRecordQueryModel queryModel,
            CancellationToken cancellationToken = default)
        {
            // 动态构建查询表达式
            var exp = await CommonWhereBuilder
                .WhereBuilderToExp<LanTianPaymentRecord, PaymentRecordQueryModel>(
                    queryModel,
                    cancellationToken);
            // 执行分页查询
            var list = await _repository
                .GetListOfWithIncludDataAsync(queryModel, exp, x=>x.Include(x=>x.CustomerData).Include(x => x.CustomerData.Employee), cancellationToken, true);

            // 转换为DTO
            var dto = list.List.Select(ToDTOUtils.ToDTO).ToList();

            return new Pagination<PaymentRecordDTO>
            {
                List = dto,
                Total = list.Total,
                Code = 1
            };
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        public async Task<PaymentRecordDTO?> GetByIdAsync(long id)
        {
            var obj = await _repository.FindAsync(id, x => x.Include(x => x.CustomerData).Include(x => x.CustomerData.Employee));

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
        public async Task<PaymentRecordDTO> GetByPropAsync(PaymentRecordQueryModel queryModel, CancellationToken cancellationToken = default)
        {
            var exp = await CommonWhereBuilder.WhereBuilderToExp<LanTianPaymentRecord, PaymentRecordQueryModel>(queryModel, cancellationToken);//<LantianSimCardInfo, SimCardInfoQueryModel>
            var obj = await _repository.FindAsync(exp, cancellationToken, x => x.Include(x => x.CustomerData).Include(x => x.CustomerData.Employee));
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
            PaymentRecordQueryModel queryModel,
            CancellationToken cancellationToken = default)
        {
            var exp = await CommonWhereBuilder
                .WhereBuilderToExp<LanTianPaymentRecord, PaymentRecordQueryModel>(
                    queryModel,
                    cancellationToken);

            return await _repository.AnyAsync(exp, cancellationToken);
        }

        /// <summary>
        /// 统计数量
        /// </summary>
        public async Task<int> CountAsync(
            PaymentRecordQueryModel queryModel,
            CancellationToken cancellationToken = default)
        {
            var exp = await CommonWhereBuilder
                .WhereBuilderToExp<LanTianPaymentRecord, PaymentRecordQueryModel>(
                    queryModel,
                    cancellationToken);

            return await _repository.GetCountAsync(exp, cancellationToken);
        }
    }
}
