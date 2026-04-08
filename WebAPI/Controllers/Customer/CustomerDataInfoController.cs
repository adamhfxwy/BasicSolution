using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using System.ComponentModel;
using LicenseContext = OfficeOpenXml.LicenseContext;

namespace WebAPI.Controllers.Customer
{
    /// <summary>
    /// 客户数据维护接口
    /// </summary>
    [Authorize]
    [Route("customWeb/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "CustomerMgt")]
    [ApiController]
    public class CustomerDataInfoController : ControllerBase
    {
        private readonly ICustomerDataInfoService _customerDataInfoService;
        private readonly IFollowUpLevelInfoService _followUpLevelInfoService;
        private readonly IProjectCategoryInfoService _projectCategoryInfoService;
        private readonly IEmployeeService _employeeService;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="customerDataInfoService"></param>
        public CustomerDataInfoController(ICustomerDataInfoService customerDataInfoService, IFollowUpLevelInfoService followUpLevelInfoService, IProjectCategoryInfoService projectCategoryInfoService, IEmployeeService employeeService)
        {
            _customerDataInfoService = customerDataInfoService;
            _followUpLevelInfoService = followUpLevelInfoService;
            _projectCategoryInfoService = projectCategoryInfoService;
            _employeeService = employeeService;
        }
        /// <summary>
        /// 分页查询列表
        /// </summary>
        /// <param name="query">查询模型</param>
        /// <returns>分页数据</returns>
        [HttpPost]
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody<CustomerDataInfoDTO>))]
        public async Task<ActionResult> GetCustomerDataInfoAsync(CustomerDataInfoQueryModel query)
        {
            query.OrderBy = "ExpirationDate";
            query.IsDescending = false;

            var result = await _customerDataInfoService.GetAsync(query);
            return Ok(new ResponseBody<CustomerDataInfoDTO[]>(
                ResponseStatus.Ok.ToString(),
                "Success",
                result.List.ToArray(),
                result.Total));
        }

