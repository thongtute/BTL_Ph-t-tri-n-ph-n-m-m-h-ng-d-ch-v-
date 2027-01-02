using BLL.interfaces;
using BTL.Common;
using Microsoft.AspNetCore.Mvc;
using Model;
using M = BLL.Common.DanhMucQuyen.ManHinh;
using H = BLL.Common.DanhMucQuyen.HanhDong;

namespace BTL.Controllers
{
    public class BanController : ApiControllerBase
    {
        private readonly IBanBLL _banBusiness;
        public BanController(IBanBLL business) => _banBusiness = business;

        [HttpPost("search"), Quyen(M.KhuVucBan, H.Xem)]
        public IActionResult Search([FromBody] TimKiemBanModel model) 
            => Ok(_banBusiness.Search(model));



        [HttpGet("get-by-id/{id:int}"), Quyen(M.KhuVucBan, H.Xem)]
        public IActionResult GetById(int id) => Ok(_banBusiness.GetById(id));

        [HttpPost("create"), Quyen(M.KhuVucBan, H.Them)]
        public IActionResult Create([FromBody] BanModel model) => DaTao(_banBusiness.Create(model));

        [HttpPost("update"), Quyen(M.KhuVucBan, H.Sua)]
        public IActionResult Update([FromBody] BanModel model) => Ok(_banBusiness.Update(model));

        [HttpDelete("delete/{id:int}"), Quyen(M.KhuVucBan, H.Xoa)]
        public IActionResult Delete(int id)
        {
            _banBusiness.Delete(id);
            return ThanhCong("Đã ngưng dùng bàn.");
        }
    }
}
