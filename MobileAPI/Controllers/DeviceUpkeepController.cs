using LanTian.Solution.Core.Domain.INpgSqlService;
using LanTian.Solution.Core.DTO.DeviceMaintain;
using LanTian.Solution.Core.ParameterModel.ChangeModel.DeviceMaintain;
using LanTian.Solution.Core.ParameterModel.QueryModel.DeviceMaintain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MobileAPI.Models;

namespace MobileAPI.Controllers
{
    /// <summary>
    /// 设备维护相关
    /// </summary>
    [Authorize]
    [Route("propertyMgtApp/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "DeviceMaintain")]
    [ApiController]
    public class DeviceUpkeepController : ControllerBase
    {
        private readonly IDeviceUpkeepService _deviceUpkeepService;
        public DeviceUpkeepController(IDeviceUpkeepService deviceUpkeepService)
        {
            _deviceUpkeepService = deviceUpkeepService;
        }
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="model"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(nameof(MobileDeviceUpkeep.EquipmentWhadd))]
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody))]
        public async Task<ActionResult> AddDeviceUpkeepAsync(DeviceUpkeepChangeModel model, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(model.DeviceNumber))
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), $"设备编号不可为空"));
            }
            if (string.IsNullOrEmpty(model.DeviceType))
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), $"设备类型不可为空"));
            }
            if (!model.UpkeepCycle.HasValue)
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), $"保养周期不可为空"));
            }
            var tuple = await _deviceUpkeepService.AddDeviceUpkeepAsync(model, cancellationToken);
            return Ok(new ResponseBody(tuple.Item1 > 0 ? ResponseStatus.Ok.ToString() : ResponseStatus.Failed.ToString(), tuple.Item2));
        }
        /// <summary>
        /// 根据条件查询列表
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckPermission(nameof(WebEquipmentWh.EquipmentWh))]
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody<DeviceUpkeepDTO>))]
        public async Task<ActionResult> GetDeviceUpkeepAsync(DeviceUpkeepQueryModel query, CancellationToken cancellationToken = default)
        {
            query.OrderBy = "createTime";
            query.IsDescending = true;
            var tuple = await _deviceUpkeepService.GetDeviceUpkeepAsync(query, cancellationToken);
            return Ok(new ResponseBody<DeviceUpkeepDTO[]>(ResponseStatus.Ok.ToString(), "Success", tuple.List.ToArray(), tuple.Total));
        }
        /// <summary>
        /// 根据id获取数据
        /// </summary>
        /// <param name="model"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckPermission(nameof(WebEquipmentWh.EquipmentWh))]
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody<DeviceUpkeepDTO>))]
        public async Task<ActionResult> GetDeviceUpkeepByIdAsync(GetByIdModel model)
        {
            if (model.Id <= 0)
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), $"id不可为空"));
            }
            var obj = await _deviceUpkeepService.GetDeviceUpkeepByIdAsync(model.Id);
            return Ok(new ResponseBody<DeviceUpkeepDTO>(ResponseStatus.Ok.ToString(), "Success", obj, 1));
        }
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="model"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(nameof(MobileDeviceUpkeep.EquipmentWhdel))]
        public async Task<ActionResult> RemoveDeviceUpkeepAsync(GetByIdModel model, CancellationToken cancellationToken = default)
        {
            if (model.Id <= 0)
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), $"id不可为空"));
            }
            var tuple = await _deviceUpkeepService.RemoveDeviceUpkeepAsync(model.Id, cancellationToken);
            return Ok(new ResponseBody(tuple.Item1 ? ResponseStatus.Ok.ToString() : ResponseStatus.Failed.ToString(), tuple.Item2));
        }
    }
}
