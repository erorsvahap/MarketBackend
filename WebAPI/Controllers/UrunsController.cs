using Business.Abstract;
using DataAccess.Abstract;
using Entities.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UrunsController : ControllerBase
    {
        private IUrunService _urunService;

        public UrunsController(IUrunService urunService)
        {
            _urunService = urunService;

        }

        [HttpGet("getall")]
        [Authorize(Roles ="Urun.List")]
        public IActionResult GetList()
        {
            var result = _urunService.GetList();
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }
        [HttpGet("getbykategori")]
        public IActionResult GetByKategori(int kategoriId)
        {
            var result = _urunService.GetByKategori(kategoriId);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpGet("getbyId")]
        public IActionResult GetById(int urunId)
        {
            var result = _urunService.GetById(urunId);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpPost("add")]
        public IActionResult Add(Urun urun)
        {
            var result = _urunService.Add(urun);
            if (result.Success)
            {
                return Ok(result.Message);

            }
            return BadRequest();

        }
        [HttpPost("update")]
        public IActionResult Update(Urun urun)
        {
            var result = _urunService.Update(urun);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpPost("delete")]
        public IActionResult Delete(Urun urun)
        {
            var result = _urunService.Delete(urun);
            if(result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }

    }
}
