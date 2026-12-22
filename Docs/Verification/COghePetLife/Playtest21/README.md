# COghe · Bản chơi thử ngày 21/12/2026

[Xem cả bộ](review.html) · [16 giây vào Glass House](glass.mp4) · [Hai lần nở](../CareResponse/emergence.mp4)

## Chơi lại trên Mac

Trong `Builds/COghePetLife`, mở **COghe - Fresh Start.command** để chơi từ đầu hoặc **COghe - Campaign Lab.command** để chọn bất kỳ phòng nào trong 20 phòng. Hai phiên này dùng dữ liệu tạm. Mở **COghe.app** để dùng hồ sơ thường.

- Để [COghe đùa trong ống](lick.png), chạm một lần rồi quan sát [cú bật](leap.png) và [cú nảy](rebound.png). Thử vuốt khỏi ứng dụng trong lúc kéo rồi quay lại. Phải kéo được ngay. Nếu đã bấm Pause trước khi rời, bảng tạm dừng phải còn nguyên.
- C01–03 thưởng 8 XP mỗi lần thắng đầu. C04–20 thưởng 20 XP mỗi lần thắng đầu. Nút chuyển phòng không phát thưởng lần nữa. Drops và tinh thạch hiện khi có thay đổi thật ở phần luyện tập.
- Thử lúc đói và mệt. Sau khi đã chăm đủ, [nút quay lại phòng 06](return-to-room.png) dẫn thẳng tới màn đang chờ. Chọn bài không tốn lượt trước thao tác chơi đầu tiên.
- Từ E1 đến E2 cần thắng C04 và ba lượt tập. Có thể vào Ink Lab khi luyện. Mô phỏng 16 cách chọn môn và chỉ số phụ cho mốc E1 khoảng phút 5 và E2 khoảng phút 11 giây 44. Số lượt cần thắng tăng từ hai lên bốn. Thời gian thật phụ thuộc vào người chơi.
- [Hướng dẫn mở đầu](../FirstContact/GlassArrival.md) · [Ăn, ngủ và mười lần biến hình](../CareResponse/README.md) · [Kết quả vật lý, giải từng phòng và cứu hộ](../Tide/README.md)

## Kết quả kiểm thử

- Unity 6000.3.19f1 trên macOS chạy cả xem phim và Skip tới E2. Năm tình huống trên các khung hình dọc với E0 và E10 kiểm tra mất tiêu điểm khi kéo, tạm dừng thủ công và trở lại chơi. Thử cả điện thoại và tablet ở hai luồng trở lại từ chăm sóc và từ Ink Lab.
- Lượt tự động đi qua bản đồ từ C01 đến C20 sử dụng dữ liệu kiểm thử đủ điều kiện, không tự đặt trạng thái qua phòng. Có 293 cú bật, 298 lượt chạm kính, 245 lần trượt và 20 lần ra cửa. Lượt này chạy trước lần tinh chỉnh phao cuối C20. C10 và C20 lần lượt tốn 17 và 27 cú trong hành trình liên tục, so với 15 và 26 cú trong lượt thử riêng. Đường giải thử riêng C11–20 tăng từ 16 đến 26 cú. Đây là đường đã chơi được, chưa xác định số cú tối thiểu.
- 40 lượt giải C11–20 ở 30 và 60 Hz, hai mức chỉ số. 100 lượt kéo tự do, thử rơi, hết hơi và mở lại giữa lúc di chuyển. So sánh hai cú kéo giống nhau tại C16 ghi nhận vận tốc ngang giảm khoảng 42% khi ngập. Bộ thử 16 thử thách và bộ 20 hạng Linh hoạt đều qua trên hai khung hình.
- 78 hiệu ứng được lọc khi dựng game. Giữ nguyên nhạc. Bản Mac đo độ lớn trung bình theo RMS của kèn từ khoảng −10,6 xuống −19,2 dBFS, xả nước từ khoảng −12,5 xuống −22,5 dBFS. Kiểm tra tín hiệu đã nạp của năm âm đại diện. Lượt 21 bài tập có 191 tín hiệu, đỉnh 0,8078 trên thang 1. Không thấy mẫu chạm ngưỡng cắt trong các lượt đo. Hai video ghép lại tiếng theo thời điểm trong game, không dùng làm phép đo âm lượng.
- Đã ký bản thử iPhone 2026122102. Các phép đo kể trên dùng macOS. Cần nghe loa iPhone, thử đa nhiệm iOS và xác nhận độ khó với người chơi thực.

## Lệnh kiểm tra lại

Từ thư mục gốc, dùng các phiên thử riêng. Ghi hình và kiểm tra đủ các phòng cần vài phút.

```sh
python3 Tools/build-pet-life.py
for suite in PetLife PetGlassIntro PetDays PetTrainingEconomy PetCampaign PetCareHistory PetInk PetGestures
do
  sh "Tools/Tests/$suite.sh" || exit 1
done
for test in intro intro-tablet glass continuity lessons campaign mini-games agility agility-tablet tanks
do
  PET_AUDIO_PROOF=1 bash Tools/Tests/PetPlayer.sh "$test" || exit 1
done
python3 Tools/Tests/PetTrainingAudio.py Artifacts/PetLifeRuns campaign-slime
```
