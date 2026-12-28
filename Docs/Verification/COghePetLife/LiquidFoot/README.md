# COghe chạm sàn khi tiến hoá

[Mở bảng duyệt 12 dòng](review.html) · [Xem clip 30 giây](COghe-contact.mp4) · [Xem ảnh đối chiếu E10](comparison.png)

**Đã chọn C · Loang rộng** cho E2–E10. Xem [kết quả tích hợp và cách thử 12 hình thái trong Ink Lab](../InkC/README.md).

Trang này lưu bản so sánh A, B và C riêng trên macOS. Hình và clip được ghi từ Unity. Các lựa chọn được ghi trong địa chỉ của trang, không gửi đi và không thay đổi game.

## Cách xem

- Chọn một dòng và cấp E0–E10. Bấm **Góc nghiêng** rồi **Cận chân** để xem rìa chân và khe dưới bụng. Bấm vào ảnh để phóng to, sau đó dùng A/B/C để so nhanh.
- Chọn **Chuyển động** để xem cảnh ở Home của dòng đó tại E10. Chọn tốc độ 0,25× hoặc **Tiếp đất** để xem mực thu và xoè. Ba cột được ghi cùng nhịp, không nội suy chuyển động.
- Ở dưới hàng ảnh nhỏ, chọn A/B/C cho từng dòng muốn duyệt. Bấm lại để bỏ chọn. **Sao chép lựa chọn** tạo danh sách để gửi lại.
- Bản Unity cục bộ ở [Builds/COgheLiquidFoot/COghe.app](../../../../Builds/COgheLiquidFoot/COghe.app). Phím trái/phải đổi dòng, lên/xuống đổi cấp, A/B/C đổi kiểu tiếp đất. Kéo để xoay, chạm COghe để nó phản ứng, nhấn phím cách để bật nhảy. Tab **100 pets** cho xem thêm những cá thể khác.

## Nhận xét mỹ thuật trước khi chọn C

| Phương án | Khi đứng và tiếp đất | Điểm cân nhắc |
| --- | --- | --- |
| A · Hiện tại | Giữ hình thái đang dùng, kể cả những dòng bay. | Hợp với Swarm khi cần khoảng trống dưới thân giữa các hạt vệ tinh. |
| B · Bám gọn | Mỗi chi tì xuống tạo mép chất lỏng riêng. Khi bật lên, mép chân thu vào thân. | Giữ được dáng nhện của Mantis, chân Stag, xúc tu Kraken và nắm tay Titan. Một số dòng bay xuất hiện phần nối khá mảnh. |
| C · Loang rộng | Thân hạ thấp, chân và bụng có thể hoà thành một mảng. | Hợp với dáng trôi, nặng hoặc không chân như Eclipse và Manta. Mantis có thêm một điểm tì ở giữa bụng. Stag mất bớt khoảng hở giữa các chân. |

**Đề xuất** dùng B làm cơ sở cho các dòng có chi. Thử C riêng ở những dòng hợp với dáng tan chảy. Cân nhắc giữ A ở Swarm. Các mẫu E0 và E1 đã có chân mềm, nên giữ nguyên làm mốc đối chiếu.

![Ba cách tiếp đất ở Mantis, Stag và Eclipse](comparison.png)

## Phạm vi kỹ thuật

Phần loang được tạo trong cùng trường mật độ với thân COghe. Vị trí các điểm chạm tuỳ giải phẫu và tư thế. Vệt co giãn theo chuyển động ở Home, độ nén và độ cao lúc bật lên. Bóng sát chân bám theo các điểm chịu lực. Hạt vệ tinh Swarm vẫn bay theo quỹ đạo của bản gốc.

Đây là thử nghiệm hiển thị trong phòng quan sát và Home. Hệ vật lý 32 hạt, lực nhảy, lực bám, va chạm và tiến trình chơi vẫn giữ nguyên. Bản thử không có màn Campaign. Chưa đo hiệu năng trên điện thoại và chưa kiểm tra bám tường, trần hoặc môi trường nước.

## Kết quả kiểm tra

- 792 ảnh gồm 12 dòng × 11 cấp × 2 góc × 3 phương án. Ở E0 và E1, 96 phép so ảnh PNG với A cho kết quả giống hệt.
- E2–E10 có 432/432 mẫu B và C chạm sàn ở thân chính. Kiểm thêm 100 cá thể E10 cho 200/200 mẫu đạt. Đo theo toạ độ mô hình, đáy thân ở độ cao tối đa 0,006 và tiết diện sát sàn có diện tích dương.
- 216 lượt bật nhảy kèm xoay góc nhìn ở E2–E10 gồm 13.176 khung hình. Cả 9.504 khung tiếp đất hoàn toàn đều chạm sàn. Trong toàn bộ lượt kiểm, không có mảnh rời mới do thêm chân và không có chi tiết tách rời chạm sàn. So số khối liên thông trước và sau khi thêm chân ngay trong cùng tư thế, giữ nguyên các mắt và hạt bay độc lập có sẵn. Đây là kiểm tra hình học trước bước đổ bóng.
- 12 clip Home cùng cấp E10, mỗi clip 152 khung ở 30 hình/giây. Cả 1.824 bộ ba có cùng vị trí ngang, độ xoè, độ tiếp đất, độ nén và độ trễ ghi trong log. Đã kiểm tra khả năng đọc 792 ảnh, phát 12 clip, tua đến tiếp đất và ghi lựa chọn trong Chrome.
- Kiểm tra nút A/B/C, chuyển dòng, đổi cấp và mở ứng dụng trực tiếp bằng hồ sơ tạm đã đạt.

### Chi phí dựng bề mặt ở E10 trên Apple M5

| Phiên bản | Trung vị | Phân vị 95 | Cấp phát C# cao nhất trong phép đo |
| --- | ---: | ---: | ---: |
| A | 1,627 ms | 2,233 ms | 0 B |
| B | 1,879 ms | 2,614 ms | 0 B |
| C | 2,164 ms | 2,799 ms | 0 B |

Mỗi cột có 504 mẫu sau khi làm nóng. Chỉ tính thời gian CPU của `pet.Paint` và cấp phát trên luồng gọi. Các số này chưa tính chi phí GPU, toàn khung hình hoặc FPS iPhone.

[Nhật ký tổng hợp](verification.txt) · [Mã thử nghiệm tách riêng](../../../../Studies/PetLife/LiquidFoot/)

### Chạy lại trên Mac

Chạy từ thư mục gốc của repo với Unity 6000.3.19f1. Lệnh tạo bản thử dùng một dự án Unity tạm riêng. Ảnh và số đo thô nằm trong `Artifacts/LiquidFoot`.

```bash
python3 Studies/PetLife/LiquidFoot/build.py
study=Studies/PetLife/LiquidFoot
bash "$study/capture.sh" final-ui ui 0 012 10 0 490
bash "$study/capture.sh" final-front survey 0 012 10 0 640
bash "$study/capture.sh" final-side survey 0 012 10 43 640
bash "$study/capture.sh" final-100 population 0 012 10 0 480
for e in {2..10}; do
    bash "$study/capture.sh" "check-hop$e" stress 0 12 "$e" 0 364
done
bash "$study/capture.sh" home-final home-reel 0 012 10 0 576
bash "$study/capture.sh" bench bench 0 012 10 0 448
python3 "$study/check.py"
```
