# COghe Lab · Giao diện phòng thí nghiệm sáng

[Đối chiếu game và mẫu A](review.html) · [Khung điện thoại](screens.jpg) · [Khung tablet](tablet.jpg) · [Mẫu có vùng chạm](../../../ArtDirection/COghe/PetLife/MobileUI/review.html)

Ngày 18/12/2026, Unity 6000.3.19f1 trên macOS. Ảnh JPG ghép từ các ảnh chụp liên tiếp của bản chơi, giữ nguyên chữ và nhân vật. Thẻ trò chơi dùng tranh minh hoạ. Trong bài tập, COghe mang hình thái của hồ sơ đang chơi.

## Mở bản thử

Chạy `python3 Tools/build-pet-life.py` từ gốc dự án khi cần build lại. Ba cách mở nằm trong `Builds/COghePetLife`.

| Tệp | Điểm bắt đầu | Dữ liệu |
| --- | --- | --- |
| `COghe - Mobile UI.command` | E2, Lv6, ngày 1. Còn thiếu một ngày để tiến hoá | Phiên tạm riêng |
| `COghe - Fresh Start.command` | Chọn tuổi, intro và các phòng kính đầu | Phiên tạm riêng |
| `COghe.app` | Tiếp tục tiến độ hoặc bắt đầu nếu chưa có hồ sơ | Lưu thông thường |

## Một vòng chơi thử

1. Chạm mặt bé rồi vuốt chỗ trống để so sánh vuốt ve với xoay phòng. Huy hiệu góc trái mở số đo, sách mở album, bánh răng mở cài đặt. [Xem các bảng](diary.jpg).
2. Chọn **Feed**, kéo táo ra ngoài rồi thử lại gần miệng. Món trả phí cần xác nhận riêng. **Wash** dùng bồn ngâm, xà phòng, vòi xả và khăn. [Từng bước tắm](wash.jpg).
3. Trong **Play → Toy chest**, kéo đồ đã sở hữu ra khỏi ngăn. Thả ngang qua một ô có giá vẫn chỉ chơi với món đang cầm. Có thể dùng `COghe - Care Lab.command` để thử đủ chín món. [Xem kho đồ chơi](toys.jpg).
4. Mở **Train**. Bốn tranh dẫn tới bốn chuỗi bài từ E1. Chọn **Classic** để xem 31 bài cũ. Xem trước miễn phí, mỗi lượt tính phí khi thao tác hợp lệ đầu tiên. [Bốn kiểu điều khiển](practice.jpg).
5. Nếu muốn thử tiến hoá ngay, mở lại bản Mobile UI để bắt đầu với cùng trạng thái. **Rest** cho chọn ngủ hoặc phơi nắng. Khi chỉ còn thiếu ngày, chạm mặt trăng hoặc **Evolve → Go to bed** sẽ vào thẳng phòng ngủ. Kéo chăn, chọn ngủ rồi thử bỏ qua để sang ngày 2. Bỏ qua là mô phỏng nội bộ. Khi đã đủ điều kiện, giữ nút trên màn tiến hoá để xác nhận. [Các phòng chăm](care.jpg) · [Trước và sau khi ngủ](growth.jpg).

## Kết cấu hình ảnh

- [Bộ đóng gói](../../../../Studies/PetLife/Assets/Editor/PetLabAtlas.cs) đọc [mẫu gốc](../../../ArtDirection/COghe/PetLife/MobileUI/lab.png) và [30 đạo cụ](../../../../Studies/PetLife/ArtSource/Props.png). Giữ nguyên kích thước tệp nguồn vì vùng cắt tính bằng pixel. Khi thay tranh cần cập nhật vùng cắt và kiểm tra viền trong suốt.
- Huy hiệu cố định dùng ảnh linh vật. Chân dung chính trong phòng là mô hình hạt đang chạy. Trứng là tranh có ánh sáng và hạt sáng thay đổi theo trạng thái. Hình thái sắp nở luôn được giữ kín.
- Chỉ một atlas 1024 × 1408 cho tranh và đạo cụ. Chữ, số, cung nhu cầu, màu nút và phản hồi chạm do Unity vẽ. Mỗi điều khiển lấy trạng thái từ mô hình trò chơi. Bộ dựng giao diện dùng chung lưới, không tạo một GameObject riêng cho từng nét viền.

## Kiểm tra lại

Chạy từng nhóm bằng `bash Tools/Tests/PetPlayer.sh ui` và thay `ui` bằng tên nhóm tương ứng. Ảnh và log thô được tạo trong `Artifacts/PetLifeRuns`. Các nhóm dùng hồ sơ tạm.

| Nhóm | Trường hợp kiểm tra |
| --- | --- |
| `ui` | 430 × 932 và 768 × 1024. Lối tắt Home, điều hướng ngược, kéo táo, cả hai lựa chọn nghỉ, chạm gợi ý, không tự tiêu tài nguyên |
| `days`, `rhythm` | Nắng một lần, đánh thức sớm, nhận thưởng sai phiên, qua ngày, giữ để lên E3, chi phí tập và điểm kinh nghiệm |
| `wash`, `toys`, `roam` | Tắm, gắp đồ, thả qua ô khác, chuyển đồ, bám sàn khi bò, chạm và vuốt, giảm chuyển động |
| `orbit`, `motion`, `memories` | 504 góc nhìn ở mỗi tỷ lệ, bảy phòng, E0/E3/E9, chín lần biến đổi, album và xuất ảnh |
| `story`, `intro`, `intro-tablet` | Hồ sơ cũ, xem intro và bỏ qua, ba phòng liên tiếp, báo đói, chăm, chuyển E1–E2 |
| `lessons`, `slime`, `adult-slime` | 24 bài Classic ngoài phòng kính, bảy phòng kính với cơ thể nhỏ và trưởng thành |
| `mini-games` | 16 thử thách trên hai tỷ lệ. Mở bài, điều khiển, âm thanh, phần thưởng, thử lại, quay về chăm khi đói |

Các bộ kiểm thử mô hình và cử chỉ nằm trong `Tools/Tests`. Lượt này gồm 191.669 kiểm tra PetLife, 555 kiểm tra ngày nuôi, 9.104 kiểm tra intro, 359 kiểm tra lịch sử chăm sóc, 154 bố trí đường tập và 1.728 lượt giải mô phỏng ở 15/30/60/120 Hz. Đây là kiểm thử bằng kịch bản trên Mac. Xem [kết quả đo thực tế trên iPhone 13 Pro Max](iPhone.md) để đối chiếu với bản Mac.

[Kết quả 26 lượt kiểm tra Unity](checks.txt) bao gồm cả lượt thử cửa sổ Mac 480 × 840 và bài kiểm tra giữ nguyên hạng sau khi chơi lại.
