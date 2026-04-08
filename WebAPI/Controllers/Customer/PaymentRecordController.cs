using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.Customer
{
    /// <summary>
    /// 回款记录维护接口
    /// </summary>
    [Authorize]
    [Route("customWeb/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "CustomerMgt")]
    [ApiController]
    public class PaymentRecordController : ControllerBase
    {
        private readonly IPaymentRecordService _paymentRecordService;
        private readonly ICustomerDataInfoService _customerDataInfoService;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="paymentRecordService"></param>
        public PaymentRecordController(IPaymentRecordService paymentRecordService, ICustomerDataInfoService customerDataInfoService)
        {
            _paymentRecordService = paymentRecordService;
            _customerDataInfoService = customerDataInfoService;
        }
        /// <summary>
        /// 分页查询列表
        /// </summary>
        /// <param name="query">查询模型</param>
        /// <returns>分页数据</returns>
        [HttpPost]
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody<PaymentRecordDTO>))]
        public async Task<ActionResult> GetPaymentRecordAsync(PaymentRecordQueryModel query)
        {
            query.OrderBy = "createTime";
            query.IsDescending = true;

            var result = await _paymentRecordService.GetAsync(query);
            return Ok(new ResponseBody<PaymentRecordDTO[]>(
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
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody<PaymentRecordDTO>))]
        public async Task<ActionResult> GetPaymentRecordByIdAsync(GetByIdModel model)
        {
            if (model.Id <= 0)
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "id不可为空"));

            var obj = await _paymentRecordService.GetByIdAsync(model.Id);

            return Ok(new ResponseBody<PaymentRecordDTO>(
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
        [Transactional]
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody))]
        public async Task<ActionResult> AddPaymentRecordAsync(PaymentRecordChangeModel model)
        {
            if (!model.CustomerDataId.HasValue || model.CustomerDataId.Value <= 0)
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "客户数据id不可为空"));
            }
            if (string.IsNullOrEmpty(model.PaymentDate))
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "回款日期不可为空"));
            }
            if (!model.Amount.HasValue || model.Amount.Value <= 0)
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "金额不可为空"));
            }
            var tuple = await _paymentRecordService.AddAsync(model);
            if (tuple.Item1 <= 0)
            {
                throw new ArgumentException("新增失败");
            }
            var res = await _customerDataInfoService.ChangePaymentCollectionAsync(model.CustomerDataId.Value,model.Amount.Value);
            return Ok(new ResponseBody(
               res.Item1 ? ResponseStatus.Ok.ToString() : ResponseStatus.Failed.ToString(),
               tuple.Item2));
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="model">编辑模型</param>
        /// <returns>执行结果</returns>
        [HttpPost]
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody))]
        public async Task<ActionResult> EditPaymentRecordAsync(PaymentRecordChangeModel model)
        {
            if (!model.Id.HasValue || model.Id.Value <= 0)
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "id不可为空"));
            }
            var tuple = await _paymentRecordService.EditAsync(model);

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
        public async Task<ActionResult> RemovePaymentRecordAsync(GetByIdModel model)
        {

            if ( model.Id <= 0)
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "id不可为空"));
            }
            var pay = await _paymentRecordService.GetByIdAsync(model.Id);
            if (pay == null)
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "未查到数据"));
            }
            var res = await _customerDataInfoService.ChangePaymentCollectionAsync(pay.CustomerDataId, -pay.Amount);
            if (!res.Item1)
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "修改客户数据回款金额失败"));
            }
            var tuple = await _paymentRecordService.RemoveAsync(model.Id);

            return Ok(new ResponseBody(
                tuple.Item1 ? ResponseStatus.Ok.ToString() : ResponseStatus.Failed.ToString(),
                tuple.Item2));
        }
    }
}
