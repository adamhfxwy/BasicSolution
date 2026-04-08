
using Microsoft.EntityFrameworkCore;

namespace LanTian.Solution.Core.Infrastructure.Utils
{
    public class ToDTOUtils
    {
    
        public static OperationLogDTO ToDTO(LanTianOperationLog entity)
        {
            OperationLogDTO dto = new OperationLogDTO();
            dto = CommonUtils.Mapper<OperationLogDTO, LanTianOperationLog>(entity);
            return dto;
        }
        public static ShiftInfoDTO ToDTO(LanTianShiftInfo entity)
        {
            ShiftInfoDTO dto = new ShiftInfoDTO();
            dto = CommonUtils.Mapper<ShiftInfoDTO, LanTianShiftInfo>(entity);
            return dto;
        }
        public static UserInfoDTO ToDTO(LanTianUserInfo entity)
        {
            UserInfoDTO dto = new UserInfoDTO();
            dto = CommonUtils.Mapper<UserInfoDTO, LanTianUserInfo>(entity);
            return dto;
        }
        public static DictionaryDTO ToDTO(LanTianDictionary entity)
        {
            DictionaryDTO dto = new DictionaryDTO();
            dto = CommonUtils.Mapper<DictionaryDTO, LanTianDictionary>(entity);
            return dto;
        }
        public static DeviceUpkeepDTO ToDTO(LanTianDeviceUpkeep entity)
        {
            DeviceUpkeepDTO dto = new DeviceUpkeepDTO();
            dto = CommonUtils.Mapper<DeviceUpkeepDTO, LanTianDeviceUpkeep>(entity);
            return dto;
        }
        public static DeviceUpkeepStatementDTO ToDTO(LanTianDeviceUpkeepStatement entity)
        {
            DeviceUpkeepStatementDTO dto = new DeviceUpkeepStatementDTO();
            dto = CommonUtils.Mapper<DeviceUpkeepStatementDTO, LanTianDeviceUpkeepStatement>(entity);
            switch (entity.IsTimeout)
            {
                case IsTimeoutEnum.否:
                    dto.IsTimeoutStr = "否";
                    break;
                case IsTimeoutEnum.是:
                    dto.IsTimeoutStr = "是";
                    break;

            }
            return dto;
        }
        public static DepartmentDTO ToDTO(LanTianDepartment entity)
        {
            DepartmentDTO dto = new DepartmentDTO();
            dto = CommonUtils.Mapper<DepartmentDTO, LanTianDepartment>(entity);
            if (entity.Employees != null && entity.Employees.Count() > 0)
            {
                dto.Employees = entity.Employees.Select(ToDTO).ToList();
            }
            if (entity.DepartmentLeader != null)
            {
                dto.LeaderCellphone = entity.DepartmentLeader.Cellphone;
                dto.EmployeeId = entity.DepartmentLeader.Id;
                dto.LeaderName = entity.DepartmentLeader.RealName;
            }
            return dto;
        }
        public static EmployeeDTO ToDTO(LanTianEmployee entity)
        {
            EmployeeDTO dto = new EmployeeDTO();
            dto = CommonUtils.Mapper<EmployeeDTO, LanTianEmployee>(entity);
            if (entity.Department != null)
            {
                dto.DepartmentName = entity.Department.DepartmentName;
            }
            if (entity.ShiftInfo != null)
            {
                dto.ShiftName = entity.ShiftInfo.ShiftName;
            }
            dto.Sex = (int)entity.Sex;
            dto.SexStr = entity.Sex.ToString();
            dto.LoginPermissions = (int)entity.LoginPermissions;
            dto.LoginPermissionsStr = entity.LoginPermissions.ToString();
            dto.Status = (int)entity.Status;
            dto.StatusStr = entity.Status.ToString();
            if (entity.Roles != null && entity.Roles.Count() > 0)
            {
                dto.RoleId = string.Join(',', entity.Roles.Select(x => x.Id));
                dto.RoleIds = entity.Roles.Select(x => x.Id).ToArray();
                dto.RoleName = string.Join(',', entity.Roles.Select(x => x.RoleName));
                dto.Permissions = entity.Roles.SelectMany(x => x.Permissions).Distinct().ToArray();
                dto.MobilePermissions = entity.Roles.SelectMany(x => x.MobilePermissions).Distinct().ToArray();
            }

            return dto;
        }
        public static MenuDTO ToDTO(LanTianMenu entity)
        {
            MenuDTO dto = new MenuDTO();
            dto = CommonUtils.Mapper<MenuDTO, LanTianMenu>(entity);
            dto.IsButton = (int)entity.IsButton;
            dto.IsButtonStr = entity.IsButton.ToString();
            return dto;
        }
        public static MobilePermissionsDTO ToDTO(LanTianMobilePermissions entity)
        {
            MobilePermissionsDTO dto = new MobilePermissionsDTO();
            dto = CommonUtils.Mapper<MobilePermissionsDTO, LanTianMobilePermissions>(entity);
            return dto;
        }
        public static RoleDTO ToDTO(LanTianRole entity)
        {
            RoleDTO dto = new RoleDTO();
            dto = CommonUtils.Mapper<RoleDTO, LanTianRole>(entity);
            if (entity.Employees != null && entity.Employees.Count() > 0)
            {
                dto.Employees = entity.Employees.Select(ToDTO).ToList();
            }
            return dto;
        }
        public static VersionAppDTO ToDTO(LanTianVersionApp entity)
        {
            VersionAppDTO dto = new VersionAppDTO();
            dto = CommonUtils.Mapper<VersionAppDTO, LanTianVersionApp>(entity);
            return dto;
        }

