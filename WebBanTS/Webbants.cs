using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using WebBanTS.Models;


namespace WebBanTS.Tests
{
    // =====================================================================
    // TEST: CartItem Model
    // =====================================================================
    [TestFixture]
    public class CartItemTests
    {
        [Test]
        public void ThanhTien_TinhDung_KhiCoSoLuongVaGia()
        {
            var item = new CartItem
            {
                iMaSP = 1,
                sTenSP = "Nhẫn Vàng",
                lGia = 500000,
                iSoLuong = 3
            };

            Assert.That(item.dThanhTien, Is.EqualTo(1500000));
        }

        [Test]
        public void ThanhTien_BangKhong_KhiSoLuongLaKhong()
        {
            var item = new CartItem { lGia = 200000, iSoLuong = 0 };

            Assert.That(item.dThanhTien, Is.EqualTo(0));
        }

        [Test]
        public void ThanhTien_TinhDung_VoiSoLuongLon()
        {
            var item = new CartItem { lGia = 9999999, iSoLuong = 100 };

            Assert.That(item.dThanhTien, Is.EqualTo(999999900));
        }
    }

    // =====================================================================
    // TEST: ThongKeDonHangVM Model
    // =====================================================================
    [TestFixture]
    public class ThongKeDonHangVMTests
    {
        [Test]
        public void TongDon_VaTongTien_SetVaGetDung()
        {
            var vm = new ThongKeDonHangVM
            {
                TongDon = 10,
                TongTien = 5000000m
            };

            Assert.That(vm.TongDon, Is.EqualTo(10));
            Assert.That(vm.TongTien, Is.EqualTo(5000000m));
        }

        [Test]
        public void TongDon_MacDinh_LaBon()
        {
            var vm = new ThongKeDonHangVM();
            Assert.That(vm.TongDon, Is.EqualTo(0));
        }
    }

    // =====================================================================
    // TEST: GioHang Logic (tách khỏi Controller)
    // =====================================================================
    [TestFixture]
    public class GioHangLogicTests
    {
        private List<CartItem> _gioHang;

        [SetUp]
        public void Setup()
        {
            _gioHang = new List<CartItem>();
        }

        // --- ThemVaoGioHang ---

        [Test]
        public void ThemSanPham_MoiVaoGioHang_SoLuongDung()
        {
            var item = new CartItem { iMaSP = 1, sTenSP = "Vòng Tay", lGia = 100000, iSoLuong = 2 };
            _gioHang.Add(item);

            Assert.That(_gioHang.Count, Is.EqualTo(1));
            Assert.That(_gioHang[0].iSoLuong, Is.EqualTo(2));
        }

        [Test]
        public void ThemSanPhamDaTon_TrongGioHang_TangSoLuong()
        {
            _gioHang.Add(new CartItem { iMaSP = 1, sTenSP = "Nhẫn", lGia = 200000, iSoLuong = 1 });

            // Giả lập logic ThemGioHang
            var existing = _gioHang.Find(n => n.iMaSP == 1);
            if (existing != null)
                existing.iSoLuong += 3;

            Assert.That(_gioHang[0].iSoLuong, Is.EqualTo(4));
        }

        [Test]
        public void ThemHaiSanPhamKhacNhau_GioHangCoHaiItem()
        {
            _gioHang.Add(new CartItem { iMaSP = 1, sTenSP = "Nhẫn", lGia = 100000, iSoLuong = 1 });
            _gioHang.Add(new CartItem { iMaSP = 2, sTenSP = "Dây Chuyền", lGia = 300000, iSoLuong = 1 });

            Assert.That(_gioHang.Count, Is.EqualTo(2));
        }

        // --- XoaGioHang ---

        [Test]
        public void XoaSanPham_KhoiGioHang_ThanhCong()
        {
            _gioHang.Add(new CartItem { iMaSP = 1, iSoLuong = 2 });
            _gioHang.Add(new CartItem { iMaSP = 2, iSoLuong = 1 });

            _gioHang.RemoveAll(n => n.iMaSP == 1);

            Assert.That(_gioHang.Count, Is.EqualTo(1));
            Assert.That(_gioHang.Any(n => n.iMaSP == 1), Is.False);
        }

        [Test]
        public void XoaSanPhamKhongTonTai_KhongThayDoiGioHang()
        {
            _gioHang.Add(new CartItem { iMaSP = 1, iSoLuong = 2 });

            _gioHang.RemoveAll(n => n.iMaSP == 99); // MaSP không tồn tại

            Assert.That(_gioHang.Count, Is.EqualTo(1));
        }

        // --- CapNhatGioHang ---

