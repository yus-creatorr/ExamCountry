using Application.Responses;
using Application.DTOs;
using Domain.Models;

namespace Application.interfaces
{
    
    public interface ICityServices
    {
        Task<ApiResponse<bool>> AddCityAsync(AddCityDTOs dto);
        Task<ApiResponse<bool>> UpdateCityAsync(int id, AddCityDTOs dto);
        Task<ApiResponse<bool>> DeleteCityAsync(int id);
        Task<PagedResponse<City>> GetCitiesAsync(PaginationDTOs page);
        Task<PagedResponse<City>> GetCitiesOfCountryAsync(int countryId, PaginationDTOs page);
        Task<ApiResponse<City>> GetCityAsync(int id);
    }

}

