# COghe · Thả vào ống nghiệm và âm thanh luyện tập

Đây là tư liệu của bản 17/12. Xem [bản mới ngày 21/12](../Playtest21/README.md) để kiểm tra cảnh chờ chạm, chuyển phòng và âm thanh của 20 màn.

[Video từ cảnh đỡ COghe đến khi qua Glass House](Glove-Glass.mp4) · [Điện thoại](Release.png) · [Tablet](Withdraw.png)

**17/12/2026** · Bản Play Lab **2026121708** cài cập nhật trên iPhone 13 Pro Max. Cả hai tệp tiến độ giữ nguyên kích thước và thời gian sửa sau khi cài. iOS đã mở ứng dụng. Chọn **Intro + Glass** để chạy với hồ sơ tạm. Đóng hẳn rồi mở lại ứng dụng, chọn **Pet Life** để vào hồ sơ chính.

## Thay đổi

- Nhà khoa học khum cả hai tay để đỡ COghe rồi mở tay trên miệng ống. Mỗi tay nối vai, khuỷu và cổ tay thành một chuỗi. Hai ngón cái ở phía ngoài, ngón út đỡ bé từ dưới. Khi máy quay tiến sát ống, hai tay tiếp tục lùi ra hai bên.
- Kiểm tra tự động trong hai lượt quay dọc dùng vị trí khớp theo góc máy ở từng khung. Bài kiểm tra phát hiện tay nối sai vai, khuỷu và cổ tay rời nhau, ngón cái quay vào trong, cổ tay vặn ngược hay hai ngón út chồng lên nhau. Khi ống hiện ra, kiểm tra khoảng hở giữa đầu ngón út và mặt bao quanh ống.
- Bảy phòng kính dùng tín hiệu kéo, số cú phóng thực sự, tiếp xúc của các hạt, đệm bật, công tắc và lỗ thoát. Cường độ va phụ thuộc vận tốc hướng vào mặt kính. Tốc độ dọc mặt kính điều khiển tiếng trượt. Một cụm hạt chạm cùng lúc phát một cặp tiếng kính và tiếng thân mềm. Chặn lặp trong 115 ms. Tạm dừng và thử lại sẽ ngắt tiếng trượt.
- 24 bài tập còn lại có tiếng theo từng thao tác, gồm đẩy, kéo, bánh răng, bật nhảy, đáp, nhịp chạy, ráp hình và chui ống. Candy Vault trong Play Lab dùng tiếng kính khi bật tường. Giữ nguyên bộ điều khiển, vật lý, năng lượng, phần thưởng và độ khó.

## Kiểm tra

| Trường hợp | Kết quả |
|---|---|
| Intro | 5 lượt qua gồm hai khung hình, bỏ qua ở hai thời điểm và giảm chuyển động. Xuất 21 ảnh lúc thả trên mỗi tỷ lệ. Cả hai đường xem đầy đủ và bỏ qua đều chơi tới E2. |
| Bảy phòng kính ở E0 và E9 | Mỗi lượt có 46 cú phóng và 46 tiếng nhảy, 55 cụm tiếng va kính, 43 lần bắt đầu trượt, 3 lần bật đệm và 7 lần vào lỗ. Đều qua đủ 7 phòng. |
| 24 bài khác | 24/24 qua trong Unity, 288 lần phát tiếng. 1.728 lượt mô phỏng và 96 lượt kiểm tra âm thanh ở 15/30/60/120 Hz. |
| Tắt tiếng và thử lại | Kiểm tra nút nốt nhạc trong luồng bỏ qua trên tablet. Glass House dừng giữa cú nhảy, tiếp tục và đặt lại miễn phí. |
| Play Lab | Cả hai khung 430 × 932 và 768 × 1024 qua 384 lượt giải mô phỏng cùng bốn lượt chơi qua UI trên mỗi khung. |
| Hồ sơ và onboarding | Qua 191.748 kiểm tra Pet Life và 2.550 kiểm tra phần mở đầu. |

Bộ đo trên macOS lấy mẫu đầu ra của Unity khi chỉ bật tiếng luyện tập. Tín hiệu có ở cả 14 lượt phòng kính và bài kiểm tra 24 bài khác. Biên độ đỉnh lớn nhất 0,539 trên thang 1. Đây là số đo phần mềm. Cần nghe loa iPhone để đánh giá cảm giác thực tế. Video minh họa dùng khung hình từ Unity và âm thanh gốc phối lại theo thời điểm trong log. Độ dài và cao độ của tiếng trượt trong video là xấp xỉ.

## Chạy lại từ thư mục gốc

```sh
python3 -B Tools/build-pet-life.py
sh Tools/Tests/PetGestures.sh
sh Tools/Tests/PetLife.sh
sh Tools/Tests/PetGlassIntro.sh
bash Tools/Tests/PetPlayer.sh cinema
bash Tools/Tests/PetPlayer.sh intro
bash Tools/Tests/PetPlayer.sh intro-tablet
bash Tools/Tests/PetPlayer.sh arcade
bash Tools/Tests/PetPlayer.sh glass
PET_AUDIO_PROOF=1 bash Tools/Tests/PetPlayer.sh all
python3 -B Tools/Tests/PetTrainingAudio.py
```
