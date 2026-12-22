# COghe · 57 bài Mini games trên iPhone

iPhone 13 Pro Max · iOS 18.3.2 · 21/12/2026 · Unity 6000.3.19f1 · Release 2026122104 · 1284 × 2778 · mục tiêu 60 FPS

**59,99 FPS trong bài** trên 203,63 giây có thao tác mẫu. Trong 12.215 khoảng giữa hai khung hình, chỉ một lần vượt 25 ms. Lần đó kéo dài 50,003 ms ngay lúc vào Smash Lab hạng 1. Bảng làm tròn giá trị này thành 50,0 ms. Đoạn này đạt 59,39 FPS trung bình. Đoạn ổn định lúc mới mở ứng dụng có một khoảng 116,67 ms, trước khi vào bài đầu tiên.

iOS báo nhiệt độ bình thường tại các mốc đo. Chế độ tiết kiệm pin tắt. Mục tiêu giữ ở 60 FPS, không ghi nhận chuyển sang chế độ đồ hoạ tiết kiệm. Metal báo 13.245 lần hiển thị hợp lệ và bỏ 5 mẫu không có mốc hợp lệ.

[Xem chi tiết 57 bài](iphone-stages.csv) · [Clip minh hoạ lối chơi trên Mac](review.html)

## Kết quả

| Nhóm | Khoảng hình | Giây | FPS | p95 (ms) | p99 (ms) | Max (ms) | >25 ms | >50 ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Cả lượt | 13243 | 220.865 | 59.96 | 16.67 | 16.67 | 116.67 | 2 | 2 |
| Trong bài | 12215 | 203.63 | 59.99 | 16.67 | 16.67 | 50.0 | 1 | 1 |
| Smash Lab | 916 | 15.301 | 59.87 | 16.67 | 16.67 | 50.0 | 1 | 1 |
| Candy Vault | 836 | 13.934 | 60.0 | 16.67 | 16.67 | 16.67 | 0 | 0 |
| Living Bridge | 915 | 15.251 | 60.0 | 16.67 | 16.67 | 16.67 | 0 | 0 |
| Bubble Dive | 918 | 15.301 | 60.0 | 16.67 | 16.67 | 16.67 | 0 | 0 |
| Achoo! | 916 | 15.268 | 60.0 | 16.67 | 16.67 | 16.67 | 0 | 0 |
| Snack Snap | 916 | 15.268 | 60.0 | 16.67 | 16.67 | 16.67 | 0 | 0 |
| Power gym | 1462 | 24.368 | 60.0 | 16.67 | 16.67 | 16.67 | 0 | 0 |
| Puzzle lab | 1088 | 18.135 | 60.0 | 16.67 | 16.67 | 16.67 | 0 | 0 |
| Race track | 1502 | 25.035 | 60.0 | 16.67 | 16.67 | 16.67 | 0 | 0 |
| Tentacle Beat | 916 | 15.268 | 60.0 | 16.67 | 16.67 | 16.68 | 0 | 0 |
| Jelly Juggle | 915 | 15.251 | 60.0 | 16.67 | 16.67 | 16.67 | 0 | 0 |
| Freeze Flash | 915 | 15.251 | 60.0 | 16.67 | 16.67 | 16.7 | 0 | 0 |

## Cách đo

- Dùng thời điểm khung hình thật sự xuất hiện do Metal trả về. Tính FPS bằng số khoảng hiển thị chia tổng thời gian các khoảng. Gán mỗi khoảng cho phần đang chạy khi khoảng kết thúc. P95 và p99 là mốc bao phủ 95% và 99% số khoảng đó.
- Dòng **Cả lượt** bao gồm cả lúc ổn định và chuyển bài. Dòng **Trong bài** chỉ tính lúc chạy thử các trò. Mỗi bài được lấy mẫu từ đầu tối đa 3,25 giây, riêng bài cuối mỗi thẻ tối đa 5,5 giây. Dừng mẫu sớm nếu thắng. Nhóm Power gym, Puzzle lab, Race track chạy hạng 1 ở cả 7 bài. Chín trò còn lại chạy đủ bốn thử thách. COghe E0, hồ sơ luyện tập tạm.
- Đo 57 đoạn sau khi vào danh sách, không suy rộng thành FPS toàn bộ màn chơi hoặc một phiên dài. Chỉ dùng lượt hoàn tất, bỏ hai lần ứng dụng mất trạng thái hoạt động. Mức bộ nhớ ứng dụng ghi tại các mốc là 67.6–332.0 MiB. Đây là khoảng quan sát ở các điểm lấy mẫu.
- Hai tệp tiến trình được đối chiếu theo byte với bản trước khi cài. Chế độ luyện thử và bộ ghi Metal chỉ có trên bản thử riêng. Mở game theo cách thông thường sẽ đưa về danh sách bài và không chạy tự động.

## Chạy lại trên iOS

Xuất bản thử bằng `python3 Tools/build-pet-life.py --ios --ios-folder COghe-MiniLab-iOS --mini-lab --phone-bench`. Sau khi ký và cài bản thử, dùng `PET_PHONE_APP="$BUNDLE_ID" bash Tools/Tests/PetPhone.sh "$DEVICE_ID" mini`. Lệnh này chỉ hỗ trợ định danh thử nghiệm. Để xem lại dữ liệu đã ghi dùng `python3 Tools/Tests/PetMiniPhoneReport.py trace.csv stages.csv`.