        /// <summary>
        /// 项目信息导出
        /// </summary>
        [HttpPost]
        [SwaggerResponse(0, "返回数据属性注释", typeof(CustomerDataInfoDTO))]
        public async Task<ActionResult> ExportCustomerDataInfoAsync(CustomerDataInfoQueryModel query)
        {
            var tuple = await _customerDataInfoService.GetAsync(query);
            var result = tuple.List;

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using ExcelPackage package = new ExcelPackage();
            ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("导出信息");

            #region 表头

            worksheet.Cells[1, 1].Value = "No";
            worksheet.Cells[1, 2].Value = "级别";
            worksheet.Cells[1, 3].Value = "客户名称";
            worksheet.Cells[1, 4].Value = "行政区域";
            worksheet.Cells[1, 5].Value = "单位性质";
            worksheet.Cells[1, 6].Value = "项目类别";
            worksheet.Cells[1, 7].Value = "项目编号";
            worksheet.Cells[1, 8].Value = "负责人";
            worksheet.Cells[1, 9].Value = "项目日期";
            worksheet.Cells[1, 10].Value = "招标内容";
            worksheet.Cells[1, 11].Value = "招标预算";
            worksheet.Cells[1, 12].Value = "中标单位";
            worksheet.Cells[1, 13].Value = "中标金额";
            worksheet.Cells[1, 14].Value = "合同签订时间";
            worksheet.Cells[1, 15].Value = "合同到期时间";
            worksheet.Cells[1, 16].Value = "剩余时间";
            worksheet.Cells[1, 17].Value = "服务期限";
            worksheet.Cells[1, 18].Value = "已回款";
            worksheet.Cells[1, 19].Value = "代理单位";
            worksheet.Cells[1, 20].Value = "代理机构联系方式";
            worksheet.Cells[1, 21].Value = "代理费";
            worksheet.Cells[1, 22].Value = "是否缴纳";
            worksheet.Cells[1, 23].Value = "网站链接";

            #endregion

            #region 数据填充

            for (int i = 0; i < result.Count; i++)
            {
                var item = result[i];

                worksheet.Cells[i + 2, 1].Value = i + 1;
                worksheet.Cells[i + 2, 2].Value = item.Level;
                worksheet.Cells[i + 2, 3].Value = item.CustomerName;
                worksheet.Cells[i + 2, 4].Value = item.Region;
                worksheet.Cells[i + 2, 5].Value = item.UnitNature;
                worksheet.Cells[i + 2, 6].Value = item.ProjectCategoryName;
                worksheet.Cells[i + 2, 7].Value = item.ProjectNumber;
                worksheet.Cells[i + 2, 8].Value = item.EmployeeName;
                worksheet.Cells[i + 2, 9].Value = item.ProjectYear;
                worksheet.Cells[i + 2, 10].Value = item.Content;
                worksheet.Cells[i + 2, 11].Value = item.Budget;
                worksheet.Cells[i + 2, 12].Value = item.WinningBidder;
                worksheet.Cells[i + 2, 13].Value = item.WinningAmount;
                worksheet.Cells[i + 2, 14].Value = item.SigningDate.HasValue? item.SigningDate.Value.ToShortDateString():"";
                worksheet.Cells[i + 2, 15].Value = item.ExpirationDate.HasValue ? item.ExpirationDate.Value.ToShortDateString() : "";
                worksheet.Cells[i + 2, 16].Value = item.DiffDays;
                worksheet.Cells[i + 2, 17].Value = item.ServicePeriod;
                worksheet.Cells[i + 2, 18].Value = item.PaymentCollection;
                worksheet.Cells[i + 2, 19].Value = item.AgentUnit;
                worksheet.Cells[i + 2, 20].Value = item.AgentUnitContact;
                worksheet.Cells[i + 2, 21].Value = item.AgencyFee;
                worksheet.Cells[i + 2, 22].Value = item.IsPayStr;
                worksheet.Cells[i + 2, 23].Value = item.WebsiteLink;
            }

            #endregion

            #region 样式处理（重点）

            int totalRows = result.Count + 1;
            int totalCols = 23;

            // ===== 表头加粗 + 居中 + 背景色 =====
            using (var header = worksheet.Cells[1, 1, 1, totalCols])
            {
                header.Style.Font.Bold = true;
                header.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                header.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
            }

            // ===== 全表边框（包含内部网格）=====
            using (var all = worksheet.Cells[1, 1, totalRows, totalCols])
            {
                all.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                all.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                all.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                all.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                // 自动换行
                all.Style.WrapText = true;

                // 垂直居中
                all.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
            }

            // ===== 冻结首行 =====
            worksheet.View.FreezePanes(2, 1);

            // ===== 自动列宽（替代你手动设置列宽）=====
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            #endregion

            #region 导出

            var bytes = package.GetAsByteArray();

            return File(
                bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"项目信息.xlsx");

            #endregion
        }
        /// <summary>
        /// 批量导入项目信息
        /// </summary>
        /// <param name="queryModel"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> ImportCustomerDataInfoAsync([FromForm] IFormCollection formCollection)
        {
            FormFileCollection fileCollection = (FormFileCollection)formCollection.Files;
            IFormFile file = fileCollection.FirstOrDefault();
            if (file == null || file.Length <= 0)
            {
                return new JsonResult(new { success = false, msg = "请选择导入文件！", result = "" });
            }


            if (!Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                return new JsonResult(new { success = false, msg = "请选择导入文件为.xlsx的后缀名!", result = "" });
            }
            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage(stream);
            StringBuilder sb = new StringBuilder();
            ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
            int rowCount = 0;

            // 最大行
            int maxRow = worksheet.Dimension.End.Row;

            // 最大列
            int maxCol = worksheet.Dimension.End.Column;
            int ColCount = 0;


            for (int col = 1; col <= maxCol; col++)
            {
                if (!string.IsNullOrWhiteSpace(worksheet.Cells[1, col].Text))
                {
                    ColCount++;
                }
            }
            for (int row = 1; row <= maxRow; row++)
            {
                // 判断该行是否有任意一个单元格有值
                bool hasValue = worksheet.Cells[row, 1, row, ColCount]
                    .Any(c => c.Value != null && !string.IsNullOrEmpty(c.Text));

                if (hasValue)
                {
                    rowCount++;
                }
            }


            int sucesseCount = 0;
            DateTime importDate = DateTime.Now;
            string msg = string.Empty;
            for (int row = 2; row <= rowCount; row++)
            {
                bool isBreak = false;
                CustomerDataInfoChangeModel entity = new CustomerDataInfoChangeModel();
                for (int col = 1; col <= ColCount; col++)
                {
                    if (isBreak)
                    {
                        break;
                    }
                    switch (col)
                    {
                        case 1:
                            var level = worksheet.Cells[row, col].Value == null ? null : Convert.ToString(worksheet.Cells[row, col].Value)?.Trim();
                            if (!string.IsNullOrEmpty(level))
                            {
                                var res =  await _followUpLevelInfoService.GetByPropAsync(new FollowUpLevelInfoQueryModel { Level = level });
                                if (res!=null)
                                {
                                    entity.LevelId = res.Id;
                                }
                            }
                            break;
                        case 2:
                            entity.CustomerName = worksheet.Cells[row, col].Value == null ? null : Convert.ToString(worksheet.Cells[row, col].Value)?.Trim();
                            if (string.IsNullOrEmpty(entity.CustomerName))
                            {
                                isBreak = true;
                                msg += $"第{row}行的数据导入失败，原因为：客户名称不能为空";
                                break;
                            }
                            break;
                        case 3:
                            entity.Region = worksheet.Cells[row, col].Value == null ? null : Convert.ToString(worksheet.Cells[row, col].Value)?.Trim();                           
                            break;
                        case 4:
                            entity.UnitNature = worksheet.Cells[row, col].Value == null ? null : Convert.ToString(worksheet.Cells[row, col].Value)?.Trim();
                            break;
                        case 5:
                            var category = worksheet.Cells[row, col].Value == null ? null : Convert.ToString(worksheet.Cells[row, col].Value)?.Trim();
                            if (!string.IsNullOrEmpty(category))
                            {
                                var res = await _projectCategoryInfoService.GetByPropAsync(new  ProjectCategoryInfoQueryModel { CategoryName = category });
                                if (res != null)
                                {
                                    entity.ProjectCategoryId = res.Id;
                                }
                            }
                            break;
                        case 6:
                            entity.ProjectNumber = worksheet.Cells[row, col].Value == null ? null : Convert.ToString(worksheet.Cells[row, col].Value)?.Trim();
                            break;
                        case 7:
                            entity.ProjectName = worksheet.Cells[row, col].Value == null ? null : Convert.ToString(worksheet.Cells[row, col].Value)?.Trim();
                            if (string.IsNullOrEmpty(entity.ProjectName))
                            {
                                isBreak = true;
                                msg += $"第{row}行的数据导入失败，原因为：项目名称不能为空";
                                break;
                            }
                            break;
                        case 8:
                            var emp = worksheet.Cells[row, col].Value == null ? null : Convert.ToString(worksheet.Cells[row, col].Value)?.Trim();
                            if (!string.IsNullOrEmpty(emp))
                            {
                                var res = await _employeeService.GetEmployeeByPropAsync(new  EmployeeQueryModel { RealName = emp });
                                if (res != null)
                                {
                                    entity.EmployeeId = res.Id;
                                }
                            }
                            break;
                        case 9:
                            entity.ProjectYear = worksheet.Cells[row, col].Value == null ? null : Convert.ToInt32(worksheet.Cells[row, col].Value);                         
                            break;
                        case 10:
                            entity.Content = worksheet.Cells[row, col].Value == null ? null : Convert.ToString(worksheet.Cells[row, col].Value)?.Trim();                          
                            break;
                        case 11:
                            entity.Budget = worksheet.Cells[row, col].Value == null ? null : Convert.ToDecimal(worksheet.Cells[row, col].Value);                         
                            break;
                        case 12:
                            entity.WinningBidder = worksheet.Cells[row, col].Value == null ? null : Convert.ToString(worksheet.Cells[row, col].Value)?.Trim();
                            if (string.IsNullOrEmpty(entity.WinningBidder))
                            {
                                isBreak = true;
                                msg += $"第{row}行的数据导入失败，原因为：中标单位不能为空";
                                break;
                            }
                            break;
                        case 13:
                            entity.WinningAmount = worksheet.Cells[row, col].Value == null ? null : Convert.ToDecimal(worksheet.Cells[row, col].Value);                          
                            break;
                        case 14:
                            entity.SigningDate = worksheet.Cells[row, col].Value == null ? null : Convert.ToString(worksheet.Cells[row, col].Value)?.Trim();
                            if (string.IsNullOrEmpty(entity.SigningDate))
                            {
                                isBreak = true;
                                msg += $"第{row}行的数据导入失败，原因为：合同签订时间不能为空";
                                break;
                            }
                            break;
                        case 15:
                            entity.ExpirationDate = worksheet.Cells[row, col].Value == null ? null : Convert.ToString(worksheet.Cells[row, col].Value)?.Trim();
                            if (string.IsNullOrEmpty(entity.ExpirationDate))
                            {
                                isBreak = true;
                                msg += $"第{row}行的数据导入失败，原因为：合同到期时间不能为空";
                                break;
                            }
                            break;
                        case 16:
                            entity.ServicePeriod = worksheet.Cells[row, col].Value == null ? null : Convert.ToString(worksheet.Cells[row, col].Value)?.Trim();                          
                            break;
                        case 17:
                            entity.PaymentCollection = worksheet.Cells[row, col].Value == null ? null : Convert.ToDecimal(worksheet.Cells[row, col].Value);                           
                            break;
                        case 18:
                            entity.AgentUnit = worksheet.Cells[row, col].Value == null ? null : Convert.ToString(worksheet.Cells[row, col].Value)?.Trim();                          
                            break;
                        case 19:
                            entity.AgentUnitContact = worksheet.Cells[row, col].Value == null ? null : Convert.ToString(worksheet.Cells[row, col].Value)?.Trim();                          
                            break;
                        case 20:
                            entity.AgencyFee = worksheet.Cells[row, col].Value == null ? null : Convert.ToDecimal(worksheet.Cells[row, col].Value);
                            break;
                        case 21:
                            entity.IsPay = worksheet.Cells[row, col].Value == null ? null : (YesOrNoEnum)Convert.ToInt32(worksheet.Cells[row, col].Value);                          
                            break;
                        case 22:
                            entity.WebsiteLink = worksheet.Cells[row, col].Value == null ? null : Convert.ToString(worksheet.Cells[row, col].Value)?.Trim();                         
                            break;
                    }

                }
                if (!isBreak)
                {
                    var isOk = await _customerDataInfoService.AddAsync(entity);
                    if (isOk.Item1 > 0)
                    {
                        sucesseCount++;
                    }
                    else
                    {
                        msg += $"{entity.CustomerName}-{entity.ProjectName}-{entity.WinningBidder}-{entity.SigningDate}-{entity.ExpirationDate}的数据导入失败，原因为：{isOk.Item2}，";
                    }
                }
            }
            return Ok(new
            {
                Status = "Ok",
                SuccessCount = sucesseCount,
                msg = msg
            });
        }

