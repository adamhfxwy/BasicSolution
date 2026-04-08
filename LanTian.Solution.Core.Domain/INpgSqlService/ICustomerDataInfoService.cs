using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LanTian.Solution.Core.Domain.INpgSqlService
{
    public interface ICustomerDataInfoService : IServiceSupport
    {
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="model">新增数据模型</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>
        /// Item1：新增后的主键ID  
        /// Item2：执行结果说明
        /// </returns>
        Task<Tuple<long, string>> AddAsync(
            CustomerDataInfoChangeModel model,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="model">编辑数据模型（必须包含Id）</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>
        /// Item1：是否成功  
        /// Item2：执行结果说明
        /// </returns>
        Task<Tuple<bool, string>> EditAsync(
            CustomerDataInfoChangeModel model,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 软删除
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>
        /// Item1：是否成功  
        /// Item2：执行结果说明
        /// </returns>
        Task<Tuple<bool, string>> RemoveAsync(
            long id,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据条件分页查询
        /// </summary>
        /// <param name="queryModel">查询模型</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>分页数据结果</returns>
        Task<Pagination<CustomerDataInfoDTO>> GetAsync(
            CustomerDataInfoQueryModel queryModel,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据主键ID获取单条数据
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <returns>设施DTO对象</returns>
        Task<CustomerDataInfoDTO?> GetByIdAsync(long id);
        /// <summary>
        /// 根据条件获取一条数据
        /// </summary>
        /// <param name="queryModel"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<CustomerDataInfoDTO> GetByPropAsync(CustomerDataInfoQueryModel queryModel, CancellationToken cancellationToken = default);
        /// <summary>
        /// 根据条件判断是否存在数据
        /// </summary>
        /// <param name="queryModel">查询模型</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>是否存在</returns>
        Task<bool> AnyAsync(
            CustomerDataInfoQueryModel queryModel,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据条件统计数据条数
        /// </summary>
        /// <param name="queryModel">查询模型</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>数据条数</returns>
        Task<int> CountAsync(
            CustomerDataInfoQueryModel queryModel,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 改变回款金额
        /// </summary>
        /// <param name="model">编辑数据模型（必须包含Id）</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>
        /// Item1：是否成功  
        /// Item2：执行结果说明
        /// </returns>
        Task<Tuple<bool, string>> ChangePaymentCollectionAsync(long id, decimal amount,
            CancellationToken cancellationToken = default);
    }
}
