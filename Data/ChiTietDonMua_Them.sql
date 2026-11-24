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
CREATE PROCEDURE ChiTietDonMua_Them
	-- Add the parameters for the stored procedure here
	 @SoLuongDat int,
    @DonGia decimal(18,2),
    @MaDonMua int,
    @MaSanPham int,
    @SoLuongDaNhan int = 0
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	declare @MaChiTietDonMua int
	set @MaChiTietDonMua =1
	while @MaChiTietDonMua in (select MaChiTietDonMua from ChiTietDonMua)
	set @MaChiTietDonMua=@MaChiTietDonMua+1
    -- Insert statements for procedure here
	
    INSERT INTO ChiTietDonMua(MaChiTietDonMua,SoLuongDat, DonGia, ThanhTien, SoLuongDaNhan, MaDonMua, MaSanPham)
    VALUES (@MaChiTietDonMua,@SoLuongDat, @DonGia, @SoLuongDat * @DonGia, @SoLuongDaNhan, @MaDonMua, @MaSanPham);
END
GO
