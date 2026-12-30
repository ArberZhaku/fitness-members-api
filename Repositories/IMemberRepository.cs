using FitnessMembersAPI.Models;

namespace FitnessMembersAPI.Repositories
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(string? lastName = null);
        Task<Member?> GetByIdAsync(int id);
        Task<Member> CreateAsync(Member member);
        Task<Member?> UpdateAsync(int id, Member member);
        Task<bool> DeleteAsync(int id);
    }
}