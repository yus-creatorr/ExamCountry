using Domain.Models;

namespace Domain.Interfaces;

public interface IPersonRepository
{
    Task<bool> AddPersonAsync(Person person);
    Task<bool> UpdatePersonAsync(Person person);
    Task<bool> DeletePersonAsync(int personId);
    Task<Person?> GetPersonByIdAsync(int personId);
    Task<List<Person>> GetAllPersonsAsync(int pageNumber, int pageSize);
    Task<int> CountPersonsAsync();
    Task<List<Person>> GetPeopleFromCityAsync(int cityId, int pageNumber, int pageSize);
    Task<int> CountPeopleFromCityAsync(int cityId);
}
