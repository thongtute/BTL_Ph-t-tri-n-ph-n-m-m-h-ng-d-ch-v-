using System.Transactions;

namespace DAL.Helper.interfaces
{
    public interface IGiaoDich
    {
        TransactionScope BatDau();
    }
}
