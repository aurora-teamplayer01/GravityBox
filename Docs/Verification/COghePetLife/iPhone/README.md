# COghe Lab trên iPhone 13 Pro Max

[Biểu đồ thời gian khung hình](review.html) · [Số đo từng cảnh](metrics.md) · [Hoạt ảnh trên macOS](../Lab/Growth.mp4)

## Kết quả

**E9 đạt 59,99 FPS trong 109,51 giây.** Trong 6.569 khoảng hiển thị, chỉ một khoảng vượt 25 ms. Mốc này dài 33,34 ms, rơi vào giây 2,95 khi phát lại cảnh phá vỏ ở nhánh sức bền. Lần biến đổi E8 → E9 có ghi tiến độ và 54 giây tương tác ở E9 giữ 60 FPS. Game vẫn dùng cấu hình hình ảnh bình thường và mục tiêu 60 FPS trong cả hai lượt.

| Cấp | FPS | p95 (ms) | Chậm nhất (ms) | Khung trên 25 ms |
|---|---:|---:|---:|---:|
| E0 | 59,45 | 16,67 | 66,67 | 1 / 327 |
| E1 | 59,59 | 16,67 | 83,34 | 2 / 733 |
| E2–E8 | 60,00 | 16,67 | 20,83 | 0 / 5.166 |
| E9 | 59,99 | 16,67 | 33,34 | 1 / 6.569 |

Tổng cộng 12.795 khoảng hiển thị trong 213,41 giây có tính điểm. E0 chỉ gồm lúc ở nhà. E1–E8 gồm lúc biến đổi và ở nhà. E9 có thêm bốn chuỗi phát lại và năm chuỗi tương tác. Các nhóm có thời lượng khác nhau. Tham khảo [kết quả theo từng cấp](summary.txt).

Hai khung trên 50 ms xảy ra khi ở nhà lần đầu ở E0 và khoảng 1,21 giây sau khi bắt đầu E1. Thêm một khoảng 33,34 ms ở đầu E1. Không có lần tăng số lượt GC ngay tại hai đỉnh dài nhất. Chưa đủ dữ liệu để quy nguyên nhân cho một hệ thống cụ thể. Nếu tối ưu tiếp, nên đo riêng quá trình khởi tạo tài nguyên đầu lượt và lần chạy đầu hiệu ứng trứng.

Các lần lấy mẫu nhiệt đều ở mức bình thường, chế độ tiết kiệm pin tắt. Bộ nhớ cao nhất trong các lần lấy mẫu là 324,2 MiB. Màn hình đo ở 1284 × 2778. Mục tiêu p95 đạt cho cả 32 cảnh. Lượt đầu có một callback Metal không có mốc hiển thị hợp lệ. Lượt hai có hai mốc trùng trong lúc khởi động. Bảng dùng các mốc hiển thị hợp lệ, duy nhất, sắp theo thời gian.

## Điều kiện đo

- Ngày 16/12/2026, iPhone 13 Pro Max, iOS 18.3.2. Máy nối cáp USB với Mac. Màn hình dọc có kích thước gốc 1284 × 2778. Bản Release dùng Metal, IL2CPP, Unity 6000.3.19f1 và Xcode 26.6.
- Nhánh `codex/coghe-pet-life`, nền Git `32cbe42c` kèm mã Pet Life đang sửa trong thư mục làm việc. [Mã băm nguồn](source.sha256) và [mã băm Mach-O](ios.sha256) xác định bản đo. Ứng dụng thử dùng lại mã gói Abyss Evolution trên máy này, `com.gravityboxlab.venom.slimetrial`. Các lượt chạy tự động chỉ thao tác với hồ sơ riêng trong thư mục tạm.
- Mục tiêu 60 FPS với p95 tối đa 20 ms theo [kế hoạch kiểm tra](../../../../PLANS/pet-life/CHECKS.md). Bật âm thanh, dùng bước thời gian thực và cơ chế giảm tải sẵn có. Thu dấu thời gian `MTLDrawable.presentedTime` và thời gian từ `CACurrentMediaTime()`. Lưu bộ đệm xuống tệp sau khi hết lượt. Mở game từ biểu tượng sẽ vào chế độ chơi bình thường.
- Lượt A dùng cá thể thiên về sức bền. Đo lúc ở phòng quan sát, tất cả chín cảnh tiến hoá và một chuỗi tương tác ở E9. Hồ sơ thử được cấp đủ tài nguyên và gọi hàm tiến hoá thật, bao gồm ghi dữ liệu. Lượt B dùng bốn cá thể E9 theo bốn môn. Mỗi lượt gồm nghỉ, chạm và vuốt, sau đó phát lại hoạt cảnh từ dữ liệu album.
- Mỗi khoảng hiển thị được tính cho cảnh ở thời điểm kết thúc khoảng đó. Biên cảnh có thể lệch vài khung giữa luồng game và màn hình. Chỉ tính các đoạn ghi rõ tên trong bảng. Loại thời gian mở app, ổn định và đổi hồ sơ. Cảnh tiến hoá bao gồm thời gian lưu và bắt đầu hiệu ứng. Cột Paint đo thời gian chạy hàm cập nhật hình ảnh của game, không đại diện toàn bộ chi phí CPU hay GPU.
- Đây là phép thử ngắn cho hình thái, hoạt ảnh và tương tác trong phòng. Thao tác do chương trình mô phỏng sau bước nhận input. Chưa đo độ trễ chạm vật lý, toàn bộ sân tập, tiêu hao pin hoặc độ ổn định sau 20 phút liên tục.

## Cách chạy lại

Từ gốc repo, chạy `python3 Tools/build-pet-life.py --ios --phone-bench`. Ký và cài dự án Unity-iPhone tại `Builds/COghePetLife/COghe-iOS` với hồ sơ dành riêng cho thử nghiệm. Bản mặc định dùng `house.suri.coghe.petlife`. Đặt `PET_PHONE_APP` theo mã ứng dụng đã cài nếu dùng ô thử cũ. Không trỏ đến bản phát hành.

```sh
bash Tools/Tests/PetPhone.sh "$DEVICE" full
bash Tools/Tests/PetPhone.sh "$DEVICE" apex
python3 Tools/Tests/PetPhoneReport.py Artifacts/PetLifePhoneRun/full-*.csv Artifacts/PetLifePhoneRun/apex-*.csv
```

Mỗi lượt ghi một CSV. Lượt bị gián đoạn không được dùng. Trong tệp, F là mốc game, P là mốc hiển thị, T là trạng thái nhiệt và chế độ tiết kiệm pin khi bắt đầu giai đoạn. Mức nhiệt 0 là bình thường, 1 là ấm, 2 là cao, 3 là nghiêm trọng. Bộ nhớ lấy mẫu theo `phys_footprint` lúc đổi mốc, không phải đỉnh liên tục.

[Dữ liệu lượt A](full-20261216-203516.csv.gz) · [Dữ liệu lượt B](apex-20261216-203748.csv.gz)
