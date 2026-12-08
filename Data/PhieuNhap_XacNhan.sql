-- ================================================
-- Template generated from Template Explorer using:
-- Create Procedure (New Menu).SQL
--
-- Use the Specify Values for Template Parameters 
-- command (Ctrl-Shift-M) to fill in the parameter 
-- values below.
--
-- This block of comments will not be included in
-- the definition of the procedure.
-- ================================================
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
-- Xac nhan phieu nhap: cong ton kho, cap nhat SoLuongDaNhan va trang thai don mua
-- Toan bo nam trong MOT giao dich: loi o buoc nao thi huy tat ca (khong bi lech du lieu)
CREATE OR ALTER PROCEDURE PhieuNhap_XacNhan
    @MaPhieuNhap int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @TrangThai nvarchar(30), @MaDonMua int;
        SELECT @TrangThai = TrangThai, @MaDonMua = MaDonMua
        FROM PhieuNhap WITH (UPDLOCK, HOLDLOCK)
        WHERE MaPhieuNhap = @MaPhieuNhap;

        IF @TrangThai IS NULL
            RAISERROR(N'Không tìm thấy phiếu nhập.', 16, 1);
        IF @TrangThai <> N'Nháp'
            RAISERROR(N'Chỉ xác nhận được phiếu nhập ở trạng thái Nháp.', 16, 1);
        IF NOT EXISTS (SELECT 1 FROM ChiTietPhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap)
            RAISERROR(N'Phiếu nhập chưa có dòng hàng nào.', 16, 1);
        IF NOT EXISTS (SELECT 1 FROM DonMua WHERE MaDonMua = @MaDonMua AND TrangThai IN (N'Đã duyệt', N'Đang nhận hàng'))
            RAISERROR(N'Đơn mua không ở trạng thái cho phép nhận hàng.', 16, 1);

        -- R36: so luong nhan cong don khong vuot so luong dat
        IF EXISTS (
            SELECT 1
            FROM ChiTietPhieuNhap p
            JOIN ChiTietDonMua d WITH (UPDLOCK) ON d.MaChiTietDonMua = p.MaChiTietDonMua
            WHERE p.MaPhieuNhap = @MaPhieuNhap
              AND d.SoLuongDaNhan + p.SoLuongNhan > d.SoLuongDat)
            RAISERROR(N'Số lượng nhận cộng dồn vượt số lượng đặt của đơn mua.', 16, 1);

        -- cap nhat so luong da nhan o tung dong don mua
        UPDATE d
        SET d.SoLuongDaNhan = d.SoLuongDaNhan + p.SoLuongNhan
        FROM ChiTietDonMua d
        JOIN ChiTietPhieuNhap p ON p.MaChiTietDonMua = d.MaChiTietDonMua
        WHERE p.MaPhieuNhap = @MaPhieuNhap;

        -- cong ton kho
        UPDATE s
        SET s.SoLuongTon = s.SoLuongTon + x.SoLuong
        FROM SanPham s
        JOIN (
            SELECT d.MaSanPham, SUM(p.SoLuongNhan) AS SoLuong
            FROM ChiTietPhieuNhap p
            JOIN ChiTietDonMua d ON d.MaChiTietDonMua = p.MaChiTietDonMua
            WHERE p.MaPhieuNhap = @MaPhieuNhap
            GROUP BY d.MaSanPham
        ) x ON x.MaSanPham = s.MaSanPham;

        -- doi trang thai phieu
        UPDATE PhieuNhap SET TrangThai = N'Đã xác nhận' WHERE MaPhieuNhap = @MaPhieuNhap;

        -- R42: Hoan tat khi moi dong da nhan du, nguoc lai Dang nhan hang
        UPDATE DonMua
        SET TrangThai = CASE
                WHEN NOT EXISTS (SELECT 1 FROM ChiTietDonMua WHERE MaDonMua = @MaDonMua AND SoLuongDaNhan < SoLuongDat)
                    THEN N'Hoàn tất' ELSE N'Đang nhận hàng' END
        WHERE MaDonMua = @MaDonMua;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

