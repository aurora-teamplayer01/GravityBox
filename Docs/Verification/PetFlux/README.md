# Pet Life · Kiểm thử Flux Lab C31–40

23/12/2026 · Unity 6000.3.19f1 · [Tổng hợp 34 giây](highlights.mp4) · [Video từng phòng](review.html) · [Thiết kế và bản đồ](../../LevelDesign/COghe/PetFlux/README.md) · [Dữ liệu các lượt đạt](runs.tsv)

## Đường giải

Mỗi phòng có ít nhất một lối thoát bằng điều khiển kéo thả ở cả hai nhịp mô phỏng trên macOS. Tạo hồ sơ thử riêng, chỉ số luyện đầu vào thấp. Sau khi có chốt đầu, kiểm tra Retry, vé và năng lượng, chơi lại tới khi game xác nhận đủ chốt và đủ hạt. Bộ thử 30 Hz vô hiệu hóa nhặt booster. Lượt 60 Hz giữ quy tắc nhận trợ lực thông thường. 30/60 là nhịp mô phỏng đặt trước, không phải kết quả đo FPS thiết bị. Các con số dưới đây là số lần thả của một đường giải, không phải chỉ tiêu bắt buộc.

| Phòng | 30 Hz cơ bản | 60 Hz thường | Chốt sáng | Hạt ra |
| --- | ---: | ---: | ---: | ---: |
| [C31](review.html#c31) | 9 | 9 | 3/3 | 32/32 |
| [C32](review.html#c32) | 12 | 12 | 3/3 | 32/32 |
| [C33](review.html#c33) | 13 | 13 | 3/3 | 32/32 |
| [C34](review.html#c34) | 10 | 10 | 3/3 | 32/32 |
| [C35](review.html#c35) | 13 | 13 | 3/3 | 32/32 |
| [C36](review.html#c36) | 11 | 11 | 3/3 | 32/32 |
| [C37](review.html#c37) | 8 | 8 | 3/3 | 32/32 |
| [C38](review.html#c38) | 15 | 15 | 3/3 | 32/32 |
| [C39](review.html#c39) | 11 | 11 | 3/3 | 32/32 |
| [C40](review.html#c40) | 11 | 14 | 3/3 | 32/32 |

[SlimePilot](../../../Studies/PetLife/Assets/World/SlimePilot.cs) tạo thao tác nhấn, kéo, thả qua cùng đường nhập liệu. Chỉ có trong bộ thử máy tính. [FreeReplay](../../../Studies/PetLife/Assets/World/FreeReplay.cs) lưu hướng, lực và khoảng thời gian chờ. Không đặt vị trí hạt, đổi trạng thái công tắc, tắt nguy hiểm hay dịch chuyển đến đích. Video 430 × 932 ở 30 khung/giây ghi riêng, giữ booster, bỏ phần thử Retry và không thu âm. Khung hình tablet 768 × 1024 cũng có một lượt cơ bản qua từng phòng. Đường trong video có thể khác bảng.

## Phép thử bổ sung

| Hạng mục | Kết quả |
| --- | --- |
| Vị trí | Kiểm tra 32 hạt lúc vào từng phòng. Độ hở tối thiểu 8,25 mm. Mọi lỗ tách khỏi các bệ, khoảng hở nhỏ nhất 104 mm tại C34. Mỗi phòng có ba chốt riêng. |
| Lực | Thử riêng màng nảy, chiều quay bánh, ray hai chiều và cản của gel. Kiểm tra cả băng, cực, xoáy, cửa, gió và kính vỡ. C35 ghi được chuỗi 5 lần nảy. |
| Đi lệch đường | Mười phòng qua bài thử thả lệch hướng. Kiểm tra đóng băng bộ đếm khi Pause, tiếp tục, bám lại, 32 hạt và vé chơi. C36 có lần thua rồi thử lại, số cú trong log cuối chỉ tính lượt sau cùng. Đây là một chuỗi cố định mỗi phòng, chưa vét hết góc va chạm. |
| Khôi phục | C31, C37, C38, C39, C40 giữ chốt đã mở sau tải lại giữa phòng. Ở C40, kiểm tra riêng lưu rồi tải mốc hồi và thao tác nhả sớm, giữ đủ để bay về mốc trong 31 khung, vẫn giữ chốt, vé và trợ lực. |
| Trợ lực | Bệ Power cả 10 phòng đều hiện lời mời video sau 91 khung ở 30 Hz. Quảng cáo demo không tự chạy. Không thử giao dịch thật. |
| Hồi quy | C10, C20 và C30 có lượt thắng sau cập nhật. PetCampaign qua 19.748 kiểm tra, PetRewards 334, PetAdPolicy 177, PetGlassIntro 9.258. |
| Gói iOS | Campaign Lab ký trên Mac, bản 2026122305. Đã xác minh chữ ký, executable, UnityFramework, metadata và so khớp từng cảnh 0–40 trong IPA với dữ liệu xuất cuối sau khi sửa C34. Hồ sơ thử E4 tách riêng và mở quyền vào 40 phòng. |

## Những lần trượt trong quá trình kiểm tra

- **C33, C35 và C38** có lượt lặp lại hơi lệch góc, đáp nhầm mặt sau khi chạm lò xo hoặc vách. Lệnh kiểm thử nối tiếp ban đầu dừng ở C33. Đã thêm cách ngắm lại từ chỗ đáp vào kịch bản máy tính, đổi góc ghi cho C35 và chọn cách lấy đà ít phụ thuộc vào độ cao bám ở C38. Đã chạy riêng các ca tương ứng. Trong lượt cuối trên Mac, 19/20 lần chạy thắng ngay, riêng C35 ở 60 Hz trượt và phải chạy lại. Vị trí xuất phát của cú thả thứ bảy chỉ lệch 1–8 mm theo phương ngang giữa các lượt. Lần hụt có ba lần nảy, các lần qua có năm. Chưa tách riêng tác động của vị trí và vận tốc va chạm. [Cả ba lần thử lại](c35.tsv) đều qua bằng cùng chuỗi thao tác. Bảng ghi số cú của những lượt thắng, chưa thể dùng để dự đoán tỉ lệ thắng của người thật.
- **C34** từng quá khó tiếp cận mặt chốt bên dưới. Thay lớp trơn trên trụ hẹp bằng kính bám để có thể dừng và đổi hướng. **C39** chuyển và mở rộng chốt dưới bệ để quỹ đạo theo mép xoáy chạm được.
- **C37** có một cú hụt trong khung ngang 640 × 480 khi kéo ngay sau va chạm. Tâm thân xuống khoảng 4% chiều cao màn hình khi góc máy đang giữ để ngắm, thấp hơn ngưỡng thử 5%. Chưa lặp lại trong video dọc. Cần thử thao tác kéo liên tiếp trên máy thật.
- **C40** có thể trượt quá lỗ và hết hơi. Đã thử nhả ngắn sau khi vách vỡ. Kịch bản thử canh cửa theo cả đầu lẫn cuối khoảng mở, tránh nhả khi cửa vừa đóng. Nhịp trong game giữ nguyên.

## Cách tái hiện

Từ gốc dự án, chạy `bash Tools/Tests/PetCampaign.sh`, `python3 Tools/build-pet-life.py` rồi `bash Tools/Tests/PetPlayer.sh flux`. Tệp [runs.tsv](runs.tsv) trích dấu mốc từ Unity Editor, Unity Player và các phép kiểm tra độc lập. Chữ số chốt 7 là cả ba bit bật. Cột sao trong PET_ROUTE cũng là mặt nạ bit.

Trên iPhone vào **Campaign → 31–40**. Ưu tiên C35 để cảm nhận góc nảy, C37 để so đường ngắn và dài, C38 để căn cửa trần, C40 để thử hồi mốc và quay về khi hết đà. Chưa đo FPS iPhone, chưa xác minh bằng người chơi rằng độ khó tăng đều từng cặp phòng và chưa kiểm hết đường ba sao.
