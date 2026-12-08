using API.DTO;
using API.Models;

namespace API.Interfaces
{
    public interface IPVZService
    {
        Task<Result<List<PickUpPointDTO>>> GetAllAsync();

        Task<PickUpPointDTO> CreateAsync(PickUpPointDTO address);

        Task<PickUpPointDTO> UpdateAsync(int id, PickUpPointDTO address);
    }
}
