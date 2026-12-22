# Phòng kính có sự sống · COghe Pet Life

[Bộ ảnh và clip Unity](review.html) · [Các dòng kết quả](checks.txt) · [Orbit Ball](../CreaturePolish/volley.mp4) · [Ngứa và liếm má](../CreaturePolish/grime.mp4)

Thử ngày 21/12/2026 với Unity 6000.3.19f1 trên macOS. Các bài tự động dùng hồ sơ riêng. Các mốc 30 và 60 Hz trong bảng là nhịp mô phỏng điều khiển. Chưa đo FPS hoặc độ trễ cảm ứng trên iPhone ở lượt này.

| Phạm vi | Kết quả |
| --- | --- |
| 20 phòng qua bản đồ, chơi lại ở mốc 4 và mốc 9 với E10 | 60/60 lượt qua cửa với đủ ba sao. Kịch bản tự chuẩn bị chỉ số chăm sóc và luyện tập giữa các phòng. |
| Kiểm tra sao trên đường bay đã ghi | 3 tuyến × 20 phòng × 12 mức chơi lại, đạt 720/720 phép thử. Một lượt cố tình bỏ sao ở C01 vẫn qua cửa và không nhận thưởng sao. |
| Thử kéo tự do | 20/20 phòng. Trường hợp hết khí hoặc bị cắn có thử lại qua nút Retry. |
| Tách hạt ở mép thùng | 6/6 ca thoát kẹt sau 0,167 giây mô phỏng. Bốn lượt đẩy thùng và qua cửa ở hai nhịp đều đạt. |
| Tiến trình | 8 bộ kiểm tra mô hình, gồm 11.985 kiểm tra Campaign và 202.399 kiểm tra Pet Life. |
| Bản dựng | Unity Player trên Mac và Xcode Release cho thiết bị iOS đều biên dịch thành công. Bản iOS chưa ký, chưa cài. |

## Chơi thử

Sau khi dựng bằng `python3 Tools/build-pet-life.py`, mở thư mục `Builds/COghePetLife`. Các lối vào dưới đây dùng hồ sơ tạm, kết thúc khi thoát ứng dụng.

| Tệp chạy | Điều nên thử |
| --- | --- |
| COghe - Fresh Start.command | Theo mũi tên ở C01. Tại C02 kéo ngược lên trái rồi thả để chúi xuống phải xuyên qua khe. Thử bỏ qua một sao rồi đi qua cửa. Tiếp tục tới Orbit Ball và E1. |
| COghe - Campaign Lab.command | Đi sang phải ở C05 để thử bị bám, bấm Retry rồi nhặt thuốc. Thử đẩy lệch góc thùng ở C09–10. Tới C14 để đi bệ xoay. Đi vào vùng đỏ C17, đứng lại một lần rồi thử thoát sớm. Chờ hết khí ở C18. |
| COghe - Mini Games.command | So sánh hình trò trong danh sách với từng bài con. Quan sát các hiệu ứng tích lực, va chạm, ghi điểm và nhận thưởng. |

## Các quy tắc và tình huống đã kiểm tra

