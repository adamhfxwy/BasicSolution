using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.Customer
{
    /// <summary>
    /// 项目类型维护接口
    /// </summary>
    [Authorize]
    [Route("customWeb/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "CustomerMgt")]
    [ApiController]
    public class ProjectCategoryInfoController : ControllerBase
    {
        private readonly IProjectCategoryInfoService _projectCategoryInfoService;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="projectCategoryInfoService"></param>
        public ProjectCategoryInfoController(IProjectCategoryInfoService projectCategoryInfoService)
        {
            _projectCategoryInfoService = projectCategoryInfoService;
        }
        /// <summary>
        /// 分页查询列表
        /// </summary>
        /// <param name="query">查询模型</param>
        /// <returns>分页数据</returns>
        [HttpPost]
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody<ProjectCategoryInfoDTO>))]
        public async Task<ActionResult> GetProjectCategoryInfoAsync(ProjectCategoryInfoQueryModel query)
        {
            query.OrderBy = "createTime";
            query.IsDescending = true;

            var result = await _projectCategoryInfoService.GetAsync(query);
            return Ok(new ResponseBody<ProjectCategoryInfoDTO[]>(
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
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody<ProjectCategoryInfoDTO>))]
        public async Task<ActionResult> GetProjectCategoryInfoByIdAsync(GetByIdModel model)
        {
            if (model.Id <= 0)
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "id不可为空"));

            var obj = await _projectCategoryInfoService.GetByIdAsync(model.Id);

            return Ok(new ResponseBody<ProjectCategoryInfoDTO>(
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
        public async Task<ActionResult> AddProjectCategoryInfoAsync(ProjectCategoryInfoChangeModel model)
        {
            if (string.IsNullOrEmpty(model.CategoryName))
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "类别名称不可为空"));
            }
            var tuple = await _projectCategoryInfoService.AddAsync(model);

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
        public async Task<ActionResult> EditProjectCategoryInfoAsync(ProjectCategoryInfoChangeModel model)
        {
            if (!model.Id.HasValue || model.Id.Value <= 0)
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "id不可为空"));
            }
            var tuple = await _projectCategoryInfoService.EditAsync(model);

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
        public async Task<ActionResult> RemoveProjectCategoryInfoAsync(GetByIdModel model)
        {
            var tuple = await _projectCategoryInfoService.RemoveAsync(model.Id);

            return Ok(new ResponseBody(
                tuple.Item1 ? ResponseStatus.Ok.ToString() : ResponseStatus.Failed.ToString(),
                tuple.Item2));
        }

    }
}
