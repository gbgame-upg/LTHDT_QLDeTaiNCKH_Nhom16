using System;
using System.Text;
using GUI_QLDeTai;

namespace GUI_QLDeTai
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            DeTaiGUI gui = new DeTaiGUI();
            string duongDanXML = @"..\..\..\Data\DanhSachDeTai.xml";
            bool daDocFile = false;

            int luaChon;
            do
            {
                Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║         HỆ THỐNG QUẢN LÝ ĐỀ TÀI NGHIÊN CỨU KHOA HỌC (3 LỚP)                ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════╝");
                Console.WriteLine("1. Đọc dữ liệu từ file XML");
                Console.WriteLine("2. Thêm đề tài mới từ bàn phím");
                Console.WriteLine("3. Xuất danh sách các đề tài");
                Console.WriteLine("4. Tìm kiếm đề tài");
                Console.WriteLine("5. Xuất danh sách các đề tài khi biết tên giảng viên hướng dẫn ");
                Console.WriteLine("6. So sánh kinh phí trước khi tăng");
                Console.WriteLine("7. Tăng kinh phí 10% cho tất cả đề tài");
                Console.WriteLine("8. So sánh kinh phí sau khi tăng");
                Console.WriteLine("9. Thống kê đề tài theo trạng thái");
                Console.WriteLine("10. Danh sách đặc biệt :\nXuất danh sách các đề tài có kinh phí trên 10 triệu " +
                    "\n Xuất danh sách các đề tài thuộc lĩnh vực nghiên cứu lý thuyết và có khả năng triển khai vào thực tế. " +
                    "\n In ra danh sách đề tài có số câu hỏi khảo sát trên 100 câu. " +
                    "\n In ra danh sách đề tài có thời gian thực hiện trên 4 tháng. ");
                Console.WriteLine("11. Ghi dữ liệu ra file XML mới");
                Console.WriteLine("0. Thoát chương trình");
                Console.WriteLine("──────────────────────────────────────────────────────────────────────────────");
                Console.Write("  Nhập lựa chọn của bạn: ");

                if (!int.TryParse(Console.ReadLine(), out luaChon))
                {
                    luaChon = -1;
                }

                switch (luaChon)
                {
                    case 1:
                        Console.WriteLine("[1] Đọc dữ liệu từ file XML");
                        gui.DocDuLieuTuXML(duongDanXML);
                        daDocFile = true;
                        break;

                    case 2:
                        if (!daDocFile)
                        {
                            Console.WriteLine(" Hãy đọc dữ liệu từ file trước (chọn mục 1)!");
                        }
                        else
                        {
                            Console.WriteLine("[2] Thêm đề tài mới từ bàn phím");
                            gui.ThemDeTaiTuBanPhim();
                        }
                        break;

                    case 3:
                        if (daDocFile)
                            gui.XuatDanhSachDeTai();
                        else
                            Console.WriteLine(" Chưa có dữ liệu! Hãy đọc file XML trước.");
                        break;

                    case 4:
                        if (daDocFile)
                            gui.TimKiemDeTai();
                        else
                            Console.WriteLine(" Chưa có dữ liệu để tìm kiếm!");
                        break;
                    case 5:
                        if (daDocFile)
                            gui.XuatDeTaiTheoGiangVien();
                        else
                            Console.WriteLine(" Chưa có dữ liệu!");
                        break;

                    case 6:
                        if (daDocFile)
                            gui.SoSanhKinhPhiTruocVaSauTang();
                        else
                            Console.WriteLine(" Chưa có dữ liệu!");
                        break;

                    case 7:
                        if (daDocFile)
                            gui.TangKinhPhi10PhanTramChoTatCa();
                        else
                            Console.WriteLine(" Chưa có dữ liệu!");
                        break;

                    case 8:
                        if (daDocFile)
                            gui.SoSanhKinhPhiTruocVaSauTang();
                        else
                            Console.WriteLine(" Chưa có dữ liệu!");
                        break;

                    case 9:
                        if (daDocFile)
                            gui.ThongKeDeTaiTheoTrangThai();
                        else
                            Console.WriteLine(" Chưa có dữ liệu!");
                        break;

                    case 10:
                        if (daDocFile)
                            gui.BoSung4CauCuoi();
                        else
                            Console.WriteLine(" Chưa có dữ liệu!");
                        break;

                    case 11:
                        if (daDocFile)
                        {
                            Console.Write("Nhập tên file XML mới (vd: DanhSachDeTai_Updated.xml): ");
                            string tenFile = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(tenFile))
                                tenFile = "DanhSachDeTai_Updated.xml";

                            gui.GhiDuLieuVaoXML(tenFile);
                        }
                        else
                            Console.WriteLine(" Chưa có dữ liệu để ghi!");
                        break;

                    case 0:
                        Console.WriteLine(" Đang thoát chương trình...");
                        break;

                    default:
                        Console.WriteLine(" Lựa chọn không hợp lệ! Vui lòng nhập lại.");
                        break;
                }

                if (luaChon != 0)
                {
                    Console.WriteLine("\n\t**********************************************************");
                }

            } while (luaChon != 0);

            Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║               CHUONG TRINH KET THUC                                        ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════╝");
        }
    }
}