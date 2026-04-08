using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LanTian.Solution.Core.Infrastructure.NpgSqlService
{
    public class FollowUpLevelInfoService:IFollowUpLevelInfoService
    {
        /// <summary>
        /// 仓储对象
        /// </summary>
        private readonly IRepository<LanTianFollowUpLevelInfo> _repository;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="repository">仓储依赖注入</param>
        public FollowUpLevelInfoService(IRepository<LanTianFollowUpLevelInfo> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// 新增
        /// </summary>
        public async Task<Tuple<long, string>> AddAsync(
            FollowUpLevelInfoChangeModel model,
            CancellationToken cancellationToken = default)
        {
            // 判断名称是否重复（未删除状态下）
            bool exists = await _repository.AnyAsync(
                x => x.Level == model.Level &&
                     x.IsDeleted == IsDeletedEnum.未删除,
                cancellationToken);

            if (exists)
                return new Tuple<long, string>(0, "级别不能重复");


            // 创建实体
            var entity = new LanTianFollowUpLevelInfo(
               model.Level
                );

            // 插入数据库（立即保存）
            entity = await _repository.InsertAsync(entity, true, cancellationToken);

            return new Tuple<long, string>(entity.Id, "success");
        }

        /// <summary>
        /// 编辑
        /// </summary>
        public async Task<Tuple<bool, string>> EditAsync(
            FollowUpLevelInfoChangeModel model,
            CancellationToken cancellationToken = default)
        {
            // 根据主键查询实体
            var obj = await _repository.FindAsync(model.Id!.Value);

            if (obj == null)
                return new Tuple<bool, string>(false, "数据不存在");

            if (!string.IsNullOrEmpty(model.Level))
            {
                // 判断名称是否重复（未删除状态下）
                bool exists = await _repository.AnyAsync(
                    x => x.Level == model.Level && x.Id != obj.Id &&
                         x.IsDeleted == IsDeletedEnum.未删除,
                    cancellationToken);

                if (exists)
                {
                    return new Tuple<bool, string>(false, "级别不能重复");
                }

                obj.ChangeLevel(model.Level);
            }           
            // 更新数据库
            await _repository.UpdateAsync(obj, true, cancellationToken);

            return new Tuple<bool, string>(true, "success");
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
                return new Tuple<bool, string>(false, "数据不存在");

            // 调用BaseEntity中的软删除方法
            obj.ChangeIsDeleted();

            await _repository.UpdateAsync(obj, true, cancellationToken);

            return new Tuple<bool, string>(true, "success");
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        public async Task<Pagination<FollowUpLevelInfoDTO>> GetAsync(
            FollowUpLevelInfoQueryModel queryModel,
            CancellationToken cancellationToken = default)
        {
            // 动态构建查询表达式
            var exp = await CommonWhereBuilder
                .WhereBuilderToExp<LanTianFollowUpLevelInfo, FollowUpLevelInfoQueryModel>(
                    queryModel,
                    cancellationToken);
            // 执行分页查询
            var list = await _repository
                .GetListOfWithIncludDataAsync(queryModel, exp, null, cancellationToken, true);

            // 转换为DTO
            var dto = list.List.Select(ToDTOUtils.ToDTO).ToList();

            return new Pagination<FollowUpLevelInfoDTO>
            {
                List = dto,
                Total = list.Total,
                Code = 1
            };
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        public async Task<FollowUpLevelInfoDTO?> GetByIdAsync(long id)
        {
            var obj = await _repository.FindAsync(id);

            if (obj == null)
                return null;

            return ToDTOUtils.ToDTO(obj);
        }
        public async Task<FollowUpLevelInfoDTO> GetByPropAsync(FollowUpLevelInfoQueryModel queryModel, CancellationToken cancellationToken = default)
        {
            var exp = await CommonWhereBuilder.WhereBuilderToExp<LanTianFollowUpLevelInfo, FollowUpLevelInfoQueryModel>(queryModel, cancellationToken);//<LantianSimCardInfo, SimCardInfoQueryModel>
            var obj = await _repository.FindAsync(exp, cancellationToken);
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
            FollowUpLevelInfoQueryModel queryModel,
            CancellationToken cancellationToken = default)
        {
            var exp = await CommonWhereBuilder
                .WhereBuilderToExp<LanTianFollowUpLevelInfo, FollowUpLevelInfoQueryModel>(
                    queryModel,
                    cancellationToken);

            return await _repository.AnyAsync(exp, cancellationToken);
        }

        /// <summary>
        /// 统计数量
        /// </summary>
        public async Task<int> CountAsync(
            FollowUpLevelInfoQueryModel queryModel,
            CancellationToken cancellationToken = default)
        {
            var exp = await CommonWhereBuilder
                .WhereBuilderToExp<LanTianFollowUpLevelInfo, FollowUpLevelInfoQueryModel>(
                    queryModel,
                    cancellationToken);

            return await _repository.GetCountAsync(exp, cancellationToken);
        }
    }
}
