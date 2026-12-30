using Application.Responses;
using Application.DTOs;
using Domain.Models;

namespace Application.interfaces
{
    
    public interface ICountryServices
    {
        Task<ApiResponse<bool>> AddCountryAsync(AddCountryDTOs dto);
        Task<ApiResponse<bool>> UpdateCountryAsync(int id, AddCountryDTOs dto);
        Task<ApiResponse<bool>> DeleteCountryAsync(int id);
        Task<PagedResponse<Country>> GetCountriesAsync(PaginationDTOs page);
        Task<ApiResponse<Country>> GetCountryAsync(int id);
    }

}