        [Test]
        public void CapNhatSoLuong_SanPhamTonTai_SoLuongMoi()
        {
            _gioHang.Add(new CartItem { iMaSP = 1, iSoLuong = 1 });

            var item = _gioHang.SingleOrDefault(n => n.iMaSP == 1);
            if (item != null) item.iSoLuong = 5;

            Assert.That(_gioHang[0].iSoLuong, Is.EqualTo(5));
        }

        [Test]
        public void CapNhatSoLuong_SanPhamKhongTon_KhongThayDoi()
        {
            _gioHang.Add(new CartItem { iMaSP = 1, iSoLuong = 2 });

            var item = _gioHang.SingleOrDefault(n => n.iMaSP == 99);
            if (item != null) item.iSoLuong = 10;

            Assert.That(_gioHang[0].iSoLuong, Is.EqualTo(2));
        }

        // --- TongTien ---

        [Test]
        public void TinhTongTien_GioHangNhieuSanPham_DungGiaTri()
        {
            _gioHang.Add(new CartItem { iMaSP = 1, lGia = 100000, iSoLuong = 2 }); // 200000
            _gioHang.Add(new CartItem { iMaSP = 2, lGia = 300000, iSoLuong = 1 }); // 300000

            var tongTien = _gioHang.Sum(n => n.dThanhTien);

            Assert.That(tongTien, Is.EqualTo(500000));
        }

        [Test]
        public void TinhTongTien_GioHangRong_LaBon()
        {
            var tongTien = _gioHang.Sum(n => n.dThanhTien);
            Assert.That(tongTien, Is.EqualTo(0));
        }
    }

    // =====================================================================
    // TEST: QuanLyDH – BulkAction Logic (tách enum + logic)
    // =====================================================================
    [TestFixture]
    public class TrangThaiDonHangTests
    {
        public enum TrangThaiDonHang { MoiTao = 1, DangXuLy = 2, DaGiao = 3, DaHuy = 4 }

        // Hàm giả lập BulkAction logic
        private (List<int> donSai, List<FakeHoaDon> updated) ApplyBulkAction(
            string actionType, List<FakeHoaDon> items)
        {
            var donSai = new List<int>();
            foreach (var item in items)
            {
                switch (actionType.ToLower())
                {
                    case "approve":
                        if (item.TinhTrang >= (int)TrangThaiDonHang.DangXuLy)
                        { donSai.Add(item.MaHD); continue; }
                        item.TinhTrang = (int)TrangThaiDonHang.DangXuLy;
                        break;

                    case "dagiao":
                        if (item.TinhTrang != (int)TrangThaiDonHang.DangXuLy)
                        { donSai.Add(item.MaHD); continue; }
                        item.TinhTrang = (int)TrangThaiDonHang.DaGiao;
                        break;

                    case "cancel":
                        if (item.TinhTrang == (int)TrangThaiDonHang.DaGiao ||
                            item.TinhTrang == (int)TrangThaiDonHang.DaHuy)
                        { donSai.Add(item.MaHD); continue; }
                        item.TinhTrang = (int)TrangThaiDonHang.DaHuy;
                        break;
                }
            }
            return (donSai, items);
        }

        public class FakeHoaDon { public int MaHD; public int TinhTrang; }

        [Test]
        public void Approve_DonChoXacNhan_ChuyenSangDangXuLy()
        {
            var don = new List<FakeHoaDon> { new FakeHoaDon { MaHD = 1, TinhTrang = 1 } };
            var (donSai, updated) = ApplyBulkAction("approve", don);

            Assert.That(donSai.Count, Is.EqualTo(0));
            Assert.That(updated[0].TinhTrang, Is.EqualTo((int)TrangThaiDonHang.DangXuLy));
        }

        [Test]
        public void Approve_DonDangXuLyRoi_ThemVaoDonSai()
        {
            var don = new List<FakeHoaDon> { new FakeHoaDon { MaHD = 2, TinhTrang = 2 } };
            var (donSai, _) = ApplyBulkAction("approve", don);

            Assert.That(donSai, Contains.Item(2));
        }

        [Test]
        public void DaGiao_DonDangXuLy_ChuyenSangDaGiao()
        {
            var don = new List<FakeHoaDon> { new FakeHoaDon { MaHD = 3, TinhTrang = 2 } };
            var (donSai, updated) = ApplyBulkAction("dagiao", don);

            Assert.That(donSai.Count, Is.EqualTo(0));
            Assert.That(updated[0].TinhTrang, Is.EqualTo((int)TrangThaiDonHang.DaGiao));
        }

        [Test]
        public void DaGiao_DonChoXacNhan_ThemVaoDonSai()
        {
            var don = new List<FakeHoaDon> { new FakeHoaDon { MaHD = 4, TinhTrang = 1 } };
            var (donSai, _) = ApplyBulkAction("dagiao", don);

            Assert.That(donSai, Contains.Item(4));
        }

