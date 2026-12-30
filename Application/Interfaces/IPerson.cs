using Application.Responses;
using Application.DTOs;
using Domain.Models;

namespace Application.interfaces
{
    
    public interface IPersonServices
    {
        Task<ApiResponse<bool>> AddPersonAsync(AddPersonDTOs dto);
        Task<ApiResponse<bool>> UpdatePersonAsync(int id, AddPersonDTOs dto);
        Task<ApiResponse<bool>> DeletePersonAsync(int id);
        Task<PagedResponse<Person>> GetPersonsAsync(PaginationDTOs page);
        Task<PagedResponse<Person>> GetPeopleFromCityAsync(int cityId, PaginationDTOs page);
        Task<ApiResponse<Person>> GetPersonAsync(int id);
    }

}

