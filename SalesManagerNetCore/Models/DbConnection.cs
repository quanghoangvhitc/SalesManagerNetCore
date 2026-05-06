using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace SalesManagerNetCore.Models
{
    public class DbConnection : IDisposable
    {
        bool disposed;
        SqlConnection sqlCon;
        SqlTransaction transaction = null;
        List<string> ListSavePoint;
        bool IsRollBackAll = false;
        public DbConnection()
        {
            sqlCon = new SqlConnection();
            sqlCon.ConnectionString = DbInfo.ConnectionString;
            if (sqlCon.State != ConnectionState.Open)
            {
                sqlCon.Open();
                transaction = sqlCon.BeginTransaction();
                ListSavePoint = new List<string>();
            }
        }
        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                    Close();
            }
            //dispose unmanaged resources
            disposed = true;
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        void Close()
        {
            transaction = null;
            sqlCon.Close();
            SqlConnection.ClearPool(sqlCon);
        }
        public string FirstSavePoint
        {
            get
            {
                if (ListSavePoint.Count == 0)
                    return string.Empty;

                return ListSavePoint[0];
            }
        }
        public string LastSavePoint
        {
            get
            {
                if (ListSavePoint.Count == 0)
                    return string.Empty;

                return ListSavePoint[ListSavePoint.Count - 1];
            }
        }
        public void SavePoint(string name)
        {
            if (!string.IsNullOrEmpty(name))
            {
                transaction.Save(name);
                ListSavePoint.Add(name);
            }
        }
        public void Commit()
        {
            if (transaction != null)
            {
                if (!IsRollBackAll)
                    transaction.Commit();
            }
        }
        public int ExecuteNonQuery(SqlCommand cmd)
        {
            cmd.Connection = sqlCon;
            cmd.CommandTimeout = DbInfo.TimeOut;
            if (transaction != null)
                cmd.Transaction = transaction;

            return cmd.ExecuteNonQuery();
        }
        public object ExecuteScalar(SqlCommand cmd)
        {
            cmd.Connection = sqlCon;
            cmd.CommandTimeout = DbInfo.TimeOut;
            if (transaction != null)
                cmd.Transaction = transaction;

            return cmd.ExecuteScalar();
        }
        public DataTable GetTable(SqlCommand cmd)
        {
            cmd.Connection = sqlCon;
            cmd.CommandTimeout = DbInfo.TimeOut;
            if (transaction != null)
                cmd.Transaction = transaction;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tbl = new DataTable();
            da.Fill(tbl);

            return tbl;
        }
        public DataSet GetDs(SqlCommand cmd)
        {
            cmd.Connection = sqlCon;
            cmd.CommandTimeout = DbInfo.TimeOut;
            if (transaction != null)
                cmd.Transaction = transaction;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            return ds;
        }
        public ActionValue RollBack(string savePoint = "")
        {
            try
            {
                if (sqlCon.State != ConnectionState.Open)
                    return new ActionValue() { Status = false, Message = "Không có kết nối CSDL! không thể rollback" };

                if (transaction != null)
                {
                    if (string.IsNullOrEmpty(savePoint))
                    {
                        transaction.Rollback();
                        IsRollBackAll = true;
                    }
                    else
                        transaction.Rollback(savePoint);
                    return new ActionValue() { Status = true };
                }
                else
                    return new ActionValue() { Status = false, Message = "Không tìm thấy transaction này!" };
            }
            catch (Exception ex)
            {
                return new ActionValue() { Status = false, Message = ex.Message };
            }
        }
    }
}
