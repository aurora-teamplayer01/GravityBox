# COghe Pet Life · C — Trạm nghiên cứu

[15 ảnh từ bản chạy trong Unity](review.html) · [Ba mẫu ban đầu](../../../ArtDirection/COghe/PetLife/UIReview/home-compare.png)

Ngày 19/12/2026. Các ảnh trong thư mục là ảnh chụp từ Unity Player trên macOS, dùng hồ sơ kiểm thử và khung nhìn điện thoại hoặc tablet. Màu và giai đoạn của COghe thay đổi theo hồ sơ.

## Giao diện

- Home dành trung tâm cho COghe. Bốn thanh trạng thái có số, màu và hình tương ứng với bốn nút bên dưới. Chạm lời gợi ý để mở hoạt động phù hợp. Chạm tên để xem Care. Tách ba nút Ink Lab, Album và Settings khỏi vùng bấm hồ sơ.
- Campaign cho thấy phòng tiếp theo, phần thưởng và chi phí. Training phân biệt nhóm bài tập, điều kiện mở và mức thưởng. Evolution hiện mục tiêu gần nhất, tiến độ và đường dẫn tới điều kiện còn thiếu.
- Các phòng chăm sóc dùng khay tối cùng nút chính màu bạc hà. Giữ vùng kéo vật phẩm, vùng xoay và phần mở đầu có hướng dẫn. Ink Lab tách lựa chọn màu khỏi bốn ô pha.
- Chữ Manrope được đặt theo pixel nguyên, dùng đúng tệp Bold và bỏ lớp chữ vẽ đè. Mười biểu tượng nét trắng được đóng vào phần trống của atlas hiện có. Xem [giấy phép Lucide](../../../../Studies/PetLife/ArtSource/StationSymbols-LICENSE).
- Bản iOS 0.1.0 (2026121901) dùng chế độ chơi thường, không bật chế độ mở khóa, đo hiệu năng hay hồ sơ mẫu. Thay đổi chỉ áp dụng cho Pet Life.

## Kiểm thử

Chạy `python3 -B Tools/build-pet-life.py`, sau đó `bash Tools/Tests/PetPlayer.sh <bộ thử>`. Các bộ kiểm thử Unity dùng dữ liệu tạm.

| Bộ thử đạt | Phạm vi |
| --- | --- |
| ui, story | Home và các lối tắt, trạng thái lựa chọn, phản hồi sau thao tác, khung hình E0–E10 |
| intro, intro-tablet | Xem và bỏ qua intro, ba phòng đầu, đói, bữa đầu, tắm, chơi, E1, phòng 4, luyện tập và E2 |
| wash, toys, days, rhythm | Chăm sóc, nhận thưởng, ngủ và qua ngày |
| orbit, ink, memories | Xoay, thao tác với màu, hoàn tác, album và chụp ảnh |
| agility, mini-games | Các bài linh hoạt và các trò ngắn, phần thưởng và thử lại |

Bộ kiểm thử độc lập cũng đạt với PetGestures, PetGlassIntro, PetCampaign, PetInk và PetDays trong Tools/Tests. Việc mô phỏng từng phòng và đủ điều kiện trong bài thử không thay thế lượt chơi tự do trên iPhone.

## Campaign và iPhone

Bài `campaign` đã qua 10 phòng từ bản đồ bằng thao tác kéo. Một lượt khác trên macOS dừng sau cú thứ ba ở Twin Spires (phòng 8, S16) tại giây 55, không ghi nhận từ chối hay hủy nhát kéo. Cú thứ ba của hai lượt lệch nhau khoảng 0,07 giây. Bài `campaign-controls` đã qua đủ phòng 8, 9 và 10 ở cả 30 và 60 FPS mô phỏng với thao tác khởi động lại. Bài `slime` và `adult-slime` cũng qua đủ 10 phòng với chỉ số Linh hoạt lần lượt bằng 0 và 89. Lượt bổ sung ở chế độ `-batchmode -nographics` qua được Twin Spires nhưng hết thời gian ở phòng 10 sau 21 cú nhảy. Chưa có kết luận về nguyên nhân hai lần dừng. Giữ nguyên lực kéo, vật lý, cơ quan và chi phí.

Đã cài sạch riêng COghe thử nghiệm trên iPhone 13 Pro Max. Đã xác nhận build 2026121901 và thư mục Documents trống ngay sau khi cài. Đây là kiểm tra cài đặt. Các kết quả tự động bên trên chạy trên Mac.
