using FitnessMembersAPI.Data;
using FitnessMembersAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessMembersAPI.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly FitnessDbContext _context;

        public MemberRepository(FitnessDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Member>> GetAllAsync(string? lastName = null)
        {
            var query = _context.Members
                .Include(m => m.FitnessClass)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(lastName))
            {
                query = query.Where(m => m.LastName.Contains(lastName));
            }

            return await query.ToListAsync();
        }

        public async Task<Member?> GetByIdAsync(int id)
        {
            return await _context.Members
                .Include(m => m.FitnessClass)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Member> CreateAsync(Member member)
        {
            _context.Members.Add(member);
            await _context.SaveChangesAsync();
            return member;
        }

        public async Task<Member?> UpdateAsync(int id, Member member)
        {
            var existingMember = await _context.Members.FindAsync(id);

            if (existingMember == null)
                return null;

            existingMember.FirstName = member.FirstName;
            existingMember.LastName = member.LastName;
            existingMember.Email = member.Email;
            existingMember.DateOfBirth = member.DateOfBirth;
            existingMember.FitnessClassId = member.FitnessClassId;

            await _context.SaveChangesAsync();

            return existingMember;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var member = await _context.Members.FindAsync(id);

            if (member == null)
                return false;

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}