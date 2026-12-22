# COghe · Cửa thoát, bệ trượt và lực nhảy

[Ảnh trước và sau, video, biểu đồ lực nhảy](review.html) · [Video phòng 15](shuttle.mp4) · [Kết quả kiểm thử](checks.txt)

Ngày 21/12/2026, Unity 6000.3.19f1, bản Pet Life. Ảnh lấy từ trình chơi Unity trên macOS. Video phòng 15 dùng Metal trên Apple M5. Tần số 30 và 60 Hz bên dưới là bước mô phỏng khi phát lại thao tác. Chưa đo trên iPhone thật trong lượt sửa này.

## Vị trí cửa

Khoảng hở trong bảng là khoảng cách giữa các mép bao khi nhìn từ phía trước, tính bằng milimét trong hệ tọa độ của phòng. Tính cả vỏ nút, hai đầu chặn của cửa, hành trình và cung quay của bệ. Khi dựng phòng, [GlassLayout](../../../../Studies/PetLife/Assets/Editor/GlassLayout.cs) báo lỗi nếu khe còn dưới 60 mm. Phép kiểm tra chạy trong Editor. Phòng 2 không có nút.

| Phòng | Trước | Sau | Thay đổi |
| --- | ---: | ---: | --- |
| 06 · Tailwind | 38 | 68 | Hạ nút 7 trên vách phải 30 mm. |
| [12 · Switch Sides](../../../LevelDesign/COghe/PetFlood/C12/README.md) | 1 | 71 | Nâng cửa trái 70 mm. |
| [14 · Rail Hop](../../../LevelDesign/COghe/PetFlood/C14/README.md) | Chồng nhau | 77 | Chuyển cửa trái xuống dưới dải hẹn giờ. |
| [19 · Siphon](../../../LevelDesign/COghe/PetFlood/C19/README.md) | Chồng nhau | 71,5 | Nâng cửa phải 60 mm và hạ nút 22 thêm 40 mm. |

[TankLayout](../../../../Studies/PetLife/Assets/Editor/TankLayout.cs) dùng chung tâm cửa để dựng vách, vị trí hình ảnh, vùng thoát và mục tiêu điều khiển. Chuỗi nút giữ nguyên.

## Bệ trượt

Trước đây mặt trên của đế thép và nắp sáng cùng độ sâu ở cả 34 bệ. Hai lớp có thể thay nhau hiện khi camera dịch chuyển. [TankArt](../../../../Studies/PetLife/Assets/World/TankArt.cs) hạ mặt đế 9 mm, giữ lớp nắp 10 mm và đường biên va chạm. Phòng 15 và 18 dùng lại bệ cũ. Mỗi bệ chỉ hiện một trạng thái nút và một chỉ báo túi khí tại một thời điểm. Shader làm tròn mã vật liệu của tam giác trước khi chọn cách tô.

Kiểm tra hình học sau sửa không còn mặt thép trùng mặt nắp. Đã thử 1.478 trường hợp chọn lớp hiển thị khi tiến và lùi bước. [Video 223 khung hình](shuttle.mp4) ghi lại lượt đi, lượt quay về và lần lên lại cùng bệ, lấy một ảnh sau mỗi hai bước ở 60 Hz.

## Ký sinh và thuốc

Thử ở phòng 5, cùng cá thể và cùng cú kéo thẳng đứng. Phần trăm cạnh biểu tượng vi khuẩn là mức giảm vận tốc phóng tổng cộng. Chiều cao đo theo vị trí thân từ lúc thả tới đỉnh, phụ thuộc cả góc bật và môi trường.

| Số con bám | Vận tốc phóng | Đỉnh so với điểm bật | Giảm độ cao |
| --- | ---: | ---: | ---: |
| 0 | 3,126 m/s | 497 mm | 0% |
| 1 | 2,501 m/s | 321 mm | 35% |
| 2 | 2,125 m/s | 233 mm | 53% |
| 3 | 1,813 m/s | 170 mm | 66% |
| Sau khi uống thuốc | 3,126 m/s | 497 mm | 0% |

[LifeReef](../../../../Studies/PetLife/Assets/LifeReef.cs) áp dụng cùng hệ số cho đường ngắm và cú phóng. Cả ba con có thể gỡ bằng một viên thuốc hoặc một lần tắm hoàn chỉnh. Ở phòng 1, thuốc được đặt khi COghe đã đáp xuống sàn. Cả 20 phòng đều cho phép chạm thuốc trong một cú bật khi vào phòng với ba con bám.

## Thử lại

- Hai lượt chạy toàn bộ chiến dịch, lượt đầu qua bản đồ và lượt sau với E10. Mỗi lượt đều đạt ba sao ở 20/20 phòng. Đã phát lại đường bay qua 480 cách xếp sao, kiểm tra lưu, thử lại và nhận trùng.
- Phòng 6, 12, 14, 15, 18 và 19 đã qua cả hai nhịp 30 và 60 Hz ở khung 430 × 932. Cả sáu phòng cũng qua ở 60 Hz với khung 768 × 1024. Hai cỡ khung cho cùng năm số đo độ cao khi thay đổi số ký sinh ở phòng 5. Thử kéo lệch đường ở 20/20 phòng. Kiểm tra thuốc ở đầu phòng dùng ba con có sẵn trong dữ liệu thử. Phòng 5 còn có lượt chạm trực tiếp sinh vật trên kính, thử lại và lấy thuốc.
- Lệnh dưới đây chạy từ thư mục gốc trên Mac. Các lệnh PetPlayer dùng hồ sơ thử riêng. Chạy lần lượt để giữ tiêu điểm cho thao tác kéo.

```sh
python3 Tools/build-pet-life.py
bash Tools/Tests/PetPlayer.sh weight
bash Tools/Tests/PetPlayer.sh deck-film
bash Tools/Tests/PetPlayer.sh reef
bash Tools/Tests/PetPlayer.sh wander
bash Tools/Tests/PetPlayer.sh campaign-controls
```

Bản macOS dùng để kiểm thử trùng với bản trong Builds/COghePetLife. Xcode đã biên dịch thành công bản Release iOS arm64, tắt ký mã. Chưa cài lên thiết bị.
