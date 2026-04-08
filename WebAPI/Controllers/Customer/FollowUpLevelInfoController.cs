using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.Customer
{
    /// <summary>
    /// 跟进级别维护接口
    /// </summary>
    [Authorize]
    [Route("customWeb/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "CustomerMgt")]
    [ApiController]
    public class FollowUpLevelInfoController : ControllerBase
    {
        private readonly IFollowUpLevelInfoService  _followUpLevelInfoService;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="followUpLevelInfoService"></param>
        public FollowUpLevelInfoController(IFollowUpLevelInfoService followUpLevelInfoService)
        {
            _followUpLevelInfoService = followUpLevelInfoService;
        }



        /// <summary>
        /// 分页查询列表
        /// </summary>
        /// <param name="query">查询模型</param>
        /// <returns>分页数据</returns>
        [HttpPost]
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody<FollowUpLevelInfoDTO>))]
        public async Task<ActionResult> GetFollowUpLevelInfoAsync(FollowUpLevelInfoQueryModel query)
        {
            query.OrderBy = "createTime";
            query.IsDescending = true;

            var result = await _followUpLevelInfoService.GetAsync(query);
            return Ok(new ResponseBody<FollowUpLevelInfoDTO[]>(
                ResponseStatus.Ok.ToString(),
                "Success",
                result.List.ToArray(),
                result.Total));
        }

        /// <summary>
        /// 根据ID获取详情
        /// </summary>
        /// <param name="model">主键模型</param>
        /// <returns>设施详情</returns>
        [HttpPost]
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody<FollowUpLevelInfoDTO>))]
        public async Task<ActionResult> GetFollowUpLevelInfoByIdAsync(GetByIdModel model)
        {
            if (model.Id <= 0)
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "id不可为空"));

            var obj = await _followUpLevelInfoService.GetByIdAsync(model.Id);

            return Ok(new ResponseBody<FollowUpLevelInfoDTO>(
                ResponseStatus.Ok.ToString(),
                "Success",
                obj,
                1));
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="model">新增模型</param>
        /// <returns>执行结果</returns>
        [HttpPost]
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody))]
        public async Task<ActionResult> AddFollowUpLevelInfoAsync(FollowUpLevelInfoChangeModel model)
        {
            if (string.IsNullOrEmpty(model.Level))
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "级别不可为空"));
            }
            var tuple = await _followUpLevelInfoService.AddAsync(model);

            return Ok(new ResponseBody(
                tuple.Item1 > 0 ? ResponseStatus.Ok.ToString() : ResponseStatus.Failed.ToString(),
                tuple.Item2));
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="model">编辑模型</param>
        /// <returns>执行结果</returns>
        [HttpPost]
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody))]
        public async Task<ActionResult> EditFollowUpLevelInfoAsync(FollowUpLevelInfoChangeModel model)
        {
            if (!model.Id.HasValue || model.Id.Value <= 0)
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "id不可为空"));
            }
            var tuple = await _followUpLevelInfoService.EditAsync(model);

            return Ok(new ResponseBody(
                tuple.Item1 ? ResponseStatus.Ok.ToString() : ResponseStatus.Failed.ToString(),
                tuple.Item2));
        }

        /// <summary>
        /// 删除（软删除）
        /// </summary>
        /// <param name="model">主键模型</param>
        /// <returns>执行结果</returns>
        [HttpPost]
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody))]
        public async Task<ActionResult> RemoveFollowUpLevelInfoAsync(GetByIdModel model)
        {
            var tuple = await _followUpLevelInfoService.RemoveAsync(model.Id);

            return Ok(new ResponseBody(
                tuple.Item1 ? ResponseStatus.Ok.ToString() : ResponseStatus.Failed.ToString(),
                tuple.Item2));
        }
    }
}
