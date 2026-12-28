# COghe · Chân lỏng C và màu tiêm

[Trước và sau](compare.png) · [12 màu](inks.png) · [12 dòng E10](samples.png) · [Góc nhìn trong phòng](rooms.png) · [Khi ngâm](soak.png) · [Cách thử](try.png)

Trong **Home**, bấm biểu tượng bảng màu ở hàng trên để vào **Ink Lab**. Chọn một ô màu rồi giữ hoặc rê đầu kim trên da. Màu lan từ chỗ bơm. Khi cả bốn ô đã có màu, chọn một ô muốn thay rồi bơm màu mới.

Trên **bản thử Ad Lab**, bấm **Try E10** rồi dùng hai mũi tên để đổi hình thái. Mười hai cá thể mẫu được dựng riêng, không ghi vào album và không mở khoá tiến hoá. **My pet** đưa bản màu đang thử về bé đang nuôi. Chỉ **Done** mới lưu màu. Bấm mũi tên quay lại ở góc trên để bỏ thay đổi. Bản chơi thông thường không có nút xem trước E10.

![So sánh màu Ocean và Galaxy trên hai bản Unity](compare.png)

## Thay đổi

- E0 và E1 giữ dáng gốc. Từ E2 đến E10, cả 12 dòng dùng phương án [C · Loang rộng](../LiquidFoot/README.md). Chân và bụng hạ xuống theo sức nén, kéo đuôi mực khi di chuyển rồi thu vào thân khi bật lên. Các điểm loang đóng góp trực tiếp vào bề mặt chất lỏng. Chúng không tạo thêm hạt vật lý, lực kéo hay vùng va chạm.
- Trong Campaign, hướng bám theo mặt tiếp xúc của thân. Dấu chân thu lại khi nhả kính, bay, chui khe hoặc vào lỗ thoát. Tư thế trong các mini game lấy độ cao tại mặt đỡ của từng trò.
- 12 màu dùng cùng bề mặt đặc. Độ phủ mực điều khiển cách màu hoà vào da, không điều khiển độ trong của toàn thân. Màu hiện rõ hơn ngay khi bắt đầu bơm. Hiệu ứng ánh kim, phát quang và đổi sắc vẫn hoạt động. Công thức đã lưu và giới hạn bốn màu giữ nguyên.
- Bục ở Ink Lab nâng lên 15 đơn vị giao diện từ E2 để mép chân không bị khay màu che. Bàn tay hướng dẫn chỉ hiện trên pet của người chơi.
- Trong Album, bàn chân trước của Titan loang rộng nhất khi xoay chéo. Khung hình chừa thêm khoảng trống theo tuổi, tối đa 8% ở E10. Khi xoay, kích cỡ giữ ổn định.
- Ở Home và các phòng chăm sóc, khung hình chừa thêm khoảng trống cho chân và sừng theo giai đoạn trưởng thành. Khi xoay, Titan, Spectre và Hydra giữ nguyên tỉ lệ trong cùng phòng. Phạm vi va chạm trong các bài tập giữ nguyên.

## Kiểm tra

Ảnh ở đây lấy trực tiếp từ bản Unity chạy trên macOS. Số liệu hình học đo trong công cụ [LiquidFoot](../../../../Studies/PetLife/LiquidFoot/). Các phép so dùng cùng cá thể, tư thế và góc máy.

