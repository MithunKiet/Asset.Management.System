using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface ICategoryService
    {
        Task<Response<CategoryMasterDto>> CreateCategoryAsync(CategoryMasterDto category, string userId);
        Task<Response<List<CategoryDto>>> GetCategoryAsync();
        Task<Response<CategoryDto>> UpdateCategoryStatusAsync(int id, int userId);
        Task<Response<CategoryDto>> DeleteCategoryAsync(int id, int userId);

        Task<Response<SubCategoryMasterDto>> CreateSubCategoryAsync(SubCategoryMasterDto category, string userId);
        Task<Response<List<SubCategoryDto>>> GetSubCategoryAsync();
        Task<Response<SubCategoryDto>> UpdateSubCategoryStatusAsync(int id, int userId);
        Task<Response<SubCategoryDto>> DeleteSubCategoryAsync(int id, int userId);

        Task<byte[]> ExcelExportAsync();


    }
}
