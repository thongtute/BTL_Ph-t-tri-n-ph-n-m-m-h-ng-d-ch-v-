using BLL.interfaces;
using BTL.Common;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace BTL.Controllers
{
    public class BanController : ApiControllerBase
    {
        private readonly IBanBLL _banBusiness;
        public BanController(IBanBLL business) => _banBusiness = business;

        [HttpPost("search")]
        public IActionResult Search([FromBody] TimKiemBanModel model) => Ok(_banBusiness.Search(model));

        [HttpGet("get-by-id/{id:int}")]
        public IActionResult GetById(int id) => Ok(_banBusiness.GetById(id));

        [HttpPost("create")]
        public IActionResult Create([FromBody] BanModel model) => DaTao(_banBusiness.Create(model));

        [HttpPost("update")]
        public IActionResult Update([FromBody] BanModel model) => Ok(_banBusiness.Update(model));

        [HttpDelete("delete/{id:int}")]
        public IActionResult Delete(int id)
        {
            _banBusiness.Delete(id);
            return ThanhCong("Đã ngưng dùng bàn.");
        }
    }
}
