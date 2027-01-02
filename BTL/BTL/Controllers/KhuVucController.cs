using BLL.interfaces;
using BTL.Common;
using Microsoft.AspNetCore.Mvc;
using Model;
using M = BLL.Common.DanhMucQuyen.ManHinh;
using H = BLL.Common.DanhMucQuyen.HanhDong;

namespace BTL.Controllers
{
    public class KhuVucController : ApiControllerBase
    {
        private readonly IKhuVucBLL _khuVucBusiness;
        public KhuVucController(IKhuVucBLL business) => _khuVucBusiness = business;

        [HttpPost("search"), Quyen(M.KhuVucBan, H.Xem)]
        public IActionResult Search([FromBody] TimKiemKhuVucModel model) => Ok(_khuVucBusiness.Search(model));

        [HttpGet("get-by-id/{id:int}"), Quyen(M.KhuVucBan, H.Xem)]
        public IActionResult GetById(int id) => Ok(_khuVucBusiness.GetById(id));

        [HttpPost("create"), Quyen(M.KhuVucBan, H.Them)]
        public IActionResult Create([FromBody] KhuVucModel model) => DaTao(_khuVucBusiness.Create(model));

        [HttpPost("update"), Quyen(M.KhuVucBan, H.Sua)]
        public IActionResult Update([FromBody] KhuVucModel model) => Ok(_khuVucBusiness.Update(model));

        [HttpDelete("delete/{id:int}"), Quyen(M.KhuVucBan, H.Xoa)]
        public IActionResult Delete(int id)
        {
            _khuVucBusiness.Delete(id);
            return ThanhCong("Đã ngưng dùng khu vực.");
        }
    }
}
