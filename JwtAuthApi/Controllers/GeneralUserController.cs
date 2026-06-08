using JwtAuthApi.Data;
using JwtAuthApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace JwtAuthApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeneralUserController : ControllerBase
    {
        private readonly AppDbContext _context;

        private readonly IConfiguration _configuration;

        public GeneralUserController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [Authorize]
        [HttpGet("GetGeneralUser")]
        public async Task<IActionResult> GetGeneralUser()
        {
            try
            {
                var data = await _context.GeneralUserDetails.ToListAsync();

                return Ok(new
                {
                    status = true,
                    message = "",
                    data = data
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status = false,
                    message = ex.Message
                });
            }
        }

        [Authorize]
        [HttpGet("NotNullGetGeneralUser")]
        public async Task<IActionResult> NotNullGetGeneralUser(int GeneralUserId)
        {
            try
            {
                if (GeneralUserId <= 0)
                {
                    return BadRequest(new
                    {
                        status = false,
                        message = "Invalid GeneralUserId"
                    });
                }

                var GeneralUser = await _context.GeneralUserDetails.FirstOrDefaultAsync(x => x.GeneralUserId == GeneralUserId);

                if (GeneralUser == null)
                {
                    return NotFound(new
                    {
                        status = false,
                        message = "Data Not Found"
                    });
                }

                return Ok(new
                {
                    status = true,
                    data = GeneralUser
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status = false,
                    message = ex.Message
                });
            }
        }

        [Authorize]
        [HttpPost("InsertGeneralUser")]
        public async Task<IActionResult> InsertGeneralUser(List<GeneralUserDetails> model)
        {
            try
            {
                await _context.GeneralUserDetails.AddRangeAsync(model);

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    status = true,
                    message = "Inserted Successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status = false,
                    message = ex.Message
                });
            }
        }

        [Authorize]
        [HttpPut("UpdateGeneralUser")]
        public async Task<IActionResult> UpdateGeneralUser(GeneralUserDetails model)
        {
            try
            {
                // CHECK DATA EXISTS OR NOTs
                var existingUser = await _context.GeneralUserDetails.FirstOrDefaultAsync(x => x.GeneralUserId == model.GeneralUserId);

                if (existingUser == null)
                {
                    return NotFound(new
                    {
                        status = false,
                        message = "User Not Found"
                    });
                }

                // UPDATE VALUES

                existingUser.GeneralUserName = model.GeneralUserName;
                existingUser.GeneralUserEmail = model.GeneralUserEmail;
                existingUser.GeneralUserGender = model.GeneralUserGender;
                existingUser.GeneralUserPhoneNo = model.GeneralUserPhoneNo;
                existingUser.GeneralUserAddress = model.GeneralUserAddress;
                existingUser.GeneralUserCountry = model.GeneralUserCountry;
                existingUser.GeneralUserSkill = model.GeneralUserSkill;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    status = true,
                    message = "Updated Successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status = false,
                    message = ex.Message
                });
            }
        }

        [Authorize]
        [HttpDelete("DeleteGeneralUser")]
        public async Task<IActionResult> DeleteGeneralUser(int GeneralUserId)
        {
            try
            {
                // FIND USER
                var user = await _context.GeneralUserDetails.FirstOrDefaultAsync(x => x.GeneralUserId == GeneralUserId);

                if (user == null)
                {
                    return NotFound(new
                    {
                        status = false,
                        message = "User Not Found"
                    });
                }

                // DELETE USER
                _context.GeneralUserDetails.Remove(user);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    status = true,
                    message = "Deleted Successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status = false,
                    message = ex.Message
                });
            }
        }
    }
}
