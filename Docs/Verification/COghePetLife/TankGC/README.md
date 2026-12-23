# COghe Campaign Lab · 22/12/2026

[So sánh bể kính và hiệu năng](review.html) · [Số liệu 30 màn](metrics.csv) · [Thiết kế trợ lực](../Boosters/README.md)

## Kết quả trên iPhone 13 Pro Max

| Chỉ số | 8 màn nước trước | 8 màn nước sau | 30 màn trước | 30 màn sau |
|---|---:|---:|---:|---:|
| Thời gian chơi lấy mẫu (giây) | 91,723 | 91,739 | 230,449 | 227,448 |
| Số lần bật nhảy | 84 | 84 | 188 | 191 |
| FPS hiển thị | 59,41 | 59,99 | 59,68 | 59,98 |
| Số lượt GC trong lúc chơi | 49 | 21 | 112 | 64 |
| Khoảng hiển thị trên 25 ms | 30 | 1 | 46 | 3 |
| Khoảng hiển thị trên 33,5 ms | 20 | 0 | 21 | 0 |
| Khoảng hiển thị dài nhất (ms) | 83,34 | 33,34 | 83,34 | 33,34 |

Ở 60 FPS, 33,5 ms cho phép phân biệt một lần lỡ nhịp màn hình (~33,33 ms) với mức khựng dài hơn. C18 còn một khoảng 33,34 ms. Hai lần còn lại ở C02 và C13. C20 và C30 đều đạt 60,00 FPS sau sửa. Tách riêng các khung có cờ lặn, FPS tăng từ 59,51 lên 60,00 trong khoảng 16,5 giây mỗi lượt. Thời gian chuyển phòng trung vị giảm từ 76,27 xuống 53,70 ms.

Số GC trong màn nước giảm khoảng 57%. C17 và C29 mỗi phòng có thêm một lượt GC, cả hai vẫn giữ 60 FPS. GC là chênh lệch bộ đếm của Unity, không cho biết dung lượng cấp phát hay thời gian dừng của từng lần thu gom. Cả CPU và bộ nhớ tạm đều chịu chi phí dựng đường. Số đo bộ nhớ cao nhất tại các mốc vào và ra phòng là 364,6 MiB trước và 366,7 MiB sau. Đây là các mẫu rời rạc.

## Phạm vi sửa

- Trong bản Pet Life, khi bệ động thay đổi, hệ thống cũ dựng lại đường đi cho cách chạm để bò. Dấu vết trên Mac cho thấy chu kỳ khoảng 0,35 giây khi bệ di chuyển. C18 có khoảng 8.692 điểm, C20 khoảng 10.716 và C30 khoảng 20.937 điểm mỗi lần. Sắp xếp các danh sách lân cận phát sinh đối tượng tạm trong IL2CPP.
- Hoãn dựng đồ thị trong chế độ phóng. Khi thực sự có lệnh tìm đường, dựng từ vị trí mới nhất rồi tiếp tục theo dõi thay đổi. Giữ đồng bộ biến đổi vật lý, 32 hạt, lực, ma sát, nước và va chạm. Bộ đếm dựng đồ thị phải bằng 0 ở cuối mỗi cảnh đo. Chỉ áp dụng thay đổi trên bản sao runtime của Pet Life do Tools/build-pet-life.py tạo.
- Tái sử dụng vùng nhớ lực tích khi kéo, dùng chung các nhãn 0–150% và bỏ cập nhật chữ ẩn khi giao diện đã hiển thị lực.
- C23, C29, C30 có vách và đế bể theo WetMin, WetMax và đáy phòng. Viền trên dựa vào mực nước cao, nước dâng bên trong bể. C16–C20 dùng vách phòng làm bể, bỏ đoạn cắt nước ở mép chỉ dẫn dưới. Kính chỉ biểu diễn ranh giới nước, không thêm va chạm hay thay đổi đường nhảy.

## Cách đo và kiểm tra lại

