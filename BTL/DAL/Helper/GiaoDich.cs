using DAL.Helper.interfaces;
using System.Data;
using System.Transactions;
using IsolationLevel = System.Transactions.IsolationLevel;

namespace DAL.Helper
{
    // Mở giao dịch bao nhiều lần gọi thủ tục. Khoá chung giúp hai người thao tác cùng lúc
    // không ghi đè nhau (ví dụ cùng mở một bàn). Phải gọi Complete() thì mới lưu.
    public class GiaoDich : IGiaoDich
    {
        private readonly Idatahelper _dbHelper;
        public GiaoDich(Idatahelper dbHelper) => _dbHelper = dbHelper;

        public TransactionScope BatDau()
        {
            var scope = new TransactionScope(TransactionScopeOption.Required,
                new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted, Timeout = TimeSpan.FromSeconds(30) });
            try
            {
                _dbHelper.Execute("sp_giaodich_khoa", commandType: CommandType.StoredProcedure);
                return scope;
            }
            catch
            {
                scope.Dispose();
                throw;
            }
        }
    }
}
