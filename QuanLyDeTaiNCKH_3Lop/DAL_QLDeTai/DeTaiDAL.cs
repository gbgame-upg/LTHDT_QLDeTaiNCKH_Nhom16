using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using DTO_QLDeTai;

namespace DAL_QLDeTai
{
    public class DeTaiDAL
    {
        public List<DeTaiDTO> DocDuLieuTuXML(string duongDan)
        {
            List<DeTaiDTO> danhSachDeTai = new List<DeTaiDTO>();

            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(duongDan);
                XmlNodeList danhSachNode = xmlDoc.SelectNodes("/DanhSachDeTai/DeTai");

                foreach (XmlNode node in danhSachNode)
                {
                    string loaiDeTai = node.Attributes["LoaiDeTai"].Value;

                    // Đọc thông tin chung
                    string maDeTai = node.SelectSingleNode("MaDeTai").InnerText;
                    string tenDeTai = node.SelectSingleNode("TenDeTai").InnerText;
                    DateTime ngayBatDau = DateTime.Parse(node.SelectSingleNode("NgayBatDau").InnerText);
                    DateTime ngayKetThuc = DateTime.Parse(node.SelectSingleNode("NgayKetThuc").InnerText);
                    double heSoTang = double.Parse(node.SelectSingleNode("HeSoTangKinhPhi").InnerText);

                    // Đọc sinh viên
                    XmlNode svNode = node.SelectSingleNode("SinhVienChuTri");
                    SinhVienDTO sv = new SinhVienDTO(
                        svNode.SelectSingleNode("MaSo").InnerText,
                        svNode.SelectSingleNode("HoTen").InnerText,
                        svNode.SelectSingleNode("Khoa").InnerText
                    );

                    // Đọc giảng viên
                    XmlNode gvNode = node.SelectSingleNode("GiangVienHuongDan");
                    GiaoVienDTO gv = new GiaoVienDTO(
                        gvNode.SelectSingleNode("MaSo").InnerText,
                        gvNode.SelectSingleNode("HoTen").InnerText,
                        gvNode.SelectSingleNode("Khoa").InnerText
                    );

                    DeTaiDTO deTai = null;

                    // Tạo đối tượng theo loại đề tài
                    switch (loaiDeTai)
                    {
                        case "LyThuyet":
                            bool apDung = bool.Parse(node.SelectSingleNode("ApDungThucTe").InnerText);
                            deTai = new DeTaiLyThuyetDTO { ApDungThucTe = apDung };
                            break;

                        case "KinhTe":
                            int soCauHoi = int.Parse(node.SelectSingleNode("SoCauHoiKhaoSat").InnerText);
                            deTai = new DeTaiKinhTeDTO { SoCauHoiKhaoSat = soCauHoi };
                            break;

                        case "CongNghe":
                            string moiTruong = node.SelectSingleNode("MoiTruong").InnerText;
                            deTai = new DeTaiCongNgheDTO { MoiTruong = moiTruong };
                            break;
                    }

                    if (deTai != null)
                    {
                        deTai.MaDeTai = maDeTai;
                        deTai.TenDeTai = tenDeTai;
                        deTai.NgayBatDau = ngayBatDau;
                        deTai.NgayKetThuc = ngayKetThuc;
                        deTai.HeSoTangKinhPhi = heSoTang;
                        deTai.SinhVienChuTri = sv;
                        deTai.GiangVienHuongDan = gv;

                        danhSachDeTai.Add(deTai);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Loi khi doc file XML: {ex.Message}");
            }

            return danhSachDeTai;
        }

        public void GhiDuLieuVaoXML(string duongDan, List<DeTaiDTO> danhSachDeTai)
        {
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                XmlDeclaration xmlDeclaration = xmlDoc.CreateXmlDeclaration("1.0", "utf-8", null);
                xmlDoc.AppendChild(xmlDeclaration);

                XmlElement root = xmlDoc.CreateElement("DanhSachDeTai");
                xmlDoc.AppendChild(root);

                foreach (var deTai in danhSachDeTai)
                {
                    XmlElement deTaiElement = xmlDoc.CreateElement("DeTai");

                    // Set loại đề tài
                    if (deTai is DeTaiLyThuyetDTO)
                        deTaiElement.SetAttribute("LoaiDeTai", "LyThuyet");
                    else if (deTai is DeTaiKinhTeDTO)
                        deTaiElement.SetAttribute("LoaiDeTai", "KinhTe");
                    else if (deTai is DeTaiCongNgheDTO)
                        deTaiElement.SetAttribute("LoaiDeTai", "CongNghe");

                    // Thêm thông tin chung
                    ThemElement(xmlDoc, deTaiElement, "MaDeTai", deTai.MaDeTai);
                    ThemElement(xmlDoc, deTaiElement, "TenDeTai", deTai.TenDeTai);
                    ThemElement(xmlDoc, deTaiElement, "NgayBatDau", deTai.NgayBatDau.ToString("yyyy-MM-dd"));
                    ThemElement(xmlDoc, deTaiElement, "NgayKetThuc", deTai.NgayKetThuc.ToString("yyyy-MM-dd"));
                    ThemElement(xmlDoc, deTaiElement, "HeSoTangKinhPhi", deTai.HeSoTangKinhPhi.ToString());

                    // Thêm sinh viên
                    XmlElement svElement = xmlDoc.CreateElement("SinhVienChuTri");
                    ThemElement(xmlDoc, svElement, "MaSo", deTai.SinhVienChuTri.MaSo);
                    ThemElement(xmlDoc, svElement, "HoTen", deTai.SinhVienChuTri.HoTen);
                    ThemElement(xmlDoc, svElement, "Khoa", deTai.SinhVienChuTri.Khoa);
                    deTaiElement.AppendChild(svElement);

                    // Thêm giảng viên
                    XmlElement gvElement = xmlDoc.CreateElement("GiangVienHuongDan");
                    ThemElement(xmlDoc, gvElement, "MaSo", deTai.GiangVienHuongDan.MaSo);
                    ThemElement(xmlDoc, gvElement, "HoTen", deTai.GiangVienHuongDan.HoTen);
                    ThemElement(xmlDoc, gvElement, "Khoa", deTai.GiangVienHuongDan.Khoa);
                    deTaiElement.AppendChild(gvElement);

                    // Thêm thuộc tính riêng
                    if (deTai is DeTaiLyThuyetDTO dt1)
                    {
                        ThemElement(xmlDoc, deTaiElement, "ApDungThucTe", dt1.ApDungThucTe.ToString().ToLower());
                    }
                    else if (deTai is DeTaiKinhTeDTO dt2)
                    {
                        ThemElement(xmlDoc, deTaiElement, "SoCauHoiKhaoSat", dt2.SoCauHoiKhaoSat.ToString());
                    }
                    else if (deTai is DeTaiCongNgheDTO dt3)
                    {
                        ThemElement(xmlDoc, deTaiElement, "MoiTruong", dt3.MoiTruong);
                    }

                    root.AppendChild(deTaiElement);
                }

                xmlDoc.Save(duongDan);
            }
            catch (Exception ex)
            {
                throw new Exception($"Loi khi ghi file XML: {ex.Message}");
            }
        }

        private void ThemElement(XmlDocument doc, XmlElement parent, string tenTag, string giaTri)
        {
            XmlElement element = doc.CreateElement(tenTag);
            element.InnerText = giaTri;
            parent.AppendChild(element);
        }
    }
}