        public static FollowUpLevelInfoDTO ToDTO(LanTianFollowUpLevelInfo entity)
        {
            FollowUpLevelInfoDTO dto = new FollowUpLevelInfoDTO();
            dto = CommonUtils.Mapper<FollowUpLevelInfoDTO, LanTianFollowUpLevelInfo>(entity);
            return dto;
        }
        public static ProjectCategoryInfoDTO ToDTO(LanTianProjectCategoryInfo entity)
        {
            ProjectCategoryInfoDTO dto = new ProjectCategoryInfoDTO();
            dto = CommonUtils.Mapper<ProjectCategoryInfoDTO, LanTianProjectCategoryInfo>(entity);
            return dto;
        }
        public static CustomerDataInfoDTO ToDTO(LanTianCustomerDataInfo entity)
        {
            CustomerDataInfoDTO dto = new CustomerDataInfoDTO();
            dto = CommonUtils.Mapper<CustomerDataInfoDTO, LanTianCustomerDataInfo>(entity);
            if (entity.Employee != null)
            {
                dto.EmployeeName = entity.Employee.RealName;
            }
            if (entity.ProjectCategoryInfo != null)
            {
                dto.ProjectCategoryName = entity.ProjectCategoryInfo.CategoryName;
            }
            if (entity.FollowUpLevelInfo != null)
            {
                dto.Level = entity.FollowUpLevelInfo.Level;
            }
            dto.IsPay = entity.IsPay == null? null:(int)entity.IsPay;
            dto.IsPayStr = entity.IsPay == null ? null : entity.IsPay.ToString();
            dto.PaymentProgressStr =$"{entity.PaymentProgress}%";
            // 当前时间
        
            if (entity.ExpirationDate.HasValue)
            {
                DateTime now = DateTime.Now;
                // 到期时间（取值）
                DateTime expirationDate = entity.ExpirationDate.Value;

                // 计算时间差
                TimeSpan diff = expirationDate - now;

                // 相差天数（向下取整）
                int days = diff.Days;
                dto.DiffDays = days<= 0 ? 0 : days;
            }
            return dto;
        }
        public static int GetDays(DateTime? dateTime)
        {
            if (dateTime.HasValue)
            {
                DateTime now = DateTime.Now;
                // 到期时间（取值）
                DateTime expirationDate = dateTime.Value;

                // 计算时间差
                TimeSpan diff = expirationDate - now;

                // 相差天数（向下取整）
                int days = diff.Days;
                return days <= 0 ? 0 : days;
            }
            else
            {
                return 0;
            }
        }
        public static PaymentRecordDTO ToDTO(LanTianPaymentRecord entity)
        {
            PaymentRecordDTO dto = new PaymentRecordDTO();
            dto = CommonUtils.Mapper<PaymentRecordDTO, LanTianPaymentRecord>(entity);
            if (entity.CustomerData != null)
            {
                dto.CustomerName = entity.CustomerData.CustomerName;
                dto.ProjectName = entity.CustomerData.ProjectName;
                dto.ExpirationDate = entity.CustomerData.ExpirationDate;
                dto.EmployeeName = entity.CustomerData.Employee.RealName;
            }
          
            return dto;
        }
    }
}
