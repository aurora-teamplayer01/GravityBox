# COghe · Chuyển động và biểu cảm

[Video 52 giây](COghe.mp4) · [Phòng trưng bày](../abyss.html) · [Hướng dẫn bản chơi](../README.md)

Ngày 16/12/2026, nhánh `codex/coghe-pet-life`. Bản macOS dùng Unity 6000.3.19f1. Video gồm 1.570 khung hình thật của ứng dụng ở 540 × 1080, phát ở 30 hình/giây theo đồng hồ mô phỏng. Bản quay dùng hồ sơ thử riêng và nhảy qua thời gian nuôi. Nhạc nền cùng 55 âm thanh được ghép từ tệp trong game theo thời điểm ứng dụng gọi phát. Video dùng để xem chuyển động. Đo thời gian khung hình được chạy riêng, tắt quay.

| Mốc | Có gì để xem |
| --- | --- |
| 00:00 | Giọt mực thành hình, rơi xuống, nén người, mở mắt và chào |
| 00:04 | Chạm má khiến COghe giật mình rồi quay lại nhìn. Vuốt ngang khiến bé dụi người, cong mí và ửng má |
| 00:07 | Mắt bám theo táo, hàm mở, hai nhịp nhai rồi nuốt |
| 00:10 | COghe chờ bóng, đón trên không và trả bóng |
| 00:13 | Xoa bọt, xả nước, lắc văng giọt và bật lên khi khô |
| 00:17 | Ngáp, rũ vây, khép mắt và thở sau mép chăn |
| 00:22 | E1 thiên về Sức mạnh. Ngực mở rồi hạ thân nặng xuống bệ |
| 00:32 | E3 thiên về Linh hoạt. Lượn ngang rồi nghiêng mình đổi hướng |
| 00:42 | E9 thiên về Sáng tạo. Mở mào theo vòng cung, quay lại nhìn chủ |

## Cách thử khi tự chơi

- Chạm liên tiếp rồi vuốt qua hai má. Chuyển động đang diễn được tiếp nối theo vận tốc hiện có. Để bé tự chơi một lúc sẽ thấy bé tò mò nhìn theo đốm sáng, hắt hơi và ngáp.
- Trong Kitchen, thử cho ăn lúc đã no. Bé lắc đầu và không tiêu Drops. Khi mở đủ món, thử so sánh kẹo nóng, kem lạnh, chanh chua và bánh quả mọng.
- Từ Album, chọn một lần tiến hoá rồi bấm Replay. Thử Skip khi quả cầu khép lại, sau đó mở lại với giảm chuyển động. Cả hai đều phải ra đúng hình thái đã lưu.
- Bài luyện tập và các lần trượt qua khe giữ nguyên lực, tiếp xúc và cách tính điểm. Hệ hạt thể hiện chuyển động ở lớp hiển thị. Động tác ngực, hàm và cổ thay đổi theo phản ứng, râu và vây theo sau.

## Kiểm tra lại

Chạy từ gốc kho mã. Các lệnh dùng dữ liệu tạm. Cần FFmpeg cho bước tạo video.

```sh
python3 Tools/build-pet-life.py
bash Tools/Tests/PetLife.sh
bash Tools/Tests/PetGestures.sh
bash Tools/Tests/PetPlayer.sh all
bash Tools/Tests/PetPlayer.sh motion
bash Tools/Tests/PetPlayer.sh reel
```

Bộ kiểm tra chuyển động đi qua E1 đến E9 bằng thao tác giữ nút sau khi cấp đủ điều kiện cho hồ sơ thử. Tại mỗi mốc, kiểm tra rằng phần kén đã khép kín trước và sau khi đổi hình, bề mặt còn đỉnh, tỷ lệ dương, có thể xem lại, bỏ qua và giảm chuyển động, không trừ tiền hay tinh thạch lần hai. Kiểm tra thêm 45 khung hình chạm nhanh, 6 món ăn khi đã lớn, từ chối khi no và một vòng nghỉ ở E9. Các kiểm tra hình học đi cùng việc xem lại hình chụp ở các mốc trong video.

### Kết quả trên Mac

- Đạt 9.109 kiểm tra dữ liệu, 96 lượt giải và 72 trường hợp đồ chơi. Bốn tần số 15, 30, 60 và 120 Hz ở đây là tần số cấp đầu vào.
- Chạy ứng dụng thực, hoàn thành 24 bài tập thường, 7 bài Slime ở E0 và lại cả 7 bài ở E9. Kiểm tra chuyển động và xem lại 9 mốc đều đạt. Hồ sơ người chơi không tham gia kiểm thử.
- Apple M5, cửa sổ 460 × 880, mỗi lượt lấy 2.632 khoảng thời gian thực giữa các khung, loại các khung đầu mỗi đoạn. Cùng kịch bản 2.709 khung mô phỏng ở bước 1/60 giây, tắt chụp hình và âm thanh. Kịch bản dựng sẵn trạng thái trước mỗi lần tiến hoá. Bản cũ được gắn thêm bộ ghi kiểm thử. [Trích log](checks.txt)

| Bản chạy | Trung vị | P95 | P99 |
| --- | ---: | ---: | ---: |
| Trước | 3,60 ms | 13,51 ms | 14,21 ms |
| Sau | 3,60 ms | 13,66 ms | 14,59 ms |

Mỗi cột lấy từ một lượt trên mỗi bản. Sai khác nhỏ, chưa có căn cứ kết luận tốc độ kết xuất cải thiện. Cảm giác mượt được xử lý bằng nhịp động tác, thời gian chuyển hướng và độ trễ giữa các bộ phận. Chưa đo phiên bản chuyển động này trên điện thoại thật.