        [Test]
        public void Cancel_DonChoXacNhan_ChuyenSangDaHuy()
        {
            var don = new List<FakeHoaDon> { new FakeHoaDon { MaHD = 5, TinhTrang = 1 } };
            var (donSai, updated) = ApplyBulkAction("cancel", don);

            Assert.That(donSai.Count, Is.EqualTo(0));
            Assert.That(updated[0].TinhTrang, Is.EqualTo((int)TrangThaiDonHang.DaHuy));
        }

        [Test]
        public void Cancel_DonDaGiao_ThemVaoDonSai()
        {
            var don = new List<FakeHoaDon> { new FakeHoaDon { MaHD = 6, TinhTrang = 3 } };
            var (donSai, _) = ApplyBulkAction("cancel", don);

            Assert.That(donSai, Contains.Item(6));
        }

        [Test]
        public void Cancel_DonDaHuy_ThemVaoDonSai()
        {
            var don = new List<FakeHoaDon> { new FakeHoaDon { MaHD = 7, TinhTrang = 4 } };
            var (donSai, _) = ApplyBulkAction("cancel", don);

            Assert.That(donSai, Contains.Item(7));
        }

        [Test]
        public void BulkAction_HonMotDon_XuLyDung()
        {
            var dons = new List<FakeHoaDon>
            {
                new FakeHoaDon { MaHD = 10, TinhTrang = 1 }, // hợp lệ
                new FakeHoaDon { MaHD = 11, TinhTrang = 3 }  // đã giao → sai
            };
            var (donSai, updated) = ApplyBulkAction("cancel", dons);

            Assert.That(donSai.Count, Is.EqualTo(1));
            Assert.That(donSai, Contains.Item(11));
            Assert.That(updated.First(d => d.MaHD == 10).TinhTrang,
                        Is.EqualTo((int)TrangThaiDonHang.DaHuy));
        }
    }

    // =====================================================================
    // TEST: ThongkeDT – Chuẩn hóa dữ liệu 12 tháng
    // =====================================================================
    [TestFixture]
    public class ThongKeDTLogicTests
    {
        // Hàm tái tạo logic chuẩn hóa 12 tháng từ controller
        private List<long> ChuanHoa12Thang(
            List<(int Thang, long DoanhThu)> data)
        {
            return Enumerable.Range(1, 12)
                .Select(t => data.FirstOrDefault(x => x.Thang == t).DoanhThu)
                .ToList();
        }

        [Test]
        public void ChuanHoa_DuLieuDu12Thang_TraVeDung()
        {
            var data = Enumerable.Range(1, 12)
                .Select(t => (Thang: t, DoanhThu: (long)(t * 1000000)))
                .ToList();

            var result = ChuanHoa12Thang(data);

            Assert.That(result.Count, Is.EqualTo(12));
            Assert.That(result[0], Is.EqualTo(1000000)); // Tháng 1
            Assert.That(result[11], Is.EqualTo(12000000)); // Tháng 12
        }

        [Test]
        public void ChuanHoa_ThieuThang_GanGiaTriBon()
        {
            var data = new List<(int Thang, long DoanhThu)>
            {
                (3, 5000000),
                (7, 8000000)
            };

            var result = ChuanHoa12Thang(data);

            Assert.That(result.Count, Is.EqualTo(12));
            Assert.That(result[2], Is.EqualTo(5000000)); // index 2 = tháng 3
            Assert.That(result[6], Is.EqualTo(8000000)); // index 6 = tháng 7
            Assert.That(result[0], Is.EqualTo(0)); // tháng 1 không có data
        }

        [Test]
        public void ChuanHoa_KhongCoDuLieu_TatCaLaBon()
        {
            var data = new List<(int Thang, long DoanhThu)>();
            var result = ChuanHoa12Thang(data);

            Assert.That(result.Count, Is.EqualTo(12));
            Assert.That(result.All(x => x == 0), Is.True);
        }

        [Test]
        public void TongNam_TinhDung_TuDanhSach()
        {
            var doanhThuTheoThang = new List<long> { 100, 200, 300, 0, 0, 0, 0, 0, 0, 0, 0, 400 };
            var tongNam = doanhThuTheoThang.Sum();

            Assert.That(tongNam, Is.EqualTo(1000));
        }
    }

    // =====================================================================
    // TEST: Account – Validation Logic
    // =====================================================================
    [TestFixture]
    public class AccountValidationTests
    {
        // Giả lập logic kiểm tra mật khẩu khớp nhau
        private bool MatKhauKhopNhau(string matKhau, string confirmPassword)
            => matKhau == confirmPassword;

