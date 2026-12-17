# Evolution Lab trên iPhone · 17/12/2026

Bản COghe thử nghiệm 0.1.0 (2026121704) · iPhone 13 Pro Max · iOS 18.3.2 · Unity 6000.3.19f1 · Xcode 26.6 · Release IL2CPP, Metal. [Dấu vân tay mã nguồn](source.sha256) và [hai tệp thực thi](ios.sha256). Bản này dùng hồ sơ tạm trong phòng xem. Tệp tiến độ được so khớp trước và sau cài đặt.

## Kết quả

[Bảng 120 mẫu](review.html) · [Số liệu tóm tắt](metrics.md) · [Dữ liệu Metal và Unity](atlas-20261217-142904.csv.gz) · [Chi tiết từng cảnh](metrics.json)

Lượt đo gần 4 phút 38 giây cho đủ 12 dòng × E0–E9 và 12 lần chạm gọi thành công. Cả hai tệp tiến độ vẫn khớp từng byte sau bài đo. Trong 241,85 giây quan sát và thao tác, tốc độ trung bình đạt 59,996 FPS. Cả 120 mốc nhiệt đều bình thường, bộ nhớ cao nhất lấy mẫu được là 312,4 MiB. Không bật chế độ giảm tải hay tiết kiệm pin. Bộ ghi nhận 16.675 mốc hiển thị, loại hai lần báo của Metal thiếu thời gian hợp lệ.

* **E9** đạt 59,996 FPS trong 111,64 giây. p95 và p99 đều 16,67 ms. Một trong 6.698 khoảng hiển thị dài hơn 25 ms, không có khoảng nào vượt 33,3 ms. Lần chậm nhất là 29,17 ms ở Leviathan sau cú chạm. Không ghi nhận thu gom bộ nhớ khi xem E9.
* **Khởi động** có một khoảng 66,67 ms ở giây 0,81. Tất cả các lần chuyển mẫu sau đó đều dưới 25 ms. Dữ liệu này chưa đủ để kết luận nguyên nhân của một lần khựng riêng lẻ.

## Thử bằng tay

Mở COghe → **12 forms**, dùng hai mũi tên cạnh tên để đổi dòng. Chạm hoặc kéo hàng số 0–9 để chọn kỳ. Bốn phím dưới cùng chuyển nhanh giữa E0, E2, E5 và E9. Vuốt trên cơ thể để xoay, chạm vào giữa để gọi pet. **100 pets** cho phép kéo bảng tên để lướt các cá thể. **Compare** so sánh hai lịch sử nuôi. Mở từ biểu tượng không tự chạy bài đo.

## Đo lại

1. Từ gốc kho mã, xuất Xcode bằng `python3 Tools/build-pet-life.py --ios --evolution-lab --phone-bench`. Ký Release, dùng đúng bundle ID của bản thử, cài lên máy và mở khoá.
2. Chạy `PET_PHONE_APP=com.gravityboxlab.venom.slimetrial bash Tools/Tests/PetPhone.sh "$DEVICE" atlas Artifacts/PetLifePhoneAtlas`. Giữ nguyên ứng dụng ở tiền cảnh và không chạm máy trong gần 5 phút. Bản đo tự trả điều khiển khi kết thúc.
3. Mở `review.html` trong thư mục cùng tên với tệp CSV vừa lấy về. Có thể chạy lại phần phân tích bằng `python3 -B Tools/Tests/PetAtlasPhoneReport.py "$TRACE" "$OUT"` với đường dẫn CSV hoặc CSV nén gzip và thư mục kết quả. Script kiểm tra đủ các cảnh và loại bản ghi bị ngắt.

Trong mỗi dòng, xem E0–E8 khoảng 1,2 giây mỗi kỳ. E9 đứng yên 3 giây, xoay hai phía trong 3,6 giây rồi chạm và quan sát phản ứng thêm khoảng 2,7 giây. Đầu vào mô phỏng đi qua bộ điều khiển của phòng xem. Bản đo chỉ đánh dấu hoàn thành khi nhận đủ 12 lần chào.

Đếm khoảng giữa các lần Metal trình bày hình thực tế bằng `CAMetalDrawable.presentedTime`. Mục tiêu 60 FPS, p95 ≤ 20 ms. Đọc thêm p99, thời gian dài nhất và số khoảng trên 25, 33,3 và 50 ms để phát hiện giật ngắn. Tách khởi động, chuyển mẫu và ổn định khỏi thời gian quan sát. Số liệu giới hạn trong phòng xem, chưa bao gồm độ trễ màn cảm ứng, hoạt cảnh phá trứng, luyện tập hay sức bền nhiệt sau 20 phút.
