# COghe · Thử tiến hóa trong Unity

[So sánh hình dáng](review.html) · [Bốn cá thể nuôi như nhau](same.png) · [Các hướng tập](overview.png) · [Cách dựng lại](../../../Studies/AbyssPlay/README.md#thử-tiến-hóa-e0e9)

Ngày 16/12/2026 · macOS · Unity 6000.3.19f1 · Apple M5, Metal · nhánh `codex/coghe-pet-life`, nền `32cbe42c` cùng mã thử đang làm.

**Kết luận.** Có thể tạo nhiều hình dáng khi người chơi cùng chọn một hướng tập. Một số cặp chỉ lệch vài điểm ảnh. Mắt, miệng và dáng đứng chung vẫn khiến các biến thể trông có họ hàng. Không dùng số lượng mã nở để cam kết bao nhiêu thú phân biệt được bằng mắt.

## Tự kiểm tra trên Mac

1. Mở **COghe - Abyss Evolution**. Giữ E9 và Agility + Creativity. Dùng B hoặc N để đổi mã nở, kéo ngang để xoay. Quan sát tỷ lệ đầu, thân, sừng, vây và đuôi.
2. Giữ mã nở. Bấm F hoặc Shift + F để đổi cách tập, C để đổi thói quen. Dùng phím trái, phải xem các mốc E0–E9. Chọn Changing focus để xem cùng một con lần lượt tập Linh hoạt, Sáng tạo, Sức mạnh và Sức bền.
3. Từ E1, chạm tên một chỉ số để cộng 10 lượt thắng vào kỳ đang xem. Kiểm tra các kỳ sau. Đổi lịch tập bằng F sẽ xóa các lượt cộng tay.
4. Chọn **Play with COghe** hoặc Space. Thử phím 1, 2, 3 lần lượt cho S1, S5, S6. Kéo rồi buông, X để kiểm tra 32 hạt, Space về phòng thử.

Bản thử lưu riêng mã gốc và lựa chọn trên máy, cho duyệt một triệu số thứ tự. Mỗi máy khởi tạo mã gốc riêng. P01–P10 trên trang ảnh dùng mã gốc cố định để tái hiện bài đo. Phòng thử mô phỏng lịch sử nuôi, chưa đọc tiến trình chăm sóc thực, chưa thu phí tiến hóa hay ghi lượt thắng Slime vào hồ sơ pet. Không sửa dữ liệu game phát hành.

## Cách sinh dáng

[Lineage](../../../Studies/AbyssPlay/Assets/Lineage.cs) giữ đặc điểm lúc nở và ghi nhớ họ trước mỗi lần biến đổi. Tỷ lệ điểm của từng môn trong kỳ mới đóng góp 65%, tỷ lệ tích lũy đóng góp 35%. Bốn môn tạo bốn hướng chính, sáu cặp lai và một hướng cân bằng. [Lịch mẫu](../../../Studies/AbyssPlay/Assets/StudyHistory.cs) cấp bốn điểm cho môn tập và một điểm phụ. Bốn kiểu chăm mô phỏng nghỉ ngơi, bắt bóng, ăn và tắm. Đổi lịch khi giữ cùng mã nở cho phép quan sát riêng tác động của người nuôi.

[BodyPlan](../../../Studies/AbyssPlay/Assets/BodyPlan.cs) chuyển kết quả thành tỷ lệ cơ thể, hình học và sắc tố. 32 hạt vật lý dùng chung cho mọi mốc. Có thêm 0, 16 hoặc 32 điểm trang trí theo nhóm E0–2, E3–5 và E6–9. Khi chuyển động, lớp hiển thị dần theo hạt thật. Sau khi bám và đủ khoảng trống thì trở lại đúng dáng đã chọn.

## Kết quả

| Phép thử | Quan sát |
| --- | --- |
| [Công thức C#](../../../Tools/Tests/AbyssLineage.cs) | Đạt các ca biên, số lớn, 480 hồ sơ và kiểm tra lặp lại. Cùng lịch E4 trên 10.000 mã nở có 400 bộ đặc trưng thô, 9.995 bộ khi tính thêm độ xòe, lệch và cong. |
| [Mẫu theo kỳ](population.json) | 100 con E0 và 100 mã × 11 hướng × 9 kỳ. 10.000 lần dựng, 0 thân rời ở tư thế nghỉ, 0 ảnh chạm biên. 43/544.500 cặp có bóng gần trùng. Trong đó 2/49.500 cặp cùng mã nở khác hướng tập, cả hai ở E1. |
| [Cùng lịch E9](peers.json) | 10.000 mã nở cùng Agility + Creativity, Sun & toss. 10.000 bộ bóng hai góc khác nhau sau chuẩn hóa. 15/495.000 cặp được so có bóng gần trùng, 0 thân rời và 0 ảnh chạm biên. |
| [Ảnh chi tiết](detail.json) | 254 lần dựng liền thân, 595 ảnh. So 110 con E3 và 110 con E9 trong từng mốc, 0/11.990 cặp vượt ngưỡng. |
| [Chơi qua Slime](results.txt) | 13 hồ sơ × 3 bài, 39/39 qua với 32 hạt. 8.841 lần đối chiếu trước và sau cập nhật đồ họa, không phát hiện thay đổi vị trí hay vận tốc. Hai lần kiểm tra giao diện 720 × 1280 và 720 × 1612 đều đạt. |

[Bộ đo](../../../Tools/abyss-population.py) chụp bóng trắng của hình học thật trên nền đen từ chính diện và góc 43°, không tính màu hoặc quầng sáng. Căn giữa vùng có hình, giữ tỷ lệ, đưa về 96 × 96 và thử dịch tối đa 2 điểm mỗi trục. Đánh dấu khi diện tích giao chia cho diện tích hợp vượt 93% **ở cả hai góc**. Kết quả trên ảnh chưa chuẩn hóa kích thước nằm ở trường `nativeFlagged`. Bài đầu so theo từng kỳ, giữ nguyên hướng tập hoặc mã nở. Bài E9 kiểm tra trùng khít trên toàn bộ 10.000 bộ bóng, còn độ gần nhau được đo trong 100 nhóm rời nhau, mỗi nhóm 100 mã liên tiếp. Hai bộ thử có một phần mẫu chung.

Ở lượt đầu, 45/10.000 mẫu có bề mặt bị tách và 429 cặp vượt ngưỡng. Đã nối chân với đế rộng, chỉnh chân sừng và tăng biến thiên tư thế. Lượt trung gian còn 38 cặp. Sau khi giảm số đoạn hình học, bản đóng gói có 43 cặp, gồm 29 cặp ở E0–E2. Mẫu F00-N00 xuống từ 41.712 còn 31.120 tam giác ở E9 và từ 33.840 còn 25.360 ở E3.

**Giới hạn.** Cần kiểm tra nhận diện bằng mắt ở kích thước chơi thực tế. Các con có thể trông rất giống nhau dù khác bóng. Các số 30/60 trong nhật ký là nhịp mô phỏng của bài thử. Chưa đo FPS, nhiệt và tải GPU trên điện thoại. Mono ghi cảnh báo kết thúc luồng khi đóng một số tiến trình đo tự động. Các lần đo đã ghi kết quả đầy đủ, không có ngoại lệ C# trong nhật ký cuối.

Bản đóng gói [COghe-Abyss-Evolution-macOS.zip](../../../Builds/COghePetLife/COghe-Abyss-Evolution-macOS.zip) có SHA-256 `2de2fead74748bbd4092af0c8c24a5be1821901e55b8ad9cf92afb58c4455747`.
