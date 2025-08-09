using System.Numerics;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;
using TwoDegrees.MobilePlans.API.Data;
using TwoDegrees.MobilePlans.API.Interfaces;
using TwoDegrees.MobilePlans.API.Models;

namespace TwoDegrees.MobilePlans.API.Services
{
    public class MobilePlanService : IMobilePlanService
    {
        private readonly ApplicationDbContext _context;
        public MobilePlanService(ApplicationDbContext context) {
            _context = context;
        }
        public async Task<MobilePlan> AddAsync(MobilePlan mobilePlan)
        {
            await _context.AddAsync(mobilePlan);
            return mobilePlan;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var plan = await _context.MobilePlans.FindAsync(id);
            if (plan == null) return false;

            _context.MobilePlans.Remove(plan);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<MobilePlan>> GetAllAsync()
        {
            return await _context.MobilePlans.ToListAsync();
        }

        public async Task<MobilePlan?> GetByIdAsync(int id)
        {
            return await _context.MobilePlans.FindAsync(id);
        }

        public async Task<bool> UpdateAsync(MobilePlan mobilePlan)
        {
            _context.MobilePlans.Update(mobilePlan);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
