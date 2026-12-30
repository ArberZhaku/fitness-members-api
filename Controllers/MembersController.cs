
using FitnessMembersAPI.DTOs;
using FitnessMembersAPI.Models;
using FitnessMembersAPI.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FitnessMembersAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MembersController : ControllerBase
    {
        private readonly IMemberRepository _repository;

        public MembersController(IMemberRepository repository)
        {
            _repository = repository;
        }

        private static MemberDto ToDto(Member member)
        {
            return new MemberDto
            {
                Id = member.Id,
                FirstName = member.FirstName,
                LastName = member.LastName,
                Email = member.Email,
                DateOfBirth = member.DateOfBirth,
                MembershipStartDate = member.MembershipStartDate,
                FitnessClassId = member.FitnessClassId,
                FitnessClass = member.FitnessClass == null ? null : new FitnessClassDto
                {
                    Id = member.FitnessClass.Id,
                    Name = member.FitnessClass.Name,
                    Instructor = member.FitnessClass.Instructor,
                    Schedule = member.FitnessClass.Schedule
                }
            };
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? lastName)
        {
            var members = await _repository.GetAllAsync(lastName);
            return Ok(members.Select(ToDto));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var member = await _repository.GetByIdAsync(id);

            if (member == null)
                return NotFound();

            return Ok(ToDto(member));
        }

        [HttpPost]
        public async Task<IActionResult> Create(Member member)
        {
            var createdMember = await _repository.CreateAsync(member);

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdMember.Id },
                ToDto(createdMember)
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Member member)
        {
            var updatedMember = await _repository.UpdateAsync(id, member);

            if (updatedMember == null)
                return NotFound();

            return Ok(ToDto(updatedMember));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
