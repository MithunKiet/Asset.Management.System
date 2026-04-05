using System;

namespace AMS.Model.Dto.ViewDto
{
    public class BCMLocationMappingDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public bool IsActive { get; set; }

        public bool IsMapped { get; set; }
    }
}
