# COghe · Đèn vực sâu · E7–E9

[Chọn một trong 11 họ](review.html) · [Hướng dẫn build và đo](../../../Studies/AbyssPlay/README.md) · [Ngân sách hình ảnh và kiểm thử](../../../PLANS/pet-life/CHECKS.md)

Bản thử độc lập ngày 16/12/2026 trên nhánh Pet Life. Không sửa game đang phát hành. Hình được chụp trong Unity Player macOS. Hàng trên là E9 cũ, hàng dưới là cấu hình mobile mới. Từ trái sang phải lần lượt là Sức mạnh, Linh hoạt, Sáng tạo, Sức bền. Mã nở, chăm sóc, lịch tập, thời điểm và góc chụp giữ cố định theo cột.

![So sánh bốn họ](E9.png)

## Hạt tạo chuyển động

| Cấp | Lõi | Điểm phụ | Tổng lúc nghỉ | Hình thể |
|---|---:|---:|---:|---|
| E0–E2 | 32 | 0 | 32 | Râu non theo đầu |
| E3–E5 | 32 | 16 | 48 | Bốn chuỗi vây và râu |
| E6 | 32 | 32 | 64 | Tám chuỗi |
| E7 | 32 | 40 | 72 | Cặp chi chủ đạo |
| E8 | 32 | 48 | 80 | Thêm một cặp tạo đường cong thứ hai |
| E9 | 32 | 64 | 96 | Hoàn tất bốn cặp chi trưởng thành |

Tám chi mới của E9 có tối đa 32 điểm động, mỗi chi có bốn điểm và một gốc neo. Mỗi điểm có vận tốc, độ trễ và ràng buộc khoảng cách tới điểm liền kề. Hình dáng gốc lấy từ 11 bộ đường cong, bề rộng và độ vươn phụ thuộc lịch tập và mã nở. Lưới vẽ dùng chung tối đa 832 đỉnh, 1.536 tam giác, một material và một renderer cho các chi mới. Không thêm vật thể va chạm. Đếm hạt không bao gồm gốc neo, đỉnh hay các mẫu nội suy để dựng da.

Khi kéo, các chi thu lại theo khoảng trống trên đầu và hai bên. Khi ở dạng lỏng hoàn toàn, phần chi ngừng cập nhật và ẩn. Lõi Slime giữ nguyên tick 120 Hz và đủ 32 hạt phải ra ngoài mới thắng. Khi bám lại, hình khối được dựng theo vị trí nghỉ mới.

## Cấu hình điện thoại

- Ảnh Lab tối đa 640 × 640. Khi Lab che kín phòng tập, camera chính không vẽ vật thể trong phòng. Tắt hai lớp giao diện của phòng và camera Close-up, trả lại khi ra sân. Mặc định thu Close-up trên điện thoại.
- Cùng hình thái ở các cấu hình. Bớt vòng tiết diện vây và giảm mật độ lấy mẫu thân ở trạng thái nghỉ. Bước lưới nghỉ trên điện thoại là 0,074 hoặc 0,081 theo mức tải, trở về 0,060 khi trượt qua khe. Phép kiểm liên thông từng tam giác vẫn chạy khi kiểm thử ảnh và màn chơi.
- Mục tiêu 60 FPS. Khi quá 5% khung vượt 20 ms trong hai cửa sổ liên tiếp, mỗi cửa sổ tối thiểu 120 khung, chuyển sang lưới tiết kiệm. Nếu kéo dài thêm ba cửa sổ, nhắm 30 FPS cho phần còn lại của phiên. Nếu phục hồi trước khi xuống 30, sau 12 cửa sổ ổn định thì trở lại lưới thường. Chỉ đổi cấu hình khi nghỉ. Không thay đổi lực hay điều kiện thắng.
- Phép đo khung hình tắt chụp ảnh và dùng đồng hồ thực. Chạy cùng mã nở 3, mỗi đoạn bỏ 90 khung đầu và lấy 300 khung tiếp. Số đo gồm thay đổi tổng thể cả hình, camera và chất lượng. So sánh riêng chi phí của hạt cần thí nghiệm khác.

