# Campaign · Phòng mở rộng

24/12/2026 · Unity 6000.3.19f1 · macOS · [Bản đồ đối chiếu](review.html#c50) · [Thiết kế và hướng chơi](../../LevelDesign/COghe/PetExpedition/README.md)

Mở **COghe - Campaign Lab.command** trong `Builds/COghePetLife`. Chọn Campaign rồi chọn phòng. Bản thử dùng hồ sơ E4 tạm, mở cả 50 bài và không ghi đè tiến độ thường. Giữ bản đồ nhỏ để xem cả phòng. Trong trang đối chiếu, chọn **Xem cú bật** để hiện điểm xuất phát và hướng của từng lần thả tay. Mũi tên trong sơ đồ chỉ hướng phóng ban đầu. Chúng không phải đường bay dự đoán.

## Bốn phòng nên thử trước

| Phòng | Diện tích cũ → mới | Bệ không chốt | Cơ quan | Lượt trong video |
|---|---:|---:|---:|---|
| [30 · Storm Core](c30.mp4) | 5,77 → 8,07 m² | 4 → 10 | 15 → 19 | 16 cú. Lướt dưới vách rồi mượn gió để quay về cửa trên. |
| [37 · Switchback](c37.mp4) | 5,26 → 9,80 m² | 1 → 7 | 10 → 16 | 13 cú. Dùng lò xo kích chốt C dưới bệ. [Xem chậm hai cách bật](c37-spring.mp4). |
| [40 · Supernova](c40.mp4) | 6,84 → 11,68 m² | 3 → 9 | 16 → 24 | 23 cú. Vượt dòng ngược, lấy hơi, đợi cửa và lên giếng cuối. |
| [50 · Midnight Run](c50.mp4) | 7,58 → 18,99 m² | 4 → 20 | 17 → 32 | 23 cú. Lặn, chuyển tầng, đổi chiều và nảy qua cụm đĩa ở gần trần. |

Đơn vị diện tích đo mặt cắt 2D mà COghe di chuyển trong mô phỏng. Các video dọc 430 × 932 ghi hình từ Unity trên Mac, không thu tiếng. Cả bốn đều tắt booster. Các bản ghi điều khiển và video là những lượt riêng nên góc, số cú và thời gian có thể khác.

## Phạm vi kiểm chứng

- [Thông số từng phòng](plans.tsv). C21–30 có diện tích 3,21–8,07 m², C31–40 là 8,14–11,68 m² và C41–50 là 11,94–18,99 m². C20 lớn nhất trong nhóm C11–20 ở mốc 3,17 m². Toàn dải C30–50 tăng từ 40 lên 227 bệ không chốt và từ 192 lên 361 cơ quan. Cách đếm được mô tả trong hồ sơ thiết kế.
- [60 lượt hoàn tất](runs.tsv). Mỗi phòng C21–50 có ít nhất một lần qua với nhịp mô phỏng 30 Hz tắt nhặt booster và một lần ở 60 Hz cho phép nhặt. Mọi lượt trong bảng đều thử khởi động lại qua HUD, mở đủ ba chốt và đưa đủ 32 hạt qua cửa. Có thể nhặt booster ở 60 Hz nhưng tùy đường đi có lượt không nhặt. Số sao là kết quả thực của lượt đó. Đây không phải xác nhận đã nhặt ba sao cho từng phòng.
- Bài kiểm tra dùng thao tác kéo qua luồng nhập của game với hồ sơ thử. Không dịch chuyển hạt, sửa chốt hay bỏ kiểm tra thoát. Các bản ghi được chọn từ những lượt thành công có cùng hình học phòng. Có lượt phát lại trượt do sai lệch nhỏ khi tiếp đất, nhất là trên miệng giếng C42 và đệm C46. Các lượt thử này có ích để tìm điểm kẹt, không cho biết tỷ lệ thắng của người chơi.
- Thử đi tự do với mười lần phóng mỗi phòng, tổng cộng 300. Đã kiểm tra tạm dừng, thử lại và không còn hạt rơi ngoài bài trong các lượt này. C26 và C46 có tình huống phải thử lại dưới nước. Quét giới hạn chuyển động C41–50 cho khoảng trống tối thiểu 120 mm. Kiểm tra 32 hạt ở điểm xuất phát và trạng thái kẹt cửa bằng mô phỏng vật lý.
- Ở C30, camera từng để COghe trôi tới 3–4% chiều cao khung hình khi người chơi giữ tay ngay lúc quạt đẩy. Đã thử lại hai lượt ở tình huống đó. Chín lần camera phải dịch ở biên đều giữ đúng hai điểm chạm, hướng và biên độ. Khi COghe ở trong vùng an toàn, camera vẫn đứng yên lúc giữ tay.
- Ở C41, hai lượt chạm sát mép nhận Power, hai lượt lệch xa không nhận. Có Power và kéo hết biên độ, vận tốc phóng tăng từ 3,4 lên 5,1 m/s. Khi kiểm tra riêng vách nứt ở cùng vận tốc đâm thẳng 3 m/s, COghe cơ bản cần hai lần, sức mạnh 160 cần một lần. Power phá ngay khi va chạm hợp lệ.
- Bài kiểm tra mô hình có 22.969 kiểm tra đạt, gồm lưu và tải lại, giá vào màn, phần thưởng, chỉ số luyện tập và thử lại. Kiểm tra hình học dùng `python3 Tools/Tests/PetExpedition.py` sau khi build. Các nhóm lệnh `bash Tools/Tests/PetPlayer.sh storm`, `flux`, `tempo` cho phép thử lại với giao diện. Các lượt trong bảng dùng Unity Player trên macOS.
- Các giá trị 30 và 60 trong `runs.tsv` là nhịp mô phỏng trên Mac. Nên thử bằng tay đường tắt và đường an toàn ở C38, đường ngược dòng ở C40 và C49, rồi quay lại C50 với Power để đánh giá lợi ích thực tế của việc tập.

## Đo trên iPhone 13 Pro Max

[Báo cáo theo phòng](iPhone/review.html) · [Dữ liệu 50 phòng](iPhone/rooms.csv) · [Khung hình trên 25 ms](iPhone/slow.csv)

Ngày 24/12/2026, iOS 18.3.2, bản Release 2026122402, giới hạn 60 FPS. Phát lại thao tác kéo trên hồ sơ E4 tạm trong ba lượt C30–40, C41–50 và C01–29. Dùng thời điểm hiển thị thật của Metal. Bỏ 0,75 giây đầu từng phòng, tách kết màn và chuyển cảnh. Mỗi phòng có ít nhất một lần bật. Lượt dừng trước khi chạm cửa vẫn được tính vào hiệu năng.

| Nhóm | Cú bật | Thời gian chơi đo được | FPS | P99 | Khoảng trên 25 ms |
|---|---:|---:|---:|---:|---:|
| C01–50 | 581 | 665,96 s | 59,99 | 16,67 ms | 4 |
| C30–50 | 373 | 435,46 s | 59,99 | 16,67 ms | 3 |
| C41–50 | 180 | 223,98 s | 60,00 | 16,67 ms | 0 |

Bốn khoảng dài nhất xấp xỉ 33,34 ms, gồm hai ở C30 và một ở mỗi phòng C05, C36. Bộ ghi bỏ qua năm mốc thời gian không hợp lệ trong ba lượt. Một khoảng dài có thể bao gồm mốc bị thiếu. iOS báo nhiệt bình thường ở các mốc đầu và cuối phòng, bộ nhớ ứng dụng 328,3–374,8 MiB. Chưa đo mức hao pin hoặc độ trễ từ ngón tay đến hình ảnh.

Ở C30–50, 18/21 phòng qua cửa trong lượt đầu. [Lượt thử riêng](iPhone/retests.csv) với hướng hoặc lực bật khác đã qua C35 và C43. C37 chỉ bật được hai chốt ở cả hai lượt iPhone ban đầu. Ba lượt bổ sung không tính vào bảng FPS. [Kiểm tra riêng chốt C](C37.md) ghi lại cách sử dụng lò xo và cách quay lại khi va vào mép bệ. Bảng trên và `runs.tsv` giữ nguyên số liệu đợt đầu.

Bản chơi tay 2026122403 dùng cùng mã game và không có bộ phát thao tác hoặc bộ ghi Metal. Vào **Home → Campaign** để thử cả 50 phòng trên E4. Thoát hẳn ứng dụng sẽ đặt lại hồ sơ thử. **Settings → Return to my pet** chuyển sang hồ sơ riêng có lưu tiến độ, bắt đầu ở E0 sau khi cài sạch. **Settings → Try all 50 rooms** trở lại bản thử.
