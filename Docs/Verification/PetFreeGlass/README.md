# Campaign Lab · Thử đường tự do ở C11–C20

Ngày 23/12/2026 · COghe Pet Life · iOS `2026122302` · [Xem 10 phòng](review.html) · [Đoạn tổng hợp 26 giây](highlights.mp4) · [Thiết kế](../../LevelDesign/COghe/PetFreeGlass/README.md)

Trong Campaign, chọn **11–20 ›**. Giữ bản đồ góc dưới trái để nhìn các chốt cùng lúc. Không cần ghé các bệ thường hoặc lấy booster. Khi chạm đúng mặt, chốt sẽ sáng và giữ trạng thái ấy dù COghe quay lại. Hãy thử tự tìm đường trước khi xem video.

## Qua màn bằng thao tác kéo và thả

Mỗi phòng đã qua trong Unity Player trên Mac ở cả hai nhịp mô phỏng 30 và 60 Hz. Cột số cú lấy từ đường thử 30 Hz bỏ qua booster, sau khi bắt đầu lại. Đây là một lời giải, không phải số cú bắt buộc hoặc ngắn nhất.

| Phòng | Chốt | Số cú | Điểm nên thử trên điện thoại |
| --- | ---: | ---: | --- |
| [11 · Low Road](c11.mp4) | 1 | 5 | Thử lướt sát sàn qua hai khe rồi quay về từ trên cao. |
| [12 · Jet Stream](c12.mp4) | 2 | 3 | Chỉnh góc vào gió đứng để đổi hướng trên không. |
| [13 · Underbelly](c13.mp4) | 2 | 8 | Treo ngược, lấy đà và thử đổi chốt đầu tiên. |
| [14 · Bank Shot](c14.mp4) | 2 | 5 | Video có Power, cú thứ hai phản xạ hai lần. |
| [15 · Thin Ice](c15.mp4) | 2 | 9 | So sánh đập nứt rồi phá với [một cú đủ lực sau khi nhặt Power](c15_power.mp4). |
| [16 · Dive Bell](c16.mp4) | 2 | 5 | So lực cản lúc lặn với đà phóng lên ở đầu gió. |
| [17 · Cross Current](c17.mp4) | 2 | 6 | Tìm điểm chuyển dòng để tránh cá và giữ hơi. |
| [18 · Pulse Gate](c18.mp4) | 2 | 7 | Canh hai cửa cùng mở, thử dừng giữa hai cửa khi chậm một nhịp. |
| [19 · Ricochet](c19.mp4) | 3 | 10 | So đường bên với [đường nảy ba lần trong cú đầu](c19_chain.mp4). |
| [20 · Storm Drain](c20.mp4) | 3 | 10 | Thử quay lại theo tầng trên sau khi phá vách ngập nước. |

## Bằng chứng

- [Nhật ký rút gọn](runs.tsv) gồm 37 lượt kiểm tra chính, 7 lần thử lại C18–19, 17 tình huống vật phẩm và phục hồi, cùng 12 lượt chơi ghi hình bằng Metal. Mỗi video gốc quay ở 430 × 932, 30 hình/giây, không thu tiếng. Hai video bổ sung ở C15 và C19 đều kết thúc với đủ 32 hạt qua cửa.
- 20 lượt qua phòng chính đều có 32 hạt thoát. C13 qua bằng cả hai thứ tự, lần lượt 8 và 10 cú. C20 tải lại đúng một chốt và tấm kính đã nứt. Các ca ném sai và thử lại chạy riêng trên cả 10 phòng. C10 và C21 cũng qua được ở hai đầu chương.
- Ở C16, cùng lực kéo cho quãng ngang 0,317 m trong không khí và 0,240 m dưới nước. Vận tốc ngang tại điểm đo giảm từ 1,574 xuống 0,915 m/s. Vật thể nổi cao hơn, từ 0,236 lên 0,271 m.
- Thử riêng vách giòn cần hai va chạm thường hoặc một cú đủ mạnh với Power. Kiểm tra cửa đang đóng, hướng gió và bốn lần phản xạ bằng mô phỏng hạt. Các lượt thử vật phẩm gồm khiên, laser, oxy, hồi sinh, quay lại mốc và quảng cáo giả lập.
- Bộ kiểm tra mô hình Campaign đạt 15.347 phép kiểm. Xcode đã cài cập nhật và mở bản thử trên iPhone 13 Pro Max, xác nhận mã bản và tiến trình chạy. Không xóa dữ liệu. Bản thử có 40 phòng mở sẵn.

## Phạm vi

Các bài tự động chạy trong Unity Player với `PET_QA`, tách khỏi tệp chơi cá nhân. Có thể dựng lại bằng `python3 Tools/build-pet-life.py` và chạy nhóm liên quan bằng `bash Tools/Tests/PetPlayer.sh free-glass`, `bash Tools/Tests/PetPlayer.sh boosters` và `bash Tools/Tests/PetCampaign.sh`. Nhật ký trên phản ánh các lượt chạy chọn lọc trực tiếp, không đại diện toàn bộ bộ thử của game.

Nhịp mô phỏng không đo FPS iPhone. Chưa xác minh mọi đường lấy đủ ba sao hoặc độ khó với người mới. Khi chơi thử, cần quan sát xem người chơi có tự nhận ra mặt bám, chủ động nhắm qua các cửa và muốn thử đường thứ hai hay không. C01–10 và C21–40 giữ thiết kế trước đó.
