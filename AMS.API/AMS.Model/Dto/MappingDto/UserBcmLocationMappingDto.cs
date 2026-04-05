using System.Collections.Generic;

namespace AMS.Model.Dto.MappingDto
{
    public class UserBcmLocationMappingDto
    {
        public int UserId { get; set; }
        public List<int> LocationIds { get; set; } = new();
    }
}
