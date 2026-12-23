# Magnet Lab · Kiểm thử Campaign 31–40

**10/10 phòng qua được khi tắt toàn bộ vật phẩm trợ lực.** Một lượt riêng cho từng phòng xác nhận lấy đủ ba sao. Ở cả hai lượt, cửa phải mở theo đúng thứ tự chốt và đủ 32 hạt phải ra khỏi phòng.

[Xem ảnh Unity và phát lại đường bay](review.html) · [Thiết kế từng phòng](../../LevelDesign/COghe/PetMagnet/README.md) · [110 kết quả kiểm thử](tests.csv) · [446 cú bật khi tắt trợ lực](launches.csv)

## Kết quả theo phòng

Cột “Tắt trợ lực” và “Ba sao” đếm số lần bật từ khi chơi lại đến khi ra khỏi cửa. Một cú bật cuối đưa COghe qua cửa. Ở C35, COghe cần hai cú để lọt qua cửa ở sàn. Các con số là kết quả của đường thử tự động. Người chơi có thể tìm ra đường khác.

| Phòng | Chốt | Tắt trợ lực | Ba sao | Khe hở lỗ thoát (mm) | Checkpoint | Thử thêm |
|---|---:|---:|---:|---:|---|---|
| [C31](review.html#C31) | 39 | 40 | 40 | 260.5 | M29 | Đường chính |
| [C32](review.html#C32) | 40 | 41 | 41 | 324.5 | M30 | Đường chính |
| [C33](review.html#C33) | 41 | 42 | 42 | 226.5 | M31 | Đường chính |
| [C34](review.html#C34) | 42 | 43 | 43 | 324.5 | M32 | Đường chính |
| [C35](review.html#C35) | 43 | 45 | 45 | 149.0 | M33 | hai nhánh |
| [C36](review.html#C36) | 44 | 45 | 45 | 229.5 | M33 | 646 mm |
| [C37](review.html#C37) | 45 | 46 | 46 | 151.5 | M34 | 687 mm |
| [C38](review.html#C38) | 46 | 47 | 47 | 152.5 | M36 | Đường chính |
| [C39](review.html#C39) | 47 | 48 | 48 | 324.5 | M34 | 725 mm, hai nhánh |
| [C40](review.html#C40) | 48 | 49 | 49 | 324.5 | M36 | 765 mm, hai nhánh |

Cột khe hở ghi khoảng cách nhỏ nhất theo trục giữa khung lỗ thoát và vùng bao của các bệ, kể cả quãng bệ di chuyển và bệ trên nhánh phụ. Với phòng có nước, số mm ở cột cuối là mực nước đã chờ dâng tới trước khi vượt bể. C39 và C40 đều qua được cả hai nhánh khi nước cao và tắt trợ lực.

**Chuyển chương đã qua kiểm tra.** Một lượt độc lập đã vào lần lượt C01–C40 từ bản đồ trống, thắng cả 40 phòng qua điều khiển kéo thả và nhận `PET_CAMPAIGN_PASS 40`. Lượt này mô phỏng chăm sóc và tập luyện giữa các phòng, không đánh dấu sẵn chiến thắng để mở phòng sau. [Đối chiếu trước và sau từng phòng](progression.csv) cho thấy chương 4 cộng 29.793 XP và 30 Drops trong lượt đạt đủ ba sao. Mỗi phòng trừ 6 năng lượng. Riêng C31–C40 có 446 cú bật. [Dữ liệu phát lại](routes.js) ghi vị trí tâm của 32 hạt khoảng 20 lần mỗi giây trong lượt liên tục. Bệ và mực nước trên sơ đồ phát lại ở vị trí ban đầu.

## Phạm vi chạy

Bản PM1 ngày 22/12/2026. Unity 6000.3.19f1, macOS 26.5.1, Apple M5. Chạy bằng bản macOS với dữ liệu thử tách biệt. Các ca vật lý chạy với bước mô phỏng 30 hoặc 60 Hz. Lượt có hình chạy Metal 430 × 932. Ảnh trong trang xem lấy trực tiếp từ lúc ngắm, trước khi thả.

- **70 lượt chính** gồm bảy lượt mỗi phòng. Thử bỏ trợ lực, lấy ba sao, bắn lệch tìm điểm mắc, kiểm tra tác dụng booster, giữ nút gọi về 2 giây rồi qua cửa, tải lại checkpoint và chụp từng đoạn khi ngắm. Mỗi lượt có điều kiện riêng. Lượt bắn lệch kiểm tra khả năng điều khiển sau khi lạc đường, không dùng làm bằng chứng thắng.
- **10 lượt bổ sung** gồm bốn phòng nước dâng và sáu lượt trên nhánh phụ C35, C39, C40. Mỗi nhánh phụ thử cả ba sao và tắt trợ lực.
- **3 lượt quảng cáo demo** gồm lựa chọn Khiên C31, Oxy C40 và hành trình từ đầu trò chơi. Hai bệ thử hiện lời mời sau 91 khung mô phỏng ở 30 Hz. Video chỉ chạy khi người chơi chọn xem. Không gọi mạng quảng cáo thật.
- **27 lượt hồi quy** gồm C08–C29 tắt trợ lực trên bản trước tinh chỉnh camera riêng của chương 4, C30 tắt trợ lực và ba sao, cùng ba ca gọi về, khiên và oxy tại C11, C12 và C16.
- **Mô hình dữ liệu** đã qua 14.091 kiểm tra Campaign và 177 kiểm tra quy tắc quảng cáo demo. Mốc C40 ngày 21, E9 ngày 65 và E10 ngày 90 dựa trên mô phỏng hai lượt Campaign và hai lượt luyện tập mỗi ngày. Đây là dự báo cân bằng.

## Những chỗ đã sửa trong lúc thử

- C39 có cú bật ở đường dưới chạm bệ trên. Đã tách hai tầng, chỉnh điểm nhập đường chung và thêm kiểm tra khoảng trống 300 mm khi dựng nhánh. C40 đã chỉnh bệ M25.
- Các cú bật xa ở C39–C40 dễ đưa đích ra mép màn khi ngắm. Camera chương 4 mở rộng khung và giữ ổn định khi kéo. Qua kiểm tra lại ở cả mười phòng.
- Hướng dẫn ngắm và thân hạt dùng cùng hàm lực từ. Bật toàn lực với booster tăng vận tốc đầu từ 3,4 lên 5,1 m/s. Người chơi vẫn dùng được khoảng lực cũ.

## Chạy lại

Từ thư mục gốc, chạy từng lệnh sau. Bộ `magnets` tập trung vào chương mới, bộ `campaign` kiểm tra chuyển phòng liên tục. Bảng CSV còn có các lượt chụp riêng và hồi quy nêu trên.

```sh
python3 Tools/build-pet-life.py
bash Tools/Tests/PetCampaign.sh
bash Tools/Tests/PetPlayer.sh magnets
bash Tools/Tests/PetPlayer.sh campaign
```

## Đo trên iPhone đêm 22–23/12/2026

[Xem báo cáo iPhone](iPhone/review.html) · [Khung hình từng phòng](iPhone/rooms.csv) · [Chuyển phòng](iPhone/transitions.csv) · [Số chốt và lượt thắng](iPhone/runs.csv)

iPhone 13 Pro Max, iOS 18.3.2, Unity 6000.3.19f1, Release, Metal 1284 × 2778, mục tiêu 60 FPS. Hồ sơ thử E4 dùng thân 32 hạt. Bản 2026122216 đo thời điểm hiển thị thực tế qua `MTLDrawable.presentedTime`. Bản 2026122217 dành cho chơi tay, giữ chế độ mở 40 phòng và loại mã ghi đo. Cả hai dùng cùng mã gameplay.

| Phạm vi | Giây đo | FPS | P95 (ms) | P99 (ms) | Dài nhất (ms) | Trên 25 ms | GC |
|---|---:|---:|---:|---:|---:|---:|---:|
| C31–40 | 466,781 | 59,99 | 16,67 | 16,67 | 33,34 | 1 | 83 |
| C01–30 | 227,365 | 59,99 | 16,67 | 16,67 | 33,34 | 1 | 64 |
| Tất cả | 694,146 | 59,99 | 16,67 | 16,67 | 33,34 | 2 | 147 |

- Tự chơi qua 10/10 phòng chương 4, hai lượt C31–35 và C36–40. Lượt thứ ba đo 30 phòng trước theo đoạn đại diện, tối đa 6 giây với đa số phòng và 15–31 giây cho C11, C12, C23, C30. Loại 0,75 giây khởi động, phần kết và chuyển phòng khỏi bảng.
- Trong 21,051 giây có mức oxy dưới 99% ở chương 4, FPS là 60,0, P99 là 16,67 ms. Trạng thái có thể bao gồm lúc hồi hơi.
- Đo chuyển phòng riêng trong mỗi lượt. Khoảng hiển thị dài nhất là 33,34 ms ở C31 → C32. Thời gian này thuộc bản chạy tự động chuyển ngay sang phòng tiếp.
- Chưa đo riêng thời gian CPU và GPU, chưa thử Android hay lặp nhiều đường giải trên iPhone. Cần chơi tay để đánh giá độ dễ đọc của hai cực và cảm giác đổi hướng dưới nước.