        /// <summary>
        /// 根据ID获取详情
        /// </summary>
        /// <param name="model">主键模型</param>
        /// <returns>设施详情</returns>
        [HttpPost]
        [SwaggerResponse(0, "返回数据属性注释", typeof(ResponseBody<CustomerDataInfoDTO>))]
        public async Task<ActionResult> GetCustomerDataInfoByIdAsync(GetByIdModel model)
        {
            if (model.Id <= 0)
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "id不可为空"));

            var obj = await _customerDataInfoService.GetByIdAsync(model.Id);

            return Ok(new ResponseBody<CustomerDataInfoDTO>(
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
        public async Task<ActionResult> AddCustomerDataInfoAsync(CustomerDataInfoChangeModel model)
        {
            if (string.IsNullOrEmpty(model.CustomerName))
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "客户名称不可为空"));
            }
            if (string.IsNullOrEmpty(model.ProjectName))
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "项目名称不可为空"));
            }
            if (string.IsNullOrEmpty(model.WinningBidder))
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "中标单位不可为空"));
            }
            if (string.IsNullOrEmpty(model.SigningDate))
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "合同签订时间不可为空"));
            }
            if (string.IsNullOrEmpty(model.ExpirationDate))
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "合同到期时间不可为空"));
            }
            var tuple = await _customerDataInfoService.AddAsync(model);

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
        public async Task<ActionResult> EditCustomerDataInfoAsync(CustomerDataInfoChangeModel model)
        {
            if (!model.Id.HasValue || model.Id.Value <= 0)
            {
                return Ok(new ResponseBody(ResponseStatus.Failed.ToString(), "id不可为空"));
            }
            var tuple = await _customerDataInfoService.EditAsync(model);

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
        public async Task<ActionResult> RemoveCustomerDataInfoAsync(GetByIdModel model)
        {
            var tuple = await _customerDataInfoService.RemoveAsync(model.Id);

            return Ok(new ResponseBody(
                tuple.Item1 ? ResponseStatus.Ok.ToString() : ResponseStatus.Failed.ToString(),
                tuple.Item2));
        }

    }
}