Máy thật, iOS 18.3.2, Unity 6000.3.19f1, IL2CPP Release, Metal, 1284 × 2778, mức 60 FPS, tiết kiệm điện tắt và nhiệt độ hệ thống bình thường. Cả hai lượt đều dùng COghe E4 tạm thời, cùng kịch bản tự kéo thả, cùng trình tự C01–C30. Mỗi bản đo một lượt, không phải phép thử nóng máy dài hạn. C11, C12, C23 và C30 có cửa sổ lần lượt 21, 15, 31 và 31 giây. Các phòng khác tối đa 6 giây. Đo đoạn chơi và hiệu ứng, không dùng lượt iPhone để khẳng định đã giải hết màn.

Dùng hai mốc hiển thị Metal liên tiếp trong cùng đoạn chơi, bỏ 0,75 giây đầu phòng, đoạn kết và chuyển cảnh. Tính FPS theo tổng số khoảng chia tổng thời gian. Không cộng GC giữa hai phòng. Để tính lại từ hai tệp nén đi kèm, chạy lệnh dưới đây từ thư mục này.

```sh
python3 -B compare.py | diff -u metrics.csv -
```

Bản đo sau sửa là 2026122203. Bản chơi cài lại là 2026122204, mở cả 30 phòng bằng hồ sơ tạm. Đã kiểm tra số hiệu phiên bản, chữ ký, tệp cảnh, tiến trình đang chạy và tệp đo trên máy không đổi sau khi mở. Hai tệp lưu cũ giữ nguyên kích thước và thời gian chỉnh sửa.

## Kiểm thử trên Mac

- Unity macOS đi trọn luồng bản đồ qua 30 phòng liên tục bằng kéo và thả. Giữa các màn, bộ thử mô phỏng điều kiện chăm sóc và luyện tập. Mỗi màn phải đưa đủ 32 hạt tới đích. C02 có ba khe hẹp và không có công tắc. Bài thử riêng đòi công tắc trả về `invalid glass room` cho C02 ở cả hai bản. Luồng bản đồ thực tế đã vượt C02 sau 5 lần phóng.
- 29 phòng có công tắc qua bài thử riêng ở cả 30 và 60 bước hiển thị giả lập mỗi giây. C16–C20, C23, C29 và C30 qua các lượt nhảy lệch đường. Đã kiểm chứng bệ di động, khôi phục C20, nước dâng, ngạt, cá, lực nổi, oxy, khiên, laser, các đường phụ, lưu và quay về mốc. Các bài thử điều khiển cũng chặn việc dựng đồ thị đi bộ trong phòng kéo thả.
- Chụp C16, C23, C29, C30 trước và sau ở 430 × 932. Cùng số lần bật và số bệ kích hoạt. Chụp thêm C29 ở 768 × 1024. Ảnh lấy từ Unity macOS, số liệu Metal lấy trên iPhone.
- Khi kiểm tra bổ sung khối đẩy C10, Unity chạy không cửa sổ dùng khung 640 × 480 dù đã yêu cầu màn dọc. Kịch bản đặc biệt này thất bại trên cả hai bản. Chạy lại có đồ họa 430 × 932 và 768 × 1024 theo cấu hình của dự án, cả hai bản đều đưa đủ 32 hạt qua khối. Ở 430 × 932 bản sau cần 17 lần phóng thay vì 15. Ở 768 × 1024 cả hai cần 15. Không dùng kết quả này để khẳng định quỹ đạo giống nhau tuyệt đối.
- PetCampaign đạt 13.364 kiểm tra, PetGlassIntro đạt 9.258 kiểm tra. LifeBoostRoutes kiểm tra vị trí trợ lực cả 30 phòng và 8 đoạn tiếp cận đã ghi lại.

Có thể chạy lại trên bản macOS sau khi dựng bằng `python3 Tools/build-pet-life.py`. Các bộ kiểm thử tương ứng nằm ở `Tools/Tests/PetPlayer.sh` với các đối số `campaign`, `tanks`, `foundry`, `reef`, `boosters`, `crates`. Dùng `Tools/Tests/LifeBoostRoutes.sh Artifacts/PetLifeRuns/campaign-slime.log` sau phần campaign.
