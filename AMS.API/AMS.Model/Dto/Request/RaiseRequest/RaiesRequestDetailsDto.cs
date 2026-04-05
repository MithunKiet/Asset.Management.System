using AMS.Model.Enums;

namespace AMS.Model.Dto.Request.RaiseRequest
{

    public record RaiesRequestDto
    {
        public int Id { get; set; }
        public ICollection<RaiesRequestDetailsDto> RaiesRequestDetailsDto { get; set; }

    }




    public record RaiesRequestDetailsDto
    {
        public int Id { get; set; }
        public int StatusId { get; set; }
        public ItemType ItemType { get; set; }  // 
        public int Quantity { get; set; }
        public string Remarks { get; set; }

    }

   
   

     

}
