using SalesManagerNetCore.ViewModels.DanhMuc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SalesManagerNetCore.Models.DanhMuc
{
    public class SanPham
    {
        public void GenImage()
        {
            string q = @"SELECT c.ma_mh, a.*
FROM dmsp_image a
LEFT JOIN dmsp b ON b.ma_sp = a.ma_sp
LEFT JOIN dmpcsp c ON c.ma_pc = b.ma_pc
LEFT JOIN dmmh d ON d.ma_mh = c.ma_mh";
            SqlCommand cmd = new SqlCommand(q);
            ActionValue actValue;
            using (DbConnection ctx = new DbConnection())
            {
                try
                {
                    actValue = new ActionValue() { Status = true, Data = ctx.GetTable(cmd) };
                }
                catch(Exception ex)
                {
                    actValue = new ActionValue() { Status = false, Message = ex.Message };
                }
            }
            if (actValue.Status)
            {
                DataTable tbl = actValue.Data as DataTable;
                foreach (DataRow r in tbl.Rows)
                {
                    string fileName = r["ma_sp"].ToString().Trim() + r["colorcode"].ToString().Trim();
                    var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", r["ma_mh"].ToString().Trim());
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    var path = Path.Combine(folder, Crypto.MD5(fileName) + ".png");

                    Image img = null;
                    if (r["hinh_anh"] != null && r["hinh_anh"] != DBNull.Value)
                    {
                        img = (Bitmap)((new ImageConverter()).ConvertFrom(r["hinh_anh"]));
                        img.Save(path, ImageFormat.Png);
                    }
                }
            }
        }
        public List<VSanPham> GetAllSanPham(string mamh = "")
        {
            List<VSanPham> lst = new List<VSanPham>();
            string q = @";WITH cte AS(
                            SELECT ma_sp, MAX(colorcode) colorcode
                            FROM dmsp_image
                            WHERE ISNULL(ma_sp, '') != ''
                            GROUP BY ma_sp
                        )
                        SELECT a.ma_sp,a.ten_sp,a.gia, b.fname, e.ma_mh
                        FROM dmsp a
                        LEFT JOIN cte ON cte.ma_sp = a.ma_sp
                        LEFT JOIN dmsp_image b ON b.ma_sp = a.ma_sp AND b.colorcode = cte.colorcode
                        LEFT JOIN dmpcsp d ON d.ma_pc = a.ma_pc
                        LEFT JOIN dmmh e ON e.ma_mh = d.ma_mh";
            if (!string.IsNullOrEmpty(mamh))
            {
                if (mamh.Equals("BOOTS"))
                    q += " WHERE e.ma_mh IN ('" + mamh.Trim() + "','LOLITA')";
                else
                    q += " WHERE e.ma_mh = '" + mamh.Trim() + "'";
            }
            SqlCommand cmd = new SqlCommand(q);
            ActionValue actValue;
            using (DbConnection ctx = new DbConnection())
            {
                try
                {
                    actValue = new ActionValue() { Status = true, Data = ctx.GetTable(cmd) };
                }
                catch (Exception ex)
                {
                    actValue = new ActionValue() { Status = false, Message = ex.Message };
                }
            }
            if (actValue.Status)
            {
                return (from r in (actValue.Data as DataTable).AsEnumerable()
                        select new VSanPham
                        {
                            MaMh = r.Field<string>("ma_mh"),
                            MaSp = r.Field<string>("ma_sp"),
                            TenSp = r.Field<string>("ten_sp"),
                            Gia = r.Field<decimal>("gia"),
                            //HinhAnh = r.Field<object>("hinh_anh") == null ? null : Convert.ToBase64String(r["hinh_anh"] as byte[])
                            HinhAnh = r.Field<string>("fname")
                        }).ToList();
            }
            else
                return null;
        }

        public VSanPhamCt GetCtSanPham(string masp)
        {
            string q = @"DECLARE @ma_sp VARCHAR(100) SET @ma_sp = '" + masp.Trim() + @"'

SELECT e.ma_mh,a.ma_sp,a.ten_sp,a.gia
FROM dmsp a
LEFT JOIN dmpcsp d ON d.ma_pc = a.ma_pc
LEFT JOIN dmmh e ON e.ma_mh = d.ma_mh
WHERE a.ma_sp = @ma_sp

SELECT colorcode, fname AS hinh_anh FROM dmsp_image WHERE ma_sp = @ma_sp

SELECT sizecode FROM barcode WHERE ma_sp = @ma_sp GROUP BY sizecode";
            SqlCommand cmd = new SqlCommand(q);
            ActionValue actValue;
            using (DbConnection ctx = new DbConnection())
            {
                try
                {
                    actValue = new ActionValue() { Status = true, Data = ctx.GetDs(cmd) };
                }
                catch (Exception ex)
                {
                    actValue = new ActionValue() { Status = false, Message = ex.Message };
                }
            }
            if (actValue.Status)
            {
                DataSet ds = actValue.Data as DataSet;
                VSanPhamCt result = new VSanPhamCt();
                result.MaMh = ds.Tables[0].Rows[0]["ma_mh"].ToString().Trim();
                result.MaSp = ds.Tables[0].Rows[0]["ma_sp"].ToString().Trim();
                result.TenSp = ds.Tables[0].Rows[0]["ten_sp"].ToString().Trim();
                result.Gia = Convert.ToDecimal(ds.Tables[0].Rows[0]["gia"].ToString().Trim());

                if (ds.Tables[1].Rows.Count > 0)
                {
                    List<VColorItem> lstColor = new List<VColorItem>();
                    lstColor = (from r in (ds.Tables[1] as DataTable).AsEnumerable()
                                select new VColorItem
                                {
                                    ColorCode = r.Field<string>("colorcode"),
                                    HinhAnh = r.Field<string>("hinh_anh")
                                }).ToList();
                    result.Color = lstColor;
                }

                if (ds.Tables[2].Rows.Count > 0)
                {
                    List<string> lstSize = new List<string>();
                    foreach (DataRow r in ds.Tables[2].Rows)
                        lstSize.Add(r["sizecode"].ToString().Trim());
                    result.Size = lstSize;
                }
                return result;
            }
            else
                return null;
        }

        public List<VSanPham> SearchSanPham(string searchValue)
        {
            List<VSanPham> lst = new List<VSanPham>();
            string q = @";WITH cte AS(
                            SELECT ma_sp, MAX(colorcode) colorcode
                            FROM dmsp_image
                            WHERE ISNULL(ma_sp, '') != ''
                            GROUP BY ma_sp
                        )
                        SELECT a.ma_sp,a.ten_sp,a.gia, b.fname, e.ma_mh
                        FROM dmsp a
                        LEFT JOIN cte ON cte.ma_sp = a.ma_sp
                        LEFT JOIN dmsp_image b ON b.ma_sp = a.ma_sp AND b.colorcode = cte.colorcode
                        LEFT JOIN dmpcsp d ON d.ma_pc = a.ma_pc
                        LEFT JOIN dmmh e ON e.ma_mh = d.ma_mh";

            q += " WHERE a.ma_sp LIKE N'%" + searchValue.Trim() + "%' OR a.ten_sp LIKE N'%" + searchValue.Trim() + "%'";

            SqlCommand cmd = new SqlCommand(q);
            ActionValue actValue;
            using (DbConnection ctx = new DbConnection())
            {
                try
                {
                    actValue = new ActionValue() { Status = true, Data = ctx.GetTable(cmd) };
                }
                catch (Exception ex)
                {
                    actValue = new ActionValue() { Status = false, Message = ex.Message };
                }
            }
            if (actValue.Status)
            {
                return (from r in (actValue.Data as DataTable).AsEnumerable()
                        select new VSanPham
                        {
                            MaMh = r.Field<string>("ma_mh"),
                            MaSp = r.Field<string>("ma_sp"),
                            TenSp = r.Field<string>("ten_sp"),
                            Gia = r.Field<decimal>("gia"),
                            //HinhAnh = r.Field<object>("hinh_anh") == null ? null : Convert.ToBase64String(r["hinh_anh"] as byte[])
                            HinhAnh = r.Field<string>("fname")
                        }).ToList();
            }
            else
                return null;
        }

        public List<VEarring> SearchSanPhamEarring(string searchValue = "")
        {
            List<VEarring> lst = new List<VEarring>();
            string q = @";WITH cte AS(
                            SELECT barcode.ma_sp, colorcode, sizecode, barcode
                            FROM barcode
                            WHERE ISNULL(ma_sp, '') != ''
                        )
                        SELECT a.ma_sp,a.ten_sp,a.gia, b.fname, e.ma_mh, cte.barcode
                        FROM dmsp a
                        LEFT JOIN cte ON cte.ma_sp = a.ma_sp
                        LEFT JOIN dmsp_image b ON b.ma_sp = a.ma_sp AND b.colorcode = cte.colorcode
                        LEFT JOIN dmpcsp d ON d.ma_pc = a.ma_pc
                        LEFT JOIN dmmh e ON e.ma_mh = d.ma_mh";
            if (string.IsNullOrEmpty(searchValue))
                q += " WHERE e.ma_mh = 'EARRINGS'";
            else
                q += " WHERE e.ma_mh = 'EARRINGS' and (a.ma_sp LIKE N'%" + searchValue.Trim() + "%' OR a.ten_sp LIKE N'%" + searchValue.Trim() + "%')";

            SqlCommand cmd = new SqlCommand(q);
            ActionValue actValue; ;
            using (DbConnection ctx = new DbConnection())
            {
                try
                {
                    actValue = new ActionValue() { Status = true, Data = ctx.GetTable(cmd) };
                }
                catch (Exception ex)
                {
                    actValue = new ActionValue() { Status = false, Message = ex.Message };
                }
            }
            if (actValue.Status)
            {
                return (from r in (actValue.Data as DataTable).AsEnumerable()
                        select new VEarring
                        {
                            MaMh = r.Field<string>("ma_mh"),
                            MaSp = r.Field<string>("ma_sp"),
                            TenSp = r.Field<string>("ten_sp"),
                            Gia = r.Field<decimal>("gia"),
                            //HinhAnh = r.Field<object>("hinh_anh") == null ? null : Convert.ToBase64String(r["hinh_anh"] as byte[])
                            HinhAnh = r.Field<string>("fname"),
                            Barcode = r.Field<string>("barcode")
                        }).ToList();
            }
            else
                return null;
        }
    }
}