        // Giả lập kiểm tra tên đăng nhập tồn tại
        private bool TenDangNhapTonTai(string tenKH, List<string> danhSachTen)
            => danhSachTen.Any(u => u == tenKH);

        [Test]
        public void MatKhauKhopNhau_HaiChuoiGiongNhau_TraVeTrue()
        {
            Assert.That(MatKhauKhopNhau("abc123", "abc123"), Is.True);
        }

        [Test]
        public void MatKhauKhopNhau_HaiChuoiKhacNhau_TraVeFalse()
        {
            Assert.That(MatKhauKhopNhau("abc123", "xyz789"), Is.False);
        }

        [Test]
        public void MatKhauKhopNhau_ChuoiRong_VanSoSanh()
        {
            Assert.That(MatKhauKhopNhau("", ""), Is.True);
        }

        [Test]
        public void TenDangNhapTonTai_KhiDaTonTai_TraVeTrue()
        {
            var ds = new List<string> { "user1", "user2", "admin" };
            Assert.That(TenDangNhapTonTai("user1", ds), Is.True);
        }

        [Test]
        public void TenDangNhapTonTai_KhiChuaTonTai_TraVeFalse()
        {
            var ds = new List<string> { "user1", "user2" };
            Assert.That(TenDangNhapTonTai("newuser", ds), Is.False);
        }

        [Test]
        public void TenDangNhapTonTai_DanhSachRong_TraVeFalse()
        {
            Assert.That(TenDangNhapTonTai("anyone", new List<string>()), Is.False);
        }
    }

    // =====================================================================
    // TEST: Main – Filter / Search Logic
    // =====================================================================
    [TestFixture]
    public class MainFilterLogicTests
    {
        private List<FakeTrangSuc> _products;

        public class FakeTrangSuc
        {
            public int MaSP { get; set; }
            public string? TenSP { get; set; }
            public int MaLoai { get; set; }
            public bool Active { get; set; }
        }

        [SetUp]
        public void Setup()
        {
            _products = new List<FakeTrangSuc>
            {
                new FakeTrangSuc { MaSP = 1, TenSP = "Nhẫn Vàng 18K",      MaLoai = 1, Active = true },
                new FakeTrangSuc { MaSP = 2, TenSP = "Dây Chuyền Bạc",      MaLoai = 2, Active = true },
                new FakeTrangSuc { MaSP = 3, TenSP = "Bông Tai Vàng",        MaLoai = 3, Active = true },
                new FakeTrangSuc { MaSP = 4, TenSP = "Nhẫn Kim Cương",       MaLoai = 1, Active = false },
                new FakeTrangSuc { MaSP = 5, TenSP = "Vòng Tay Vàng Trắng", MaLoai = 1, Active = true },
            };
        }

        [Test]
        public void LocActive_ChiTraVeSanPhamHoatDong()
        {
            var result = _products.Where(p => p.Active).ToList();
            Assert.That(result.Count, Is.EqualTo(4));
            Assert.That(result.Any(p => p.MaSP == 4), Is.False);
        }

        [Test]
        public void TimKiem_TheoTenSP_TraVeDung()
        {
            string search = "nhẫn";
            var result = _products
                .Where(p => p.Active && p.TenSP?.ToLower().Contains(search) == true)
                .ToList();

            Assert.That(result.Count, Is.EqualTo(1)); // "Nhẫn Vàng 18K" (active), "Nhẫn Kim Cương" bị inactive
            Assert.That(result[0].MaSP, Is.EqualTo(1));
        }

        [Test]
        public void TimKiem_KhongTrungKhoa_TraVeRong()
        {
            var result = _products
                .Where(p => p.Active && p.TenSP?.ToLower().Contains("platinum") == true)
                .ToList();

            Assert.That(result.Count, Is.EqualTo(0));
        }

        [Test]
        public void LocTheoLoai_MaLoai1_TraVeDung()
        {
            var result = _products
                .Where(p => p.Active && p.MaLoai == 1)
                .ToList();

            Assert.That(result.Count, Is.EqualTo(2)); // MaSP 1 và 5 (4 bị inactive)
        }

        [Test]
        public void LocTheoLoai_KhongCo_TraVeRong()
        {
            var result = _products
                .Where(p => p.Active && p.MaLoai == 99)
                .ToList();

            Assert.That(result.Count, Is.EqualTo(0));
        }

        [Test]
        public void SapXepMoiNhat_TheoMaSPGiamDan_DungThuTu()
        {
            var result = _products
                .Where(p => p.Active)
                .OrderByDescending(p => p.MaSP)
                .ToList();

            Assert.That(result[0].MaSP, Is.EqualTo(5));
            Assert.That(result.Last().MaSP, Is.EqualTo(1));
        }
    }
}