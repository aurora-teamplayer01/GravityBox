# COghe · Đo Ad Lab trên iPhone ngày 22/12/2026

[Bảng thời gian và FPS](index.html) · [Sự kiện trong game](events.txt) · [Khung hình chậm](gaps.csv) · [Dấu bản dựng](manifest.json)

Đã kiểm tra iPhone 13 Pro Max, iOS 18.3.2, kết nối cáp, 1284 × 2778, Metal, IL2CPP Release, mục tiêu 60 FPS. Phiên đo dùng bản 2026122206 với thao tác tự động, hồ sơ E4 riêng trong thư mục tạm và đồng hồ thực. Đã cài lại và mở bản chơi 2026122207, không có chế độ tự chạy. Đối chiếu SHA-256 của bốn file tiến độ trên máy trước, sau khi đo và sau khi mở bản chơi. Cả ba lần giống nhau.

## Kết quả trải nghiệm

- COghe đi qua bốn phòng đầu bằng các lệnh kéo. C01–03 không có xen kẽ. C04 hiện khi bấm rời kết quả ở giây 66,95. Đóng xong có một lời mời Remove Ads. Từ chối trở về bản đồ.
- Tạm dừng Smash Lab 4 giây không làm giảm bộ đếm. Đã sửa bộ đếm để loại lúc ở sảnh mini game, chưa có lượt chơi, tạm dừng và khi đã thắng. Thắng Smash Lab và Candy Vault khi còn 84 giây nghỉ nên bỏ qua lần xen kẽ đó.
- Dùng 16 lần Retry ở C16 để kiểm tra chơi dưới nước, không có thêm quảng cáo. Thắng Living Bridge, sau đó Bubble Dive, quảng cáo thứ hai hiện ở giây 203,51. Hai lần cách nhau 136,56 giây. Không có lời mời mua thứ hai tự bật. Giữ ngưỡng 90 giây chơi chủ động và hai hành động. Đây là khoảng cách của kịch bản thử, không phải lịch phát cố định.
- Tại giây 209,23 khởi động bài thử thưởng riêng, đặt lại bộ đếm trên hồ sơ đo. Lượt đầu tại C12 nâng khiên miễn phí. Lượt sau chờ nạp, chủ động bấm xem, xem đủ để nhận 3 → 4 lớp, laser làm vỡ đúng một lớp. Game giữ thời gian vật lý trong khi đề nghị mở. Thắng C12 không có xen kẽ ngay sau video.
- Tự mở Settings để mô phỏng mua Remove Ads. Banner biến mất, khôi phục cục bộ hoạt động. Đóng sớm video ủ trứng E5 sau 2 giây không giảm thời gian. Video tiếp theo xem đủ giảm đúng 300 giây trên đồng hồ kết thúc.

## Hiệu năng

| Giai đoạn | Giây | FPS | P99 (ms) | Đỉnh (ms) | Lần tăng GC |
|---|---:|---:|---:|---:|---:|
| Tất cả, kể cả chuyển cảnh | 304,14 | 59,81 | 16,67 | 533,37 | 112 |
| Home có banner | 6,52 | 60,00 | 16,67 | 16,67 | 7 |
| Đang ở phòng Campaign, kể cả biên chuyển cảnh | 163,41 | 59,87 | 16,67 | 233,35 | 20 |
| Riêng C16, nằm trong số liệu Campaign | 84,92 | 60,00 | 16,67 | 16,69 | 9 |
| Mini game | 26,97 | 60,00 | 16,67 | 16,67 | 4 |
| Xen kẽ, hai lần | 10,63 | 60,00 | 16,67 | 16,67 | 0 |
| Video thưởng, ba lần gồm một lần đóng sớm | 33,05 | 60,00 | 16,67 | 16,67 | 1 |

- 18.190 mốc Metal hợp lệ cho 18.189 khoảng hiển thị, loại một mốc không hợp lệ. P95 và P99 đều 16,67 ms. Tính FPS bằng số khoảng chia tổng thời gian. Mốc Unity đầu tiên sớm hơn khung hiển thị đầu khoảng 141 ms. Sự kiện trong game tính từ khi bật phép đo, CSV tính từ khung Metal đầu.
- 15 khoảng trên 25 ms, trong đó ba khoảng trên 50 ms. C01 lần đầu là 233,35 ms, C12 lần đầu là 50,003 ms và lần mở lại C12 là 533,37 ms. Khoảng 50,003 ms ở trong hai giây sau khi đóng xen kẽ thứ hai, lúc mở C12. Khoảng 533,37 ms xảy ra khi bài đo tự rời rồi vào lại C12 liên tiếp qua bản đồ. Trong lần này trình thử chỉ để bản đồ tồn tại vài micro giây trước lệnh chuyển phòng tiếp theo. Chưa đo lại với thao tác tay chậm hơn. Cần ưu tiên đo riêng tải scene và khởi tạo tài nguyên trước khi quy nguyên nhân cho GC.
- Bộ nhớ tiến trình cao nhất ở các mốc đo là 353,7 MiB. Tất cả mốc nhiệt đều ở trạng thái bình thường, không bật chế độ tiết kiệm pin. Đây là lượt đo ngắn, chưa đánh giá chơi liên tục 15–20 phút. GC dùng chênh lệch của `GC.CollectionCount(0)`, không đo số byte cấp phát hay thời gian dừng GC.
- Game chạy quảng cáo dựng bằng UI và giao dịch giả lập. Chưa có chi phí mạng, giải mã video của SDK quảng cáo, thanh toán hoặc chuyển ứng dụng thật. Chưa đo chi phí CPU từng hàm hay GPU riêng. Các cột chi phí update và trường cost trong tệp gốc là giá trị giữ chỗ.

## Kiểm tra dữ liệu

Bộ kiểm tra tổng hợp lúc kết thúc báo lỗi vì tính cả lần người thử tự bấm Remove Ads trong Settings thành một lần mời tự động. Giữ nguyên trạng thái `# interrupted` trong [tệp gốc](frames.csv.gz) và dòng lỗi cuối trong [nhật ký](events.txt). Đối chiếu độc lập từ chuỗi khung hình cho thấy hai lần vào cùng bảng, một sau khi đóng xen kẽ đầu tiên ở mốc Metal 72,28 giây và một qua Settings ở mốc 271,53 giây rồi chuyển sang xác nhận mua. Đã sửa cách phân loại trong công cụ cho lượt đo kế tiếp. Chưa chạy lại toàn bộ trên iPhone sau sửa công cụ. Không có sự kiện chuyển nền khi đo. Phân tích sử dụng toàn bộ mẫu đã ghi đến sau khi xác nhận cả hai video ủ trứng, không coi kiểm tra tổng hợp tự động là đạt.

[Bảng gộp](summary.csv) · [Từng đoạn](segments.csv) · [Hai giây trước và sau quảng cáo](windows.csv) · [Nhiệt và bộ nhớ](markers.csv)
