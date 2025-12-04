using Business.Abstract;
using DataAccess.Abstract;
using Entities.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonellersController : ControllerBase
    {
        private IPersonellerService _personellerService;
        public PersonellersController(IPersonellerService personellerService)
        {
            _personellerService = personellerService;
        }
        [HttpPost("add")]
        public IActionResult Add(Personeller personeller)
        {
            var result = _personellerService.Add(personeller);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpPost("update")]
        public IActionResult Update(Personeller personeller)
        {
            var result = _personellerService.Update(personeller);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpPost("delete")]
        public IActionResult Delete(Personeller personeller)
        {
            var result = _personellerService.Delete(personeller);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

        [HttpGet("getbyid")]
        public IActionResult GetById(int personellerId)
        {
            var result = _personellerService.GetById(personellerId);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }
        [HttpGet("getbysehir")]
        public IActionResult GetBySehir(int sehirId)
        {
            var result = _personellerService.GetById(sehirId);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }
        [HttpGet("getall")]
        public IActionResult GetList()
        {
            var result = _personellerService.GetList();
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

    }
}