- **Ba sao mỗi phòng.** Ba sao là thử thách tuỳ chọn. Đi qua cửa khi nhặt đủ cả ba nhận thêm 3 Drops trong cùng lần ghi thưởng. Vẫn thắng khi thiếu sao. Chơi lại có thể nhận thưởng sao, trừ chế độ luyện tự do `PracticeOnly`. Kỷ lục lưu riêng từng phòng. Nhấn Retry đặt lại số sao của lượt hiện tại, giữ vé và không trừ thêm năng lượng.
- **Ký sinh ở C05–08 và C11–15.** Bản ghi cũ giảm 4,5% mỗi con. [Mức hiện tại](../Clearance/README.md) là 20%, 32% và 42% tương ứng một, hai và ba con. Tầm nhảy phụ thuộc góc, lực và bề mặt. Đường ngắm dùng cùng hệ số. Vật bám đi theo COghe qua các lượt. Tắm đủ ba bước hoặc chạm thuốc để gỡ hết. Khi còn bị bám, Retry đặt một viên thuốc gần điểm bắt đầu mới. Lặp lại không tạo thêm thuốc. C08 giữ lối đi dưới đáy giữa hai tháp thông thoáng.
- **Cá sọc ở C16–20.** Ra khỏi vùng chấm đỏ trước khi vòng cảnh báo đầy. Thời gian đuổi giảm từ 2,10 xuống 1,44 giây. Vết cắn chỉ kết thúc lượt chơi. Khi cạn oxy, COghe ngáp và [nổi lên mặt nước](air.png) trước khi hiện bảng thua. Cả hai trường hợp đều đợi chạm Retry. [Lượt chơi sau khi nhấn](replay.png) có đủ 32 hạt và đầy oxy. Giữ nguyên chi phí của vé cũ.
- **Chốt và cửa.** C12, C14, C16 và C18 mở về trái. C14 có bệ xoay theo cung, C20 thoát qua mái. Trong lượt kiểm tra có lúc bè cuối ép COghe vào gầm bệ ngang. Bệ nay tự lùi 431 mm sau chốt 22. Đã thử đường đủ 24 chốt ở 30 và 60 Hz và khôi phục sau khi đóng giữa chừng. [Bảng cơ quan C20](../../../LevelDesign/COghe/PetFlood/C20/README.md).
- **Thùng C09–10.** Kiểm tra riêng ba tình huống vướng 1, 2 hoặc 4 hạt ở mỗi phòng, kéo bật lại, rồi thử lộ trình thật có đẩy thùng. [Cấu trúc thùng, đường qua C01, C02 và cơ quan C14](../GlassRoutes/README.md).
- **Chăm sóc.** Dưới 30 điểm sạch xuất hiện vết ố, nấm, cử chỉ ngứa và liếm má lúc rảnh. Chế độ giảm chuyển động hạn chế cử chỉ. Khi đang ngắm trong phòng kính, chỉ giữ dấu bẩn để không che đường. Lượt thử đồ chơi gồm E0, E10 và chế độ giảm chuyển động. [Vật lý, hình E1 và quy trình tắm](../CreaturePolish/README.md).
- **Mini games và tiến hoá.** 12 thẻ chính và 21 bài nhỏ có hình riêng. Kiểm tra 36 thử thách ở hai tỉ lệ màn hình, 21 bài phụ và đường từ intro tới E2. Atlas giao diện tăng khoảng 2,5 MiB ở dạng chưa nén. [Mẫu thẻ và hiệu ứng](../TrainingPolish/README.md).

## Chạy lại

Trên Mac có Unity, dựng bản Player rồi chạy các lệnh sau từ gốc dự án. Các bài kiểm tra thao tác dùng chuột mô phỏng kéo, thả và chạm trên chính Unity Player. Các phép thử mắc kẹt tạo tình huống kẹt chủ đích, tách riêng khỏi bài giải phòng.

```sh
bash Tools/Tests/PetPlayer.sh intro
bash Tools/Tests/PetPlayer.sh crates
bash Tools/Tests/PetPlayer.sh reef
bash Tools/Tests/PetPlayer.sh campaign
bash Tools/Tests/PetPlayer.sh ranks
bash Tools/Tests/PetPlayer.sh wander
```

Bài `ranks` phát lại các đường bay đã đo để kiểm tra vị trí sao ở 12 mức chơi lại mỗi phòng, cùng thao tác lưu, đặt lại và chống ghi hai lần. Các thử nghiệm mô hình chạy độc lập bằng những tập lệnh cùng tên trong `Tools/Tests`. Kết quả ghi trong [checks.txt](checks.txt) phân biệt các tuyến bay thật, vị trí sao phát lại và kiểm tra mô hình. Chúng xác nhận có đường giải nhưng chưa cho biết độ khó cảm nhận của người mới.
