using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DAL.Helper.interfaces
{
    public interface  Idatahelper
    {
        int Execute(string commandText, object parameters = null,
            CommandType commandType = CommandType.Text);//thêm ,sửa ,xóa
        T ExecuteScalar<T>(string commandText, object parameters = null,
            CommandType commandType = CommandType.Text);//trả về 1 giá trị duy nhất 
        IEnumerable<T> Query<T>(string commandText, object parameters = null,
            CommandType commandType = CommandType.Text);//tìm kiếm lấy nhiều dòng
        T QueryFirstOrDefault<T>(string commandText, object parameters = null,
            CommandType commandType = CommandType.Text); //tìm đầu tiên hoặc rỗng , 
    }
}
