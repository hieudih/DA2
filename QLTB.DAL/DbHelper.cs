using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QLTB.DAL
{
    public static class DbHelper
    {
        private const string TenChuoiKetNoi = "QLTB";

        public static SqlConnection TaoKetNoi()
        {
            ConnectionStringSettings cs = ConfigurationManager.ConnectionStrings[TenChuoiKetNoi];
            if (cs == null)
                throw new InvalidOperationException("Không tìm thấy chuỗi kết nối '" + TenChuoiKetNoi + "' trong App.config.");
            return new SqlConnection(cs.ConnectionString);
        }

        public static SqlParameter ThamSo(string ten, object giaTri)
        {
            return new SqlParameter(ten, giaTri ?? DBNull.Value);
        }

        public static SqlParameter ThamSoSo(string ten, int? giaTri)
        {
            SqlParameter p = new SqlParameter(ten, SqlDbType.Int);
            p.Value = giaTri.HasValue ? (object)giaTri.Value : DBNull.Value;
            return p;
        }

        public static string MauLike(string tuKhoa)
        {
            string s = (tuKhoa ?? "").Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            return "%" + s + "%";
        }

        public static DataTable ExecuteQuery(string sql, params SqlParameter[] thamSo)
        {
            using (SqlConnection cn = TaoKetNoi())
            using (SqlCommand cmd = TaoLenh(cn, null, sql, thamSo))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] thamSo)
        {
            using (SqlConnection cn = TaoKetNoi())
            using (SqlCommand cmd = TaoLenh(cn, null, sql, thamSo))
            {
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string sql, params SqlParameter[] thamSo)
        {
            using (SqlConnection cn = TaoKetNoi())
            using (SqlCommand cmd = TaoLenh(cn, null, sql, thamSo))
            {
                cn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static void ChayTransaction(Action<SqlConnection, SqlTransaction> congViec)
        {
            ChayTransaction<object>((cn, tr) => { congViec(cn, tr); return null; });
        }

        public static T ChayTransaction<T>(Func<SqlConnection, SqlTransaction, T> congViec)
        {
            using (SqlConnection cn = TaoKetNoi())
            {
                cn.Open();
                using (SqlTransaction tr = cn.BeginTransaction())
                {
                    try
                    {
                        T ketQua = congViec(cn, tr);
                        tr.Commit();
                        return ketQua;
                    }
                    catch
                    {
                        try { tr.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }

        public static DataTable ExecuteQuery(SqlConnection cn, SqlTransaction tr, string sql, params SqlParameter[] thamSo)
        {
            using (SqlCommand cmd = TaoLenh(cn, tr, sql, thamSo))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static int ExecuteNonQuery(SqlConnection cn, SqlTransaction tr, string sql, params SqlParameter[] thamSo)
        {
            using (SqlCommand cmd = TaoLenh(cn, tr, sql, thamSo))
            {
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(SqlConnection cn, SqlTransaction tr, string sql, params SqlParameter[] thamSo)
        {
            using (SqlCommand cmd = TaoLenh(cn, tr, sql, thamSo))
            {
                return cmd.ExecuteScalar();
            }
        }

        private static SqlCommand TaoLenh(SqlConnection cn, SqlTransaction tr, string sql, SqlParameter[] thamSo)
        {
            SqlCommand cmd = new SqlCommand(sql, cn, tr);
            if (thamSo != null)
                cmd.Parameters.AddRange(thamSo);
            return cmd;
        }

        public static string DocChuoi(object giaTri)
        {
            return giaTri == DBNull.Value ? null : Convert.ToString(giaTri);
        }

        public static int? DocSoNull(object giaTri)
        {
            return giaTri == DBNull.Value ? (int?)null : Convert.ToInt32(giaTri);
        }

        public static DateTime? DocNgayNull(object giaTri)
        {
            return giaTri == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(giaTri);
        }
    }
}