## Đa dạng và chơi thử

Bản đầu có 56 trong 20.000 ảnh bóng chạm mép. Vây dài của hai họ thân lệch nay uốn về trục giữa. Bản mai giáp dày tiếp theo làm nhiều cá thể cùng họ giống nhau. Đã cho mỗi cặp phiến nhận góc mở, chiều dài và bề rộng riêng theo các đặc điểm thừa hưởng. Ví dụ tám cá thể Bastion có cùng cách chăm và cùng lịch tập dưới đây.

![Tám biến thể Bastion](Bastion.png)

Chạy trên Mac với cấu hình điện thoại, mức 30/60 trong kiểm thử màn chơi là thời gian mô phỏng ép cố định. Ở lượt đầu, một cú kéo E8 ở S5 dừng trên bậc sát cửa, nằm ngoài vùng thử kéo lại. Đã cập nhật riêng PlayProof để lấy tâm thực, ngắm vào cửa và cho phép kéo lại từ mép bậc. Bài thử vẫn thất bại nếu hết giờ, âm thầm dịch chuyển vật lý hay thoát thiếu hạt. Không thay đổi bản đồ. Trường hợp thử lại đã qua, không khẳng định tất cả quỹ đạo của người chơi đều sẽ thắng.

### Kết quả trên Mac

- [Kiểm thử 10.000 mẫu](population.json) phân tầng E0–E9, lưới tiết kiệm. Mỗi mẫu chụp mặt trước và góc 43° ở 96 px. Không thấy da tách thành nhiều thành phần hoặc ảnh chạm biên ở tư thế chụp. Kiểm tra liên thông áp dụng cho phần da thể tích, phần phụ là lưới riêng.
- Trong 59.950 cặp so ở E9 có 32 cặp vượt ngưỡng IoU 0,93 ở cả hai góc sau căn chỉnh. Ở lần thử giáp rộng trước khi đưa biến thiên mã nở vào từng phiến có 1.621 cặp. Riêng Bastion giảm từ 1.594 xuống 5 trên 4.950 cặp. Kết quả không bảo đảm mọi cá thể nhìn đều khác nhau.
- [110 ảnh E9 khác mã và lịch luyện](families.json). Đối chiếu họ bằng bóng gần nhất ở mã nở khác đúng 110/110 trên E9, 108/110 trên E3 ở bộ thử. Đây là chỉ báo hình học, không thay thế việc đo người chơi nhận ra chỉ số nào.
- [21 lượt chơi](gameplay.txt), 7 cấu hình × 3 phòng S1, S5, S6, đều thắng và thoát 32/32. Bộ kiểm phát hiện 0 lần phần hiển thị làm đổi vị trí hoặc vận tốc hạt. Lượt mới nhất của Bastion chạy riêng ở cả 30 và 60. Các họ khác dùng lượt đã qua ngay trước lần thay riêng phiến mai Bastion.
- [Thống kê lưới](counts.json) trên 110 mẫu E9. Tam giác riêng của pet giảm từ trung vị 31.742 xuống 20.672 và tối đa 47.220 xuống 30.836. Khung kiểm Lab → S1 → Lab cũng đạt cả 11 điểm kiểm tra camera.
- [Đối chứng](mac-before.txt) và [cấu hình điện thoại trên Mac](mac-mobile.txt) chạy Apple M5 ở 720 × 1280. Trung vị thời gian cập nhật tạo hình và giao diện Bastion E9 trong Lab từ 6,312 xuống 4,309 ms. Sáu đoạn mới đạt 59,60–59,80 FPS, p95 từng đoạn 16,993–17,433 ms. Đây là cấu hình hiển thị mobile trên máy tính. Không suy FPS điện thoại từ kết quả này.

[SHA-256 gói Mac và APK](sha256.txt)

[10 ca kiểm tra tự hạ tải](frame-policy.txt) chạy bằng `python3 Tools/Tests/abyss-frame-budget.py` với các khoảng thời gian giả lập, bao gồm lúc kéo, chờ máy hồi phục và lúc ứng dụng mất tiêu điểm. Đây là kiểm tra logic điều chỉnh chất lượng.
