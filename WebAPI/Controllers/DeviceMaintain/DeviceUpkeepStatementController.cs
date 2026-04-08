using LanTian.Solution.Core.DTO.DeviceMaintain;
using LanTian.Solution.Core.ParameterModel.ChangeModel.DeviceMaintain;
using LanTian.Solution.Core.ParameterModel.QueryModel.DeviceMaintain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LanTian.Solution.Core.SmartParkWebAPI.Controllers.DeviceMaintain
{
    /// <summary>
    /// 设备维护流水相关
    /// </summary>
    [Authorize]
    [Route("customWeb/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "DeviceMaintain")]
    [ApiController]
    public class DeviceUpkeepStatementController : ControllerBase
    {
        private readonly IDeviceUpkeepStatementService  _deviceUpkeepStatementService;
        private readonly IDeviceUpkeepService _deviceUpkeepService;

        public DeviceUpkeepStatementController(IDeviceUpkeepService deviceUpkeepService, IDeviceUpkeepStatementService deviceUpkeepStatementService)
        {
            _deviceUpkeepService = deviceUpkeepService;
            _deviceUpkeepStatementService = deviceUpkeepStatementService;
        }
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="model"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(nameof(WebEquipmentFlow.EquipmentFlowadd))]
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody))]
        public async Task<ActionResult> AddDeviceUpkeepStatementAsync(DeviceUpkeepStatementChangeModel model, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(model.DeviceNumber))
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), $"设备编号不可为空"));
            }
            if (string.IsNullOrEmpty(model.DeviceType))
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), $"设备类型不可为空"));
            }
            if (string.IsNullOrEmpty(model.RealityUpkeepTime))
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), $"实际保养时间不可为空"));
            }
            var deviceUpkeep = await _deviceUpkeepService.GetDeviceUpkeepByPropAsync(new DeviceUpkeepQueryModel { DeviceNumber=model.DeviceNumber,DeviceType=model.DeviceType});
            if (deviceUpkeep==null)
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), $"的设为维护数据不存在"));             
            }
            model.UpkeepCycle = deviceUpkeep.UpkeepCycle;
            model.ThisUpkeepTime = deviceUpkeep.UpkeepLastDate;
            if (deviceUpkeep.UpkeepLastDate.HasValue)
            {
                if (Convert.ToDateTime(model.RealityUpkeepTime) > deviceUpkeep.UpkeepLastDate)
                {
                    model.IsTimeout = IsTimeoutEnum.是;
                }
                else
                {
                    model.IsTimeout = IsTimeoutEnum.否;
                }
            }
            else
            {
                model.IsTimeout = IsTimeoutEnum.否;
            }
            var tuple = await _deviceUpkeepStatementService.AddDeviceUpkeepStatementAsync(model, cancellationToken);
            return Ok(new ResponseBody(tuple.Item1 > 0 ? ResponseStatus.Ok.ToString() : ResponseStatus.Failed.ToString(), tuple.Item2));
        }
        /// <summary>
        /// 根据条件查询列表
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckPermission(nameof(WebEquipmentFlow.EquipmentFlow))]
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody<DeviceUpkeepStatementDTO>))]
        public async Task<ActionResult> GetDeviceUpkeepStatementAsync(DeviceUpkeepStatementQueryModel query, CancellationToken cancellationToken = default)
        {
            query.OrderBy = "createTime";
            query.IsDescending = true;
            var tuple = await _deviceUpkeepStatementService.GetDeviceUpkeepStatementAsync(query, cancellationToken);
            return Ok(new ResponseBody<DeviceUpkeepStatementDTO[]>(ResponseStatus.Ok.ToString(), "Success", tuple.List.ToArray(), tuple.Total));
        }
        /// <summary>
        /// 根据id获取数据
        /// </summary>
        /// <param name="model"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckPermission(nameof(WebEquipmentFlow.EquipmentFlow))]
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody<DeviceUpkeepStatementDTO>))]
        public async Task<ActionResult> GetDeviceUpkeepStatementByIdAsync(GetByIdModel model)
        {
            if (model.Id <= 0)
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), $"id不可为空"));
            }
            var obj = await _deviceUpkeepStatementService.GetDeviceUpkeepStatementByIdAsync(model.Id);
            return Ok(new ResponseBody<DeviceUpkeepStatementDTO>(ResponseStatus.Ok.ToString(), "Success", obj, 1));
        }
        /// <summary>
        /// 根据字段获取一条数据
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(nameof(WebEquipmentFlow.EquipmentFlow))]
        [SwaggerResponse(0, "返回数据属性注释", typeof(DeviceUpkeepStatementDTO))]
        public async Task<ActionResult> GetDeviceUpkeepStatementByPropsAsync(DeviceUpkeepStatementQueryModel query, CancellationToken cancellationToken = default)
        {
            var obj = await _deviceUpkeepStatementService.GetDeviceUpkeepStatementByPropAsync(query, cancellationToken);
            return Ok(new ResponseBody<DeviceUpkeepStatementDTO>(ResponseStatus.Ok.ToString(), "Success", obj, 1));
        }

    }
}
