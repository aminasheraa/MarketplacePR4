using API.DTO;
using API.Interfaces;
using API.Models;
using Microsoft.EntityFrameworkCore;


namespace API.Services
{
    public class PVZService : IPVZService
    {
        private MarketPlacePR4Context _dbContext;
        public PVZService(MarketPlacePR4Context dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<List<PickUpPointDTO>>> GetAllAsync()
        {

            List<PickUpPointDTO> pvz = await _dbContext.PickUpPoints.Select(p => new PickUpPointDTO(
                p.ID,
                p.Address))
                .ToListAsync();

            return new Result<List<PickUpPointDTO>>
            {
                Status = ResultStatus.Success,
                Data = pvz
            };
        }

        public async Task<PickUpPointDTO> CreateAsync(PickUpPointDTO pickup)
        {
            var newPickup = new PickUpPoint
            {
                Address = pickup.Address
            };
            _dbContext.PickUpPoints.Add(newPickup);

            await _dbContext.SaveChangesAsync();
            return new PickUpPointDTO(
                newPickup.ID, 
                newPickup.Address);
        }
        public async Task<PickUpPointDTO> UpdateAsync(int id, PickUpPointDTO pickup)
        {
            var existingPickup = await _dbContext.PickUpPoints.FirstOrDefaultAsync(p => p.ID == id);
            if (existingPickup == null)
            {
                return null;
            }
            existingPickup.Address = pickup.Address;

            await _dbContext.SaveChangesAsync();
            return new PickUpPointDTO(
                existingPickup.ID, 
                existingPickup.Address);
        }
    }

}

