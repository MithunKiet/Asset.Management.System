using AMS.Model.Dto.MasterDto;
using AMS.Service.IRepository;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{
   
    public class CategoryController(ICategoryService category, ILogger<CategoryController> logger) : BaseAPIV1Controller
    {
        private readonly ICategoryService _category = category;
        private readonly ILogger<CategoryController> _logger = logger;
        #region Category

        [HttpPost("create-update")]
        public async Task<IActionResult> CreateCategoryAsync(CategoryMasterDto branch)
        {
            return Ok(await _category.CreateCategoryAsync(branch, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }


        [HttpGet("categories")]
        public async Task<IActionResult> GetCategoryAsync()
        {
            return Ok(await _category.GetCategoryAsync());
        }

        [HttpPatch("update-status")]
        public async Task<IActionResult> UpdateCategoryStatusAsync([FromQuery] int id)
        {
            return Ok(await _category.UpdateCategoryStatusAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteCategoryAsync([FromQuery] int id)
        {
            return Ok(await _category.DeleteCategoryAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }
        #endregion




        #region Sub-Category

        [HttpPost("subcategory/create-update")]
        public async Task<IActionResult> CreateSubCategoryAsync(SubCategoryMasterDto branch)
        {
            return Ok(await _category.CreateSubCategoryAsync(branch, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }


        [HttpGet("subcategory/sub-categories")]
        public async Task<IActionResult> GetSubCategoryAsync()
        {
            return Ok(await _category.GetSubCategoryAsync());
        }

        [HttpPatch("subcategory/update-status")]
        public async Task<IActionResult> UpdateSubCategoryStatusAsync([FromQuery] int id)
        {
            return Ok(await _category.UpdateSubCategoryStatusAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpDelete("subcategory/delete")]
        public async Task<IActionResult> DeleteSubCategoryAsync([FromQuery] int id)
        {
            return Ok(await _category.DeleteSubCategoryAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }
        #endregion

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync()
        {
            var fileContents = await _category.ExcelExportAsync();
            var fileName = $"CategoryMaster_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

    }
}
