# COghe · Da gốc và màu điểm nhấn

[Mở ảnh trước và sau](review.html) · Pet Life, ngày 21/12/2026. Ảnh chụp trong Unity Player trên macOS ở 460 × 920. Bấm vào mỗi ảnh để xem toàn bộ khung hình.

## Cách đọc ảnh

- Bốn chuỗi ở Home giữ nguyên hồ sơ trong từng chuỗi từ E0 tới E10. Chuyển môn cũng chuyển sang hồ sơ chuyên tập môn đó. Chọn E2–E10 rồi bật **So với bản cũ** để thấy E1, hình thái cũ và hình thái mới cạnh nhau.
- Ba cá thể ở hàng thứ hai có cùng điểm số. Các mẫu được chọn để thể hiện cả hai đầu dải màu bẩm sinh trong sáu hồ sơ mỗi môn.
- Mười hai mẫu E10 ở cuối trang dùng hồ sơ riêng của Evolution Lab. Hướng luyện tập có thể thay đổi sau khi đã chọn dòng cơ thể.

## Quy tắc dựng hình

1. Giữ nguyên E0 và E1. E2 giữ đường cong râu, cặp mắt tròn và nụ cười nhỏ. Vây non dần nhường chỗ cho mang, sừng hoặc các phần phụ theo lịch sử chăm sóc. Ở các kỳ tiếp theo, mắt và hàm thay đổi dần. Các dòng một mắt và nhiều mắt vẫn dùng bố cục riêng.
2. Mỗi lần thay hình, đọc đúng công thức trong album. Trọng số từng môn gồm 65% điểm luyện từ kỳ trước và 35% điểm tích luỹ. Môn nổi trội xác định họ màu. Khi bằng điểm, dấu bẩm sinh chọn một môn trong nhóm đồng hạng. Sắc độ dùng giá trị ngẫu nhiên đã sinh khi nở, tỷ lệ môn phụ và lịch sử chăm sóc của kỳ đó. Tập thêm chỉ ảnh hưởng kỳ sau.
3. Màu theo các điểm tạo hình trên đầu chi, râu và hoa văn nhỏ. Da gốc, phản chiếu và độ bóng dùng chung vật liệu sơ sinh. Mỗi vệ tinh của Swarm cũng có lõi đen. Màu co lại khi tan chảy và khi cuộn thành trứng. Vẫn dùng 32 hạt vật lý. Râu và vây dùng trường chất lỏng hiện có. Giữ nguyên dữ liệu lưu, lực nhảy, vùng va chạm và thao tác tiêm màu.
4. Hồ sơ cũ được dựng lại theo ngoại hình mới từ công thức đã lưu. Mở **Album** để xem từng kỳ. **Reset** trong phòng tiêm màu trả lại da tự nhiên và sắc độ riêng của kỳ đang xem.

## Kiểm tra

| Phép thử | Kết quả |
| --- | --- |
| So sánh E0 và E1 trên bốn chuỗi bằng `cmp` | Cả 8 tệp PNG trùng từng byte với bản trước |
| `PetLife.sh`, `PetInk.sh` | 210.339 và 393 kiểm tra đạt. Gồm màu của 64 mã cá thể ở mỗi môn, đổi môn, đọc lại công thức, tiêm màu và dữ liệu dự phòng |
| `PetCampaign.sh`, `PetGlassIntro.sh`, `PetGestures.sh` | 11.985 và 9.258 kiểm tra đạt, 9 tương tác đồ chơi ở cả hai chế độ chuyển động |
| `portraits-forms`, `care-forms` | 44 hình thái trên Home, 30 mẫu cùng cấp, 12 dòng × 5 kiểu chăm sóc qua E1–E10 |
| `evolution-atlas`, `PetSilhouettes.py` | 150 ảnh, 0 ảnh bị cắt mép, 0 hình chiếu trùng khít. Trong 4.950 cặp của 100 cá thể E10 có 8 cặp độ chồng khít trên 92%. Hai con vẫn có thể giống nhau |
| `ink-checks` | Kiểm tra tiêm, thay màu thứ năm, hoàn tác, khôi phục, huỷ, lưu, album và ảnh chân dung |
| `motionchecks`, `memories` | 10 lần lột xác, bỏ qua, xem lại, giảm chuyển động, 6 món ăn, E10 nghỉ, album, xuất PNG và 1.056 lượt dựng |
| `adult-slime` | COghe E10 qua đủ 20 phòng bằng thao tác kéo tự động. Lượt này chạy trước thay đổi cuối chỉ giới hạn màu lõi vệ tinh Swarm. Đã chạy lại bộ ảnh, chuyển động, tiêm màu và album trên bản cuối |
| Trang so sánh | 80 trạng thái, 104 ảnh, chiều rộng 390 và 1.250 px |

Ước tính độ phủ màu trên ảnh trực diện bằng cách so với ảnh nền trống tại cùng camera. Lấy pixel khác nền ít nhất 24 trên một kênh, đếm là màu nổi khi kênh sáng nhất trừ kênh tối nhất đạt ít nhất 80 trên thang 255. Ở 100 mẫu E10, trung vị là 4,71%, cao nhất 12,26%. Mẫu Swarm trong 12 dòng giảm từ 23,89% xuống 5,16% sau khi giới hạn màu ở đầu đuôi. Đây là tỷ lệ trên ảnh có thể bao gồm mắt, miệng và phản sáng. Không suy ra diện tích da 3D từ số này.

### Chạy lại

Dùng `python3 -B Tools/build-pet-life.py` và các lệnh `bash Tools/Tests/PetPlayer.sh` với tham số `forms`, `care-forms`, `motion`, `ink`, `memories` hoặc `adult-slime`. Để đối chiếu đúng kích thước ảnh ở đây, đặt biến môi trường `PET_QA` thành đường dẫn tuyệt đối tới thư mục tạm kết thúc bằng tên phép thử và chạy player với `-screen-fullscreen 0 -screen-width 460 -screen-height 920`. Các phiên này dùng hồ sơ thử riêng.