| Phép thử | Kết quả |
| --- | --- |
| 12 dòng × 11 cấp × 2 góc | 264 ảnh C so với mẫu duyệt, 244 ảnh trùng từng byte. 20 ảnh còn lại lệch tối đa 1 trên 255 ở một số kênh RGB. Các bảng đo hình học trùng khớp. |
| Tiếp xúc ở E2–E10 | 216 tư thế, thêm 100 cá thể E10. Không có chân rời thân mới. E0/E1 giữ dáng gốc. |
| Nhảy và tiếp đất với riêng C | 6.588 khung, gồm 4.752 chạm sàn, 432 trên không và 1.404 chuyển tiếp. |
| Pha màu | 393 phép kiểm tra dữ liệu. Unity kiểm tra 12 lọ, pha bốn màu, đổi màu thứ năm, hoàn tác, đặt lại, huỷ, ghi, album và ảnh chân dung ở 430×932 và 768×1024. |
| Xem thử E10 | 12 dáng, đổi qua lại, bơm màu, trở về pet thật và huỷ. Đã thử 375×667, 430×932 và 720×1612. |
| Album và Photo Studio | 12 dòng × 5 lịch sử chăm sóc × E1–E10. Đã kiểm tra khung ảnh của 480 góc xem đơn và 480 góc xem ghép đôi ở E10, cả xoay, đóng băng và xuất ảnh trong Studio. |
| Xoay trong 7 phòng | 2.016 góc xem E10 của 12 dòng, mỗi phòng 24 góc. Thêm 504 góc E0, E3, E10 trên mỗi khung 430×932 và 768×1024. Đã kiểm tra cả khi ngắt thao tác và bật giảm chuyển động. |
| iPhone 13 Pro Max | Đã cài đè và mở bản 2026122504. Cả bốn tệp lưu giống từng byte trước và sau khi cài, đối chiếu trước lần mở đầu tiên. Các bài tự kiểm tra màu và chuyển động phía trên chạy trên Mac. |

### Kiểm tra bổ sung trong bồn tắm

Xcode đã build và ký bản iOS **2026122505** có chỉnh sửa này. Bản đã mở trên iPhone là **2026122504**. Các ảnh so sánh bên dưới lấy từ Unity trên Mac.

Trên bản 2026122504, khi xoay ngang Titan hoặc Mantis E10 trước lúc xả nước, một phần chân lỏng nhô qua thành bồn. Bản chỉnh riêng tại phòng tắm dùng lòng bồn tròn và đo bề ngang của phần thân dưới mép bồn theo tư thế hiện thời. Khi ngâm, COghe thu gọn theo hai chiều ngang, giữ chiều cao và hướng nhìn. Khi thành bồn hạ xuống, COghe thả lỏng trở lại.

![So sánh góc ngang của Titan và Mantis](soak.png)

Đã kiểm tra trên Mac với 12 dòng từ E1 tới E10 cùng 100 cá thể trưởng thành bổ sung. Cả 220 mẫu qua 8 góc xoay, tổng cộng 1.760 góc. Điểm xa nhất dưới mép bồn cách tâm 146,44 đơn vị, bán kính trong 149,33 đơn vị. Hai lượt thử tắm từ ngâm tới lau khô đều đạt ở 430×932 và 768×1024. Cả 101 ảnh kiểm tra Ink Lab và Try E10 trùng khớp từng byte với bản trước khi chỉnh bồn.

### Chơi thử trong Campaign

Lượt chạy tự động với pet E10 dừng ở C28 vì pet còn hai ký sinh từ chặng trước. Giao diện báo giảm lực nhảy 32%. Bài thử trước đây đặt thanh sạch sẽ về đầy mà bỏ qua thao tác tắm. Bộ thử mới cho pet thực hiện đủ ba bước tắm giữa các phòng khi có ký sinh. Việc này chỉ có trong bộ kiểm tra trên máy tính.

Chạy riêng C28 và C30 ở 30 và 60 FPS đều mở đủ ba chốt và đưa cả 32 hạt qua lỗ. Ở C30, bản ghi thao tác tự động đã căn lại thời điểm nhảy lần thứ 9. Một bài riêng bắt đầu với ba ký sinh, nhảy tới thuốc ở cú đầu và khôi phục lực nhảy. Các ca kiểm tra không thay đổi đường đi, ngưỡng mở chốt hay mức phạt của game trên điện thoại.

### Chạy lại

Tại thư mục gốc, chạy các lệnh sau trên Mac. Bộ thử tự dùng dữ liệu tạm. Để so dáng và kiểm tra chuyển động, dùng các lệnh trong [hướng dẫn LiquidFoot](../LiquidFoot/README.md#chạy-lại-trên-mac).

```bash
bash Tools/Tests/PetInk.sh
python3 Tools/build-pet-life.py
bash Tools/Tests/PetPlayer.sh ink
bash Tools/Tests/PetPlayer.sh orbit
bash Tools/Tests/PetPlayer.sh wash
python3 Tools/build-pet-life.py --ios --ad-lab --ios-folder COghe-InkC-iOS
```
