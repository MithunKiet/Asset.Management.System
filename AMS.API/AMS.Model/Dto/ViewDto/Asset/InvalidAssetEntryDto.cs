using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.Asset
{
    public class InvalidAssetEntryDto
    {
        public string Type { get; set; }       // "Branch", "Make", "Model"
        public string Value { get; set; }      // The actual invalid entry
    }
}
