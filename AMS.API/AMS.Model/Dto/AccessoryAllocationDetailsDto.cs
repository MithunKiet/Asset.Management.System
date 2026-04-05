using AMS.Model.Dto.ViewDto.Asset.AssetAcknowledge;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto
{
    public class AccessoryAllocationDetailsDto
    {
        public List<AccessoryDetailDto> Accessories { get; set; } = [];
        public UserAllocationInfoDto UserInfo { get; set; }
        public AcknowledgedByUser CreatedBy { get; set; }
    }

    public class AccessoryDetailDto
    {
        public string AccessoryName { get; set; }
        public string BrandName { get; set; }
        public string SerialNumber { get; set; }
        public int Quantity { get; set; }
        public string AssetName { get; set; }
        public string AssetSerialNumber { get; set; }
        public DateTime AllocationDate { get; set; }
        public string Remarks { get; set; }
    }

    public class UserAllocationInfoDto
    {
        public string FullName { get; set; }
        public string EmployeeCode { get; set; }
        public string DepartmentName { get; set; }
        public string DesignationName { get; set; }
        public string BranchName { get; set; }
        public string LocationName { get; set; }
        public string DepartmentHODName { get; set; }
        public string ITHODName { get; set; }
        public string ITManager { get; set; }
        public Guid RequestId { get; set; }
    }
}
