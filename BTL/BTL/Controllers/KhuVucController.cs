using BLL.interfaces;
using BTL.Common;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace BTL.Controllers
{
    public class KhuVucController : ApiControllerBase
    {
        private readonly IKhuVucBLL _khuVucBusiness;
        public KhuVucController(IKhuVucBLL business) => _khuVucBusiness = business;

        [HttpPost("search")]
        public IActionResult Search([FromBody] TimKiemKhuVucModel model) => Ok(_khuVucBusiness.Search(model));

        [HttpGet("get-by-id/{id:int}")]
        public IActionResult GetById(int id) => Ok(_khuVucBusiness.GetById(id));

        [HttpPost("create")]
        public IActionResult Create([FromBody] KhuVucModel model) => DaTao(_khuVucBusiness.Create(model));

        [HttpPost("update")]
        public IActionResult Update([FromBody] KhuVucModel model) => Ok(_khuVucBusiness.Update(model));

        [HttpDelete("delete/{id:int}")]
        public IActionResult Delete(int id)
        {
            _khuVucBusiness.Delete(id);
            return ThanhCong("Đã ngưng dùng khu vực.");
        }
    }
}